using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SQLite;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace TemperatureAnalyser.CloudSync
{
    /// <summary>
    /// Jednokierunkowa synchronizacja lokalnej bazy SQLite do Turso (libSQL) przez HTTP API v2 (/v2/pipeline).
    /// TemperatureData jest wysyłana przyrostowo (id &gt; MAX(id) w chmurze), pozostałe tabele są porównywane z chmurą
    /// i wysyłane są tylko różnice (dodane, zmienione i usunięte wiersze).
    /// </summary>
    public class TursoSync
    {
        private const string IncrementalTable = "TemperatureData";
        private static readonly string[] MirroredTables = { "GasDataCollection", "GasCounterExchange", "Prices", "GasDataCollectionImprooved" };
        // Limit parametrów w jednej instrukcji (bezpiecznie poniżej klasycznego limitu SQLite 999).
        private const int MaxArgsPerStatement = 900;
        private const int RowsPerRequest = 2000;

        private static readonly SemaphoreSlim syncLock = new SemaphoreSlim(1, 1);

        private readonly string url;
        private readonly string token;
        private readonly string localConnectionString;

        public TursoSync()
            : this(ConfigurationManager.AppSettings["TursoUrl"], ConfigurationManager.AppSettings["TursoToken"],
                   "Data Source = " + AppDomain.CurrentDomain.BaseDirectory + @"Data\baza.db")
        {
        }

        public TursoSync(string tursoUrl, string tursoToken, string localConnectionString)
        {
            url = NormalizeUrl(tursoUrl);
            token = tursoToken;
            this.localConnectionString = localConnectionString;
        }

        public bool IsConfigured
        {
            get { return !string.IsNullOrWhiteSpace(url) && !string.IsNullOrWhiteSpace(token) && !token.StartsWith("WPISZ", StringComparison.OrdinalIgnoreCase); }
        }

        private static string NormalizeUrl(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.StartsWith("WPISZ", StringComparison.OrdinalIgnoreCase))
                return null;
            value = value.Trim().TrimEnd('/');
            if (value.StartsWith("libsql://", StringComparison.OrdinalIgnoreCase))
                value = "https://" + value.Substring("libsql://".Length);
            return value;
        }

        /// <summary>Wykonuje synchronizację. Zwraca null, jeśli inna synchronizacja jest już w toku.</summary>
        public async Task<SyncResult> SyncAsync(CancellationToken cancellationToken)
        {
            if (!IsConfigured)
                throw new InvalidOperationException("Brak konfiguracji Turso (TursoUrl / TursoToken) w pliku secrets.config.");

            if (!await syncLock.WaitAsync(0).ConfigureAwait(false))
                return null;

            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                var result = new SyncResult();

                using (var http = new HttpClient { Timeout = TimeSpan.FromSeconds(100) })
                using (var local = new SQLiteConnection(localConnectionString))
                {
                    http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    local.Open();

                    await EnsureSchemaAsync(http, local, cancellationToken).ConfigureAwait(false);

                    foreach (var table in MirroredTables)
                    {
                        if (!LocalTableExists(local, table))
                            continue;
                        result.Tables[table] = await MirrorTableAsync(http, local, table, cancellationToken).ConfigureAwait(false);
                    }

                    if (LocalTableExists(local, IncrementalTable))
                        result.NewTemperatureRows = await SyncIncrementalAsync(http, local, IncrementalTable, cancellationToken).ConfigureAwait(false);
                }

                return result;
            }
            finally
            {
                syncLock.Release();
            }
        }

        private static bool LocalTableExists(SQLiteConnection local, string table)
        {
            using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name=@n", local))
            {
                cmd.Parameters.AddWithValue("@n", table);
                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
        }

        private async Task EnsureSchemaAsync(HttpClient http, SQLiteConnection local, CancellationToken ct)
        {
            var tables = MirroredTables.Concat(new[] { IncrementalTable }).ToList();
            var statements = new List<JObject>();

            using (var cmd = new SQLiteCommand("SELECT type, tbl_name, sql FROM sqlite_master WHERE sql IS NOT NULL AND name NOT LIKE 'sqlite_%' ORDER BY CASE type WHEN 'table' THEN 0 ELSE 1 END", local))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string type = reader.GetString(0);
                    string table = reader.GetString(1);
                    string sql = reader.GetString(2);
                    if (!tables.Contains(table, StringComparer.OrdinalIgnoreCase))
                        continue;

                    if (type == "table")
                        sql = Regex.Replace(sql, @"^\s*CREATE\s+TABLE\s+(IF\s+NOT\s+EXISTS\s+)?", "CREATE TABLE IF NOT EXISTS ", RegexOptions.IgnoreCase);
                    else if (type == "index")
                        sql = Regex.Replace(sql, @"^\s*CREATE\s+(UNIQUE\s+)?INDEX\s+(IF\s+NOT\s+EXISTS\s+)?", m => "CREATE " + m.Groups[1].Value + "INDEX IF NOT EXISTS ", RegexOptions.IgnoreCase);
                    else
                        continue;

                    statements.Add(Stmt(sql, null));
                }
            }

            if (statements.Count > 0)
                await ExecuteBatchAsync(http, statements, false, ct).ConfigureAwait(false);
        }

        private async Task<TableChanges> MirrorTableAsync(HttpClient http, SQLiteConnection local, string table, CancellationToken ct)
        {
            List<string> columns;
            var localRows = ReadRows(local, "SELECT * FROM " + Quote(table) + " ORDER BY id", null, out columns);
            int idIndex = columns.FindIndex(c => string.Equals(c, "id", StringComparison.OrdinalIgnoreCase));
            if (idIndex < 0)
                throw new TursoSyncException("Tabela " + table + " nie ma kolumny id.");

            var remoteResult = await ExecuteBatchAsync(http, new List<JObject> { Stmt("SELECT " + string.Join(", ", columns.Select(Quote)) + " FROM " + Quote(table), null) }, false, ct).ConfigureAwait(false);
            var remoteRows = new Dictionary<string, string>();
            foreach (JArray row in (remoteResult[0]?["rows"] as JArray) ?? new JArray())
            {
                var normalized = new JArray(row.Select(v => NormalizeHranaValue((JObject)v)));
                remoteRows[RowKey(normalized[idIndex])] = normalized.ToString(Formatting.None);
            }

            var changes = new TableChanges();
            var toUpsert = new List<object[]>();
            var localIds = new HashSet<string>();
            foreach (var row in localRows)
            {
                var values = new JArray(row.Select(ToHranaValue));
                string id = RowKey(values[idIndex]);
                localIds.Add(id);

                string remoteRow;
                if (!remoteRows.TryGetValue(id, out remoteRow))
                    changes.Added++;
                else if (remoteRow != values.ToString(Formatting.None))
                    changes.Updated++;
                else
                    continue;
                toUpsert.Add(row);
            }

            var toDelete = remoteRows.Keys.Where(id => !localIds.Contains(id)).ToList();
            changes.Deleted = toDelete.Count;

            if (changes.Total == 0)
                return changes;

            var statements = new List<JObject>();
            for (int start = 0; start < toDelete.Count; start += MaxArgsPerStatement)
            {
                var chunk = toDelete.Skip(start).Take(MaxArgsPerStatement).ToList();
                var args = new JArray(chunk.Select(id => (JToken)JObject.Parse(id)));
                statements.Add(Stmt("DELETE FROM " + Quote(table) + " WHERE id IN (" + string.Join(", ", chunk.Select(_ => "?")) + ")", args));
            }
            statements.AddRange(BuildInserts(table, columns, toUpsert, "INSERT OR REPLACE"));

            // Wszystkie zmiany tabeli w jednej transakcji.
            await ExecuteBatchAsync(http, statements, true, ct).ConfigureAwait(false);
            return changes;
        }

        private static string RowKey(JToken hranaValue)
        {
            return hranaValue.ToString(Formatting.None);
        }

        private static JObject NormalizeHranaValue(JObject value)
        {
            string type = (string)value["type"];
            switch (type)
            {
                case "integer":
                    return new JObject { ["type"] = "integer", ["value"] = (string)value["value"] };
                case "float":
                    return new JObject { ["type"] = "float", ["value"] = (double)value["value"] };
                case "text":
                    return new JObject { ["type"] = "text", ["value"] = (string)value["value"] };
                case "blob":
                    return new JObject { ["type"] = "blob", ["base64"] = (string)value["base64"] };
                default:
                    return new JObject { ["type"] = "null" };
            }
        }

        private async Task<int> SyncIncrementalAsync(HttpClient http, SQLiteConnection local, string table, CancellationToken ct)
        {
            var maxResult = await ExecuteBatchAsync(http, new List<JObject> { Stmt("SELECT MAX(id) FROM " + Quote(table), null) }, false, ct).ConfigureAwait(false);
            long remoteMaxId = 0;
            var cell = maxResult[0]?["rows"]?[0]?[0];
            if (cell != null && (string)cell["type"] == "integer")
                remoteMaxId = long.Parse((string)cell["value"], CultureInfo.InvariantCulture);

            int sent = 0;
            while (true)
            {
                ct.ThrowIfCancellationRequested();
                List<string> columns;
                var rows = ReadRows(local, "SELECT * FROM " + Quote(table) + " WHERE id > @id ORDER BY id LIMIT " + RowsPerRequest, remoteMaxId, out columns);
                if (rows.Count == 0)
                    break;

                await ExecuteBatchAsync(http, BuildInserts(table, columns, rows, "INSERT OR REPLACE").ToList(), true, ct).ConfigureAwait(false);

                sent += rows.Count;
                int idIndex = columns.FindIndex(c => string.Equals(c, "id", StringComparison.OrdinalIgnoreCase));
                remoteMaxId = Convert.ToInt64(rows[rows.Count - 1][idIndex], CultureInfo.InvariantCulture);
            }
            return sent;
        }

        private static List<object[]> ReadRows(SQLiteConnection local, string sql, long? idParam, out List<string> columns)
        {
            var rows = new List<object[]>();
            using (var cmd = new SQLiteCommand(sql, local))
            {
                if (idParam.HasValue)
                    cmd.Parameters.AddWithValue("@id", idParam.Value);
                using (var reader = cmd.ExecuteReader())
                {
                    columns = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName).ToList();
                    while (reader.Read())
                    {
                        var values = new object[reader.FieldCount];
                        reader.GetValues(values);
                        rows.Add(values);
                    }
                }
            }
            return rows;
        }

        private static IEnumerable<JObject> BuildInserts(string table, List<string> columns, List<object[]> rows, string verb)
        {
            string head = verb + " INTO " + Quote(table) + " (" + string.Join(", ", columns.Select(Quote)) + ") VALUES ";
            string rowPlaceholder = "(" + string.Join(", ", columns.Select(_ => "?")) + ")";

            int rowsPerInsert = Math.Max(1, MaxArgsPerStatement / Math.Max(1, columns.Count));
            for (int start = 0; start < rows.Count; start += rowsPerInsert)
            {
                var chunk = rows.Skip(start).Take(rowsPerInsert).ToList();
                var args = new JArray();
                foreach (var row in chunk)
                    foreach (var value in row)
                        args.Add(ToHranaValue(value));

                yield return Stmt(head + string.Join(", ", Enumerable.Repeat(rowPlaceholder, chunk.Count)), args);
            }
        }

        private static string Quote(string identifier)
        {
            return "\"" + identifier.Replace("\"", "\"\"") + "\"";
        }

        internal static JObject ToHranaValue(object value)
        {
            if (value == null || value is DBNull)
                return new JObject { ["type"] = "null" };
            if (value is long || value is int || value is short || value is byte || value is bool)
                return new JObject { ["type"] = "integer", ["value"] = Convert.ToInt64(value).ToString(CultureInfo.InvariantCulture) };
            if (value is double || value is float || value is decimal)
            {
                double d = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                if (double.IsNaN(d) || double.IsInfinity(d))
                    return new JObject { ["type"] = "null" };
                return new JObject { ["type"] = "float", ["value"] = d };
            }
            if (value is byte[] bytes)
                return new JObject { ["type"] = "blob", ["base64"] = Convert.ToBase64String(bytes) };
            if (value is DateTime dt)
                return new JObject { ["type"] = "text", ["value"] = dt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) };
            return new JObject { ["type"] = "text", ["value"] = Convert.ToString(value, CultureInfo.InvariantCulture) };
        }

        private static JObject Stmt(string sql, JArray args)
        {
            var stmt = new JObject { ["sql"] = sql };
            if (args != null && args.Count > 0)
                stmt["args"] = args;
            return stmt;
        }

        /// <summary>
        /// Wysyła instrukcje jako jeden request "batch". Przy transactional=true są opakowane w BEGIN/COMMIT,
        /// a każdy krok wykonuje się tylko, gdy poprzedni się powiódł (w razie błędu - ROLLBACK).
        /// Zwraca wyniki (StmtResult) przekazanych instrukcji.
        /// </summary>
        private async Task<List<JToken>> ExecuteBatchAsync(HttpClient http, List<JObject> statements, bool transactional, CancellationToken ct)
        {
            var steps = new JArray();
            int offset = 0;
            if (transactional)
            {
                steps.Add(new JObject { ["stmt"] = Stmt("BEGIN", null) });
                offset = 1;
            }
            foreach (var stmt in statements)
            {
                var step = new JObject { ["stmt"] = stmt };
                if (transactional)
                    step["condition"] = new JObject { ["type"] = "ok", ["step"] = steps.Count - 1 };
                steps.Add(step);
            }
            int commitStep = steps.Count;
            if (transactional)
            {
                steps.Add(new JObject { ["stmt"] = Stmt("COMMIT", null), ["condition"] = new JObject { ["type"] = "ok", ["step"] = commitStep - 1 } });
                steps.Add(new JObject
                {
                    ["stmt"] = Stmt("ROLLBACK", null),
                    ["condition"] = new JObject { ["type"] = "not", ["cond"] = new JObject { ["type"] = "ok", ["step"] = commitStep } }
                });
            }

            var body = new JObject
            {
                ["baton"] = null,
                ["requests"] = new JArray
                {
                    new JObject { ["type"] = "batch", ["batch"] = new JObject { ["steps"] = steps } },
                    new JObject { ["type"] = "close" }
                }
            };

            using (var content = new StringContent(body.ToString(Formatting.None), Encoding.UTF8, "application/json"))
            using (var response = await http.PostAsync(url + "/v2/pipeline", content, ct).ConfigureAwait(false))
            {
                string text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                    throw new TursoSyncException("HTTP " + (int)response.StatusCode + " " + response.ReasonPhrase + ": " + Shorten(text));

                var json = JObject.Parse(text);
                var first = json["results"]?[0];
                if (first == null)
                    throw new TursoSyncException("Nieoczekiwana odpowiedź serwera: " + Shorten(text));
                if ((string)first["type"] == "error")
                    throw new TursoSyncException((string)first["error"]?["message"] ?? Shorten(text));

                var batchResult = first["response"]?["result"];
                var stepResults = batchResult?["step_results"] as JArray ?? new JArray();
                var stepErrors = batchResult?["step_errors"] as JArray ?? new JArray();

                // Błędy kroków użytkownika oraz COMMIT (ROLLBACK pomijamy).
                int lastCheckedStep = transactional ? commitStep : commitStep - 1;
                for (int i = 0; i < stepErrors.Count && i <= lastCheckedStep; i++)
                {
                    var err = stepErrors[i];
                    if (err != null && err.Type != JTokenType.Null)
                        throw new TursoSyncException("Błąd SQL w chmurze: " + ((string)err["message"] ?? err.ToString()));
                }

                var results = new List<JToken>();
                for (int i = offset; i < offset + statements.Count; i++)
                    results.Add(i < stepResults.Count ? stepResults[i] : null);
                return results;
            }
        }

        private static string Shorten(string text)
        {
            if (text == null) return string.Empty;
            return text.Length > 300 ? text.Substring(0, 300) + "..." : text;
        }
    }

    public class TableChanges
    {
        public int Added { get; set; }
        public int Updated { get; set; }
        public int Deleted { get; set; }
        public int Total { get { return Added + Updated + Deleted; } }
    }

    public class SyncResult
    {
        private static readonly Dictionary<string, string> TableNames = new Dictionary<string, string>
        {
            { "GasDataCollection", "Odczyty licznika gazu" },
            { "GasCounterExchange", "Wymiany licznika" },
            { "Prices", "Ceny" },
            { "GasDataCollectionImprooved", "Wirtualne odczyty licznika" }
        };

        public int NewTemperatureRows { get; set; }
        public Dictionary<string, TableChanges> Tables { get; } = new Dictionary<string, TableChanges>();

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Nowe pomiary temperatury: " + NewTemperatureRows);

            var changed = Tables.Where(t => t.Value.Total > 0).ToList();
            foreach (var t in changed)
            {
                string name;
                if (!TableNames.TryGetValue(t.Key, out name))
                    name = t.Key;
                sb.AppendLine(name + ": dodano " + t.Value.Added + ", zmieniono " + t.Value.Updated + ", usunięto " + t.Value.Deleted);
            }
            if (changed.Count == 0)
                sb.AppendLine("Odczyty gazu, wymiany licznika i ceny: bez zmian.");

            if (NewTemperatureRows == 0 && changed.Count == 0)
                sb.AppendLine().Append("Dane w chmurze były już aktualne.");
            return sb.ToString().TrimEnd();
        }
    }

    public class TursoSyncException : Exception
    {
        public TursoSyncException(string message) : base(message) { }
    }
}
