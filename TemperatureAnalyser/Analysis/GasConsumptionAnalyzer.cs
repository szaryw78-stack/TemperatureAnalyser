using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SQLite;
using System.Globalization;
using System.Linq;

namespace TemperatureAnalyser.Analysis
{
    public class GasAnalysisOptions
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public bool HeatingSeasonOnly { get; set; } = true;
    }

    /// <summary>
    /// Okres pomiędzy kolejnymi rzeczywistymi odczytami licznika. Odczyt codzienny daje okres 1-dniowy,
    /// a odczyt po kilku dniach (wiersze automatic=1 rozłożone równo) - jeden okres wielodniowy.
    /// Dzień D okresu oznacza dobę gazową od ok. 8:00 dnia D do 8:00 dnia D+1.
    /// </summary>
    public class GasAnalysisInterval
    {
        [DisplayName("Od")]
        public DateTime Start { get; set; }

        [DisplayName("Do")]
        public DateTime End { get; set; }

        [DisplayName("Dni")]
        public int Days { get; set; }

        [DisplayName("Rodzaj odczytu")]
        public string ReadingType => Days == 1 ? "Codzienny" : "Interpolowany";

        [DisplayName("Zużycie [m³/d]")]
        public double UsagePerDay { get; set; }

        [DisplayName("Zużycie łącznie [m³]")]
        public double TotalUsage => UsagePerDay * Days;

        [DisplayName("Kominek [udział dni]")]
        public double FireplaceShare { get; set; }

        [DisplayName("Temp. doby [°C]")]
        public double? TempDay { get; set; }

        [DisplayName("Temp. 16-22 [°C]")]
        public double? TempEvening { get; set; }

        [DisplayName("Temp. poza 16-22 [°C]")]
        public double? TempRest { get; set; }

        [DisplayName("Sezon")]
        public string Season { get; set; }

        [Browsable(false)]
        public bool InHeatingSeason { get; set; }

        [Browsable(false)]
        public bool InSummer { get; set; }

        [Browsable(false)]
        public bool HasTemperature => TempDay.HasValue && TempEvening.HasValue && TempRest.HasValue;
    }

    public class SummaryRow
    {
        [DisplayName("Kategoria")]
        public string Category { get; set; }

        [DisplayName("Wskaźnik")]
        public string Metric { get; set; }

        [DisplayName("Wartość")]
        public string Value { get; set; }

        [DisplayName("Opis")]
        public string Comment { get; set; }
    }

    public class TemperatureBinRow
    {
        [DisplayName("Temperatura doby")]
        public string Range { get; set; }

        [DisplayName("Dni bez kominka")]
        public int DaysWithout { get; set; }

        [DisplayName("Zużycie bez kominka [m³/d]")]
        public double? UsageWithout { get; set; }

        [DisplayName("Dni z kominkiem")]
        public int DaysWith { get; set; }

        [DisplayName("Zużycie z kominkiem [m³/d]")]
        public double? UsageWith { get; set; }

        [DisplayName("Różnica [m³/d]")]
        public double? Difference { get; set; }

        [DisplayName("Różnica [%]")]
        public double? DifferencePercent { get; set; }

        [DisplayName("Uwagi")]
        public string Note { get; set; }
    }

    public class SeasonRow
    {
        [DisplayName("Sezon")]
        public string Season { get; set; }

        [DisplayName("Dni")]
        public int Days { get; set; }

        [DisplayName("Dni z kominkiem")]
        public double FireplaceDays { get; set; }

        [DisplayName("Śr. temperatura [°C]")]
        public double AvgTemperature { get; set; }

        [DisplayName("Śr. zużycie [m³/d]")]
        public double AvgUsage { get; set; }

        [DisplayName("Zużycie łącznie [m³]")]
        public double TotalUsage { get; set; }

        [DisplayName("Oszczędność kominka w sezonie [m³/d]")]
        public double? FireplaceSaving { get; set; }

        [DisplayName("Wpływ 1°C chłodniej [m³/d]")]
        public double? TemperatureEffect { get; set; }

        [DisplayName("R² sezonu")]
        public double? R2 { get; set; }

        [DisplayName("Szac. oszczędność [m³]")]
        public double? EstimatedSavingM3 { get; set; }

        [DisplayName("Szac. oszczędność [zł]")]
        public double? EstimatedSavingPln { get; set; }
    }

    public class RegressionCoefficient
    {
        [DisplayName("Model")]
        public string Model { get; set; }

        [DisplayName("Zmienna")]
        public string Variable { get; set; }

        [DisplayName("Współczynnik")]
        public double Value { get; set; }

        [DisplayName("± 95%")]
        public double Ci95 { get; set; }

        [DisplayName("Przedział od")]
        public double Low => Value - Ci95;

        [DisplayName("Przedział do")]
        public double High => Value + Ci95;

        [DisplayName("Interpretacja")]
        public string Meaning { get; set; }
    }

    public class RegressionModel
    {
        public string Name { get; set; }
        public int Observations { get; set; }
        public double Days { get; set; }
        public double R2 { get; set; }
        public double[] Beta { get; set; }
        public double[] Ci95 { get; set; }
        public List<RegressionCoefficient> Coefficients { get; } = new List<RegressionCoefficient>();

        public double Predict(params double[] x)
        {
            double y = Beta[0];
            for (int i = 0; i < x.Length; i++)
                y += Beta[i + 1] * x[i];
            return y;
        }
    }

    public class GasAnalysisResult
    {
        public GasAnalysisOptions Options { get; set; }
        public List<GasAnalysisInterval> Intervals { get; set; } = new List<GasAnalysisInterval>();
        public List<SummaryRow> Summary { get; } = new List<SummaryRow>();
        public List<TemperatureBinRow> TemperatureBins { get; } = new List<TemperatureBinRow>();
        public List<SeasonRow> Seasons { get; } = new List<SeasonRow>();
        public List<RegressionCoefficient> Coefficients { get; } = new List<RegressionCoefficient>();

        /// <summary>zużycie ~ temperatura doby + kominek</summary>
        public RegressionModel MainModel { get; set; }

        /// <summary>zużycie ~ temp. poza 16-22 + temp. 16-22 + kominek + kominek × temp. 16-22</summary>
        public RegressionModel EveningModel { get; set; }

        public double? SummerBaseline { get; set; }
        public double? GasPrice { get; set; }
    }

    /// <summary>
    /// Analiza wpływu kominka i temperatury na zużycie gazu (ważona regresja liniowa na okresach odczytów).
    /// Dane są czytane z bazy przy każdym wywołaniu Analyze, więc uwzględniają nowe odczyty.
    /// </summary>
    public class GasConsumptionAnalyzer
    {
        public const int GasDayStartHour = 8;
        public const int FireplaceFromHour = 16;
        public const int FireplaceToHour = 22;
        public const double KWhPerM3 = 11.2;

        private const int MinSamplesDay = 72;
        private const int MinSamplesEvening = 18;
        private const int MinSamplesRest = 54;
        private const int MinBinDays = 5;
        private const int MinReliableDays = 20;

        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static readonly CultureInfo Pl = CultureInfo.GetCultureInfo("pl-PL");

        private readonly string connectionString;

        public GasConsumptionAnalyzer() : this(AppDomain.CurrentDomain.BaseDirectory + @"Data\baza.db")
        {
        }

        public GasConsumptionAnalyzer(string databasePath)
        {
            connectionString = "Data Source=" + databasePath + ";Read Only=True";
        }

        public static bool IsHeatingMonth(int month) => month >= 11 || month <= 3;

        public static string SeasonOf(DateTime day)
        {
            int start = day.Month >= 9 ? day.Year : day.Year - 1;
            return start + "/" + ((start + 1) % 100).ToString("00");
        }

        public bool TryGetAvailableRange(out DateTime from, out DateTime to)
        {
            from = to = DateTime.Today;
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var cmd = new SQLiteCommand("SELECT MIN(substr(collectiondatetime,1,10)), MAX(substr(collectiondatetime,1,10)) FROM GasDataCollection WHERE collectiondatetime LIKE '____-__-__%'", connection))
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read() || reader.IsDBNull(0))
                        return false;
                    from = DateTime.ParseExact(reader.GetString(0), "yyyy-MM-dd", Inv);
                    to = DateTime.ParseExact(reader.GetString(1), "yyyy-MM-dd", Inv);
                    return true;
                }
            }
        }

        public GasAnalysisResult Analyze(GasAnalysisOptions options)
        {
            var result = new GasAnalysisResult { Options = options };
            List<GasAnalysisInterval> all;
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                all = LoadIntervals(connection);
                result.GasPrice = LoadGasPrice(connection);
            }

            var summer = all.Where(i => i.InSummer).ToList();
            if (summer.Count > 0)
                result.SummerBaseline = WeightedAverage(summer, i => i.UsagePerDay);

            result.Intervals = all
                .Where(i => i.Start >= options.From.Date && i.End <= options.To.Date && (!options.HeatingSeasonOnly || i.InHeatingSeason))
                .ToList();
            var data = result.Intervals.Where(i => i.HasTemperature).ToList();

            string hours = FireplaceFromHour + "-" + FireplaceToHour;
            result.MainModel = Regress("Podstawowy", data,
                new[] { "Temperatura doby [°C]", "Kominek (udział dni)" },
                new[] { "zmiana zużycia [m³/d] na każdy +1°C", "zmiana zużycia [m³/d] w dniu z kominkiem" },
                i => new[] { i.TempDay.Value, i.FireplaceShare });
            result.EveningModel = Regress("Wieczorny (" + hours + ")", data,
                new[] { "Temp. poza " + hours + " [°C]", "Temp. " + hours + " [°C]", "Kominek (udział dni)", "Kominek × temp. " + hours },
                new[] { "wpływ temperatury poza godzinami palenia", "wpływ temperatury w godzinach palenia (bez kominka)", "efekt kominka przy 0°C wieczorem", "zmiana efektu kominka na każdy +1°C wieczorem" },
                i => new[] { i.TempRest.Value, i.TempEvening.Value, i.FireplaceShare, i.FireplaceShare * i.TempEvening.Value });

            foreach (var model in new[] { result.MainModel, result.EveningModel }.Where(m => m != null))
                result.Coefficients.AddRange(model.Coefficients);

            BuildTemperatureBins(result, data);
            BuildSeasons(result, data);
            BuildSummary(result, data);
            return result;
        }

        private class DayRecord
        {
            public DateTime Day;
            public double Usage;
            public int Fireplace;
            public string BatchKey;
            public double? TempDay, TempEvening, TempRest;
        }

        private List<GasAnalysisInterval> LoadIntervals(SQLiteConnection connection)
        {
            var exchanges = new List<KeyValuePair<DateTime, double>>();
            using (var cmd = new SQLiteCommand("SELECT ''||exchangedate, oldcountervalue - newcountervalue FROM GasCounterExchange", connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    exchanges.Add(new KeyValuePair<DateTime, double>(DateTime.ParseExact(reader.GetString(0).Substring(0, 10), "yyyy-MM-dd", Inv), Convert.ToDouble(reader.GetValue(1))));
            }
            Func<DateTime, double> offset = day => exchanges.Where(e => e.Key < day).Sum(e => e.Value);

            var readings = new List<Tuple<DateTime, double, int, string>>();
            using (var cmd = new SQLiteCommand("SELECT substr(collectiondatetime,1,10), value, IFNULL(fireplace,0), IFNULL(''||createddatetime,'') FROM GasDataCollection WHERE collectiondatetime LIKE '____-__-__%' ORDER BY collectiondatetime", connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    readings.Add(Tuple.Create(DateTime.ParseExact(reader.GetString(0), "yyyy-MM-dd", Inv), Convert.ToDouble(reader.GetValue(1)), Convert.ToInt32(reader.GetValue(2)), reader.GetString(3)));
            }

            string shift = "'-" + GasDayStartHour + " hours'";
            string evening = "time(datetime) >= '" + FireplaceFromHour.ToString("00") + ":00:00' AND time(datetime) < '" + FireplaceToHour.ToString("00") + ":00:00'";
            var tempDay = LoadTemperatures(connection, "SELECT date(datetime," + shift + "), AVG(value), COUNT(*) FROM TemperatureData GROUP BY 1", MinSamplesDay);
            var tempEvening = LoadTemperatures(connection, "SELECT date(datetime), AVG(value), COUNT(*) FROM TemperatureData WHERE " + evening + " GROUP BY 1", MinSamplesEvening);
            var tempRest = LoadTemperatures(connection, "SELECT date(datetime," + shift + "), AVG(value), COUNT(*) FROM TemperatureData WHERE NOT (" + evening + ") GROUP BY 1", MinSamplesRest);

            var days = new List<DayRecord>();
            for (int i = 0; i < readings.Count - 1; i++)
            {
                var current = readings[i];
                var next = readings[i + 1];
                if ((next.Item1 - current.Item1).TotalDays != 1)
                    continue;

                string key = current.Item1.ToString("yyyy-MM-dd", Inv);
                var day = new DayRecord
                {
                    Day = current.Item1,
                    Usage = (next.Item2 + offset(next.Item1)) - (current.Item2 + offset(current.Item1)),
                    Fireplace = current.Item3,
                    // Wiersze zapisane jednym odczytem (interpolowane) mają ten sam czas utworzenia.
                    BatchKey = next.Item4 == "" ? "D" + key : next.Item4
                };
                double t;
                if (tempDay.TryGetValue(key, out t)) day.TempDay = t;
                if (tempEvening.TryGetValue(key, out t)) day.TempEvening = t;
                if (tempRest.TryGetValue(key, out t)) day.TempRest = t;
                days.Add(day);
            }

            var intervals = new List<GasAnalysisInterval>();
            int start = 0;
            while (start < days.Count)
            {
                int end = start;
                while (end + 1 < days.Count && days[end + 1].BatchKey == days[start].BatchKey && (days[end + 1].Day - days[end].Day).TotalDays == 1)
                    end++;

                var group = days.GetRange(start, end - start + 1);
                bool hasTemp = group.All(d => d.TempDay.HasValue && d.TempEvening.HasValue && d.TempRest.HasValue);
                intervals.Add(new GasAnalysisInterval
                {
                    Start = group[0].Day,
                    End = group[group.Count - 1].Day,
                    Days = group.Count,
                    UsagePerDay = group.Average(d => d.Usage),
                    FireplaceShare = group.Average(d => (double)d.Fireplace),
                    TempDay = hasTemp ? group.Average(d => d.TempDay.Value) : (double?)null,
                    TempEvening = hasTemp ? group.Average(d => d.TempEvening.Value) : (double?)null,
                    TempRest = hasTemp ? group.Average(d => d.TempRest.Value) : (double?)null,
                    Season = SeasonOf(group[0].Day),
                    InHeatingSeason = group.All(d => IsHeatingMonth(d.Day.Month)),
                    InSummer = group[0].Day.Month >= 6 && group[0].Day.Month <= 8
                });
                start = end + 1;
            }
            return intervals;
        }

        private static Dictionary<string, double> LoadTemperatures(SQLiteConnection connection, string sql, int minSamples)
        {
            var result = new Dictionary<string, double>();
            using (var cmd = new SQLiteCommand(sql, connection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (!reader.IsDBNull(0) && Convert.ToInt32(reader.GetValue(2)) >= minSamples)
                        result[reader.GetString(0)] = Convert.ToDouble(reader.GetValue(1));
                }
            }
            return result;
        }

        private static double? LoadGasPrice(SQLiteConnection connection)
        {
            const string sql = "SELECT SUM(value) FROM Prices WHERE key IN ('PALIWO','DYSTRYBUCJA_ZMIENNA') " +
                               "AND year*100+month = (SELECT MAX(year*100+month) FROM Prices WHERE key = 'PALIWO')";
            using (var cmd = new SQLiteCommand(sql, connection))
            {
                var value = cmd.ExecuteScalar();
                return value == null || value is DBNull ? (double?)null : Convert.ToDouble(value);
            }
        }

        private static double WeightedAverage(IEnumerable<GasAnalysisInterval> items, Func<GasAnalysisInterval, double> selector)
        {
            double sum = 0, weight = 0;
            foreach (var i in items)
            {
                sum += i.Days * selector(i);
                weight += i.Days;
            }
            return weight > 0 ? sum / weight : double.NaN;
        }

        /// <summary>Ważona (liczbą dni okresu) regresja liniowa metodą najmniejszych kwadratów.</summary>
        private static RegressionModel Regress(string name, List<GasAnalysisInterval> data, string[] names, string[] meanings, Func<GasAnalysisInterval, double[]> features)
        {
            int k = names.Length + 1;
            if (data.Count < k + 3 || !data.Any(i => i.FireplaceShare > 0) || !data.Any(i => i.FireplaceShare < 1))
                return null;

            var x = data.Select(i => new[] { 1.0 }.Concat(features(i)).ToArray()).ToList();
            var xtx = new double[k, k];
            var xty = new double[k];
            for (int t = 0; t < data.Count; t++)
            {
                double w = data[t].Days;
                for (int i = 0; i < k; i++)
                {
                    xty[i] += w * x[t][i] * data[t].UsagePerDay;
                    for (int j = 0; j < k; j++)
                        xtx[i, j] += w * x[t][i] * x[t][j];
                }
            }

            var inv = Invert(xtx);
            if (inv == null)
                return null;

            var beta = new double[k];
            for (int i = 0; i < k; i++)
                for (int j = 0; j < k; j++)
                    beta[i] += inv[i, j] * xty[j];

            double totalWeight = data.Sum(i => (double)i.Days);
            double mean = data.Sum(i => i.Days * i.UsagePerDay) / totalWeight;
            double sse = 0, sst = 0;
            for (int t = 0; t < data.Count; t++)
            {
                double predicted = 0;
                for (int i = 0; i < k; i++)
                    predicted += beta[i] * x[t][i];
                sse += data[t].Days * Math.Pow(data[t].UsagePerDay - predicted, 2);
                sst += data[t].Days * Math.Pow(data[t].UsagePerDay - mean, 2);
            }
            double s2 = sse / (data.Count - k);

            var model = new RegressionModel
            {
                Name = name,
                Observations = data.Count,
                Days = totalWeight,
                R2 = sst > 0 ? 1 - sse / sst : 0,
                Beta = beta,
                Ci95 = Enumerable.Range(0, k).Select(i => 1.96 * Math.Sqrt(Math.Max(0, s2 * inv[i, i]))).ToArray()
            };
            string label = string.Format(Pl, "{0} (R² = {1:N2}; okresów {2}, dni {3:N0})", name, model.R2, model.Observations, model.Days);
            var allNames = new[] { "Stała" }.Concat(names).ToArray();
            var allMeanings = new[] { "zużycie [m³/d] przy 0°C bez kominka" }.Concat(meanings).ToArray();
            for (int i = 0; i < k; i++)
                model.Coefficients.Add(new RegressionCoefficient { Model = label, Variable = allNames[i], Value = beta[i], Ci95 = model.Ci95[i], Meaning = allMeanings[i] });
            return model;
        }

        private static double[,] Invert(double[,] a)
        {
            int n = a.GetLength(0);
            var m = new double[n, 2 * n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    m[i, j] = a[i, j];
                m[i, n + i] = 1;
            }
            for (int i = 0; i < n; i++)
            {
                int pivot = i;
                for (int r = i + 1; r < n; r++)
                    if (Math.Abs(m[r, i]) > Math.Abs(m[pivot, i]))
                        pivot = r;
                if (Math.Abs(m[pivot, i]) < 1e-10)
                    return null;
                for (int j = 0; j < 2 * n; j++)
                {
                    var tmp = m[i, j]; m[i, j] = m[pivot, j]; m[pivot, j] = tmp;
                }
                double v = m[i, i];
                for (int j = 0; j < 2 * n; j++)
                    m[i, j] /= v;
                for (int r = 0; r < n; r++)
                {
                    if (r == i) continue;
                    double f = m[r, i];
                    for (int j = 0; j < 2 * n; j++)
                        m[r, j] -= f * m[i, j];
                }
            }
            var result = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    result[i, j] = m[i, n + j];
            return result;
        }

        private static void BuildTemperatureBins(GasAnalysisResult result, List<GasAnalysisInterval> data)
        {
            double[] edges = { double.NegativeInfinity, -5, -2, 0, 2, 4, 6, double.PositiveInfinity };
            var pure = data.Where(i => i.FireplaceShare == 0 || i.FireplaceShare == 1).ToList();
            for (int b = 0; b < edges.Length - 1; b++)
            {
                double lo = edges[b], hi = edges[b + 1];
                var bin = pure.Where(i => i.TempDay >= lo && i.TempDay < hi).ToList();
                var without = bin.Where(i => i.FireplaceShare == 0).ToList();
                var with = bin.Where(i => i.FireplaceShare == 1).ToList();
                var row = new TemperatureBinRow
                {
                    Range = double.IsNegativeInfinity(lo) ? "poniżej " + hi + " °C"
                          : double.IsPositiveInfinity(hi) ? lo + " °C i więcej"
                          : lo + " … " + hi + " °C",
                    DaysWithout = without.Sum(i => i.Days),
                    DaysWith = with.Sum(i => i.Days),
                    UsageWithout = without.Count > 0 ? WeightedAverage(without, i => i.UsagePerDay) : (double?)null,
                    UsageWith = with.Count > 0 ? WeightedAverage(with, i => i.UsagePerDay) : (double?)null
                };
                if (row.UsageWith.HasValue && row.UsageWithout.HasValue)
                {
                    row.Difference = row.UsageWith - row.UsageWithout;
                    row.DifferencePercent = 100 * row.Difference / row.UsageWithout;
                }
                if (row.DaysWith < MinBinDays || row.DaysWithout < MinBinDays)
                    row.Note = "mało danych - porównanie niewiarygodne";
                result.TemperatureBins.Add(row);
            }
        }

        private static void BuildSeasons(GasAnalysisResult result, List<GasAnalysisInterval> data)
        {
            double? saving = result.MainModel != null ? -result.MainModel.Beta[2] : (double?)null;
            foreach (var group in data.GroupBy(i => i.Season).OrderBy(g => g.Key))
            {
                var items = group.ToList();
                var row = new SeasonRow
                {
                    Season = group.Key,
                    Days = items.Sum(i => i.Days),
                    FireplaceDays = items.Sum(i => i.Days * i.FireplaceShare),
                    AvgTemperature = WeightedAverage(items, i => i.TempDay.Value),
                    AvgUsage = WeightedAverage(items, i => i.UsagePerDay),
                    TotalUsage = items.Sum(i => i.TotalUsage)
                };
                if (row.FireplaceDays >= MinBinDays && row.Days - row.FireplaceDays >= MinBinDays)
                {
                    var model = Regress(group.Key, items, new[] { "t", "k" }, new[] { "", "" }, i => new[] { i.TempDay.Value, i.FireplaceShare });
                    if (model != null)
                    {
                        row.FireplaceSaving = -model.Beta[2];
                        row.TemperatureEffect = -model.Beta[1];
                        row.R2 = model.R2;
                    }
                }
                if (saving.HasValue)
                {
                    row.EstimatedSavingM3 = saving * row.FireplaceDays;
                    if (result.GasPrice.HasValue)
                        row.EstimatedSavingPln = row.EstimatedSavingM3 * result.GasPrice;
                }
                result.Seasons.Add(row);
            }
        }

        private static void BuildSummary(GasAnalysisResult result, List<GasAnalysisInterval> data)
        {
            var o = result.Options;
            Action<string, string, string, string> add = (cat, metric, val, desc) => result.Summary.Add(new SummaryRow { Category = cat, Metric = metric, Value = val, Comment = desc });
            Func<string, object[], string> f = (fmt, args) => string.Format(Pl, fmt, args);

            const string cData = "1. Dane";
            add(cData, "Zakres analizy", f("{0:dd.MM.yyyy} - {1:dd.MM.yyyy}", new object[] { o.From, o.To }),
                o.HeatingSeasonOnly ? "tylko sezon grzewczy (XI-III)" : "wszystkie miesiące");
            int daily = data.Count(i => i.Days == 1);
            var multi = data.Where(i => i.Days > 1).ToList();
            add(cData, "Dni w analizie", data.Sum(i => i.Days).ToString(),
                f("{0} okresów: {1} odczytów codziennych, {2} okresów interpolowanych ({3} dni)", new object[] { data.Count, daily, multi.Count, multi.Sum(i => i.Days) }));
            int skipped = result.Intervals.Where(i => !i.HasTemperature).Sum(i => i.Days);
            if (skipped > 0)
                add(cData, "Dni pominięte", skipped.ToString(), "brak wystarczających pomiarów temperatury");
            double fpDays = data.Sum(i => i.Days * i.FireplaceShare);
            add(cData, "Dni z kominkiem / bez", f("{0:N0} / {1:N0}", new object[] { fpDays, data.Sum(i => i.Days) - fpDays }),
                "doba gazowa od " + GasDayStartHour + ":00 do " + GasDayStartHour + ":00 dnia następnego");
            if (fpDays < MinReliableDays || data.Sum(i => i.Days) - fpDays < MinReliableDays)
                add(cData, "Uwaga", "mało danych",
                    f("dla wiarygodnych wyników potrzeba co najmniej ok. {0} dni z kominkiem i {0} bez kominka - wyniki poniżej traktuj orientacyjnie", new object[] { MinReliableDays }));

            var with = data.Where(i => i.FireplaceShare == 1).ToList();
            var without = data.Where(i => i.FireplaceShare == 0).ToList();
            const string cFire = "2. Kominek";
            if (with.Count > 0 && without.Count > 0)
                add(cFire, "Średnie zużycie (bez korekty temperatury)",
                    f("z kominkiem {0:N2} m³/d, bez {1:N2} m³/d", new object[] { WeightedAverage(with, i => i.UsagePerDay), WeightedAverage(without, i => i.UsagePerDay) }),
                    f("średnia temp.: z kominkiem {0:N1} °C, bez {1:N1} °C - kominek pali się w zimniejsze dni, dlatego prosta różnica zaniża efekt",
                        new object[] { WeightedAverage(with, i => i.TempDay.Value), WeightedAverage(without, i => i.TempDay.Value) }));

            var m = result.MainModel;
            if (m == null)
            {
                add(cFire, "Model", "za mało danych", "wybierz szerszy zakres dat (potrzebne są dni z kominkiem i bez kominka)");
                return;
            }

            double saving = -m.Beta[2];
            double avgTemp = WeightedAverage(data, i => i.TempDay.Value);
            double noFire = m.Predict(avgTemp, 0);
            add(cFire, "Oszczędność gazu dzięki kominkowi", f("{0:N2} m³/d", new object[] { saving }),
                f("przy tej samej temperaturze; przedział ufności 95%: {0:N2} - {1:N2} m³/d", new object[] { saving - m.Ci95[2], saving + m.Ci95[2] }));
            add(cFire, "Oszczędność procentowa", f("{0:N0}%", new object[] { 100 * saving / noFire }),
                f("przy średniej temp. {0:N1} °C: {1:N2} → {2:N2} m³/d", new object[] { avgTemp, noFire, noFire - saving }));
            if (result.SummerBaseline.HasValue && noFire > result.SummerBaseline.Value)
                add(cFire, "Udział kominka w ogrzewaniu", f("{0:N0}%", new object[] { 100 * saving / (noFire - result.SummerBaseline.Value) }),
                    f("po odjęciu zużycia bazowego (CWU, kuchnia) {0:N2} m³/d", new object[] { result.SummerBaseline.Value }));
            int hours = FireplaceToHour - FireplaceFromHour;
            add(cFire, "Zastąpiona moc kotła", f("{0:N2} m³/h ≈ {1:N1} kW", new object[] { saving / hours, saving / hours * KWhPerM3 }),
                f("przy paleniu {0}:00-{1}:00 ({2} h), {3:N1} kWh/m³", new object[] { FireplaceFromHour, FireplaceToHour, hours, KWhPerM3 }));

            var e = result.EveningModel;
            if (e != null)
            {
                Func<double, double> eveningSaving = t => -(e.Beta[3] + e.Beta[4] * t);
                add(cFire, "Oszczędność wg temperatury wieczoru",
                    f("-5 °C: {0:N2}   0 °C: {1:N2}   +5 °C: {2:N2} m³/d", new object[] { eveningSaving(-5), eveningSaving(0), eveningSaving(5) }),
                    f("średnia temperatura w godzinach {0}-{1} (model wieczorny; niepewność nachylenia ± {2:N2} m³/d na 1 °C)", new object[] { FireplaceFromHour, FireplaceToHour, e.Ci95[4] }));
            }

            add(cFire, "Oszczędność w wybranym okresie", f("{0:N0} m³", new object[] { saving * fpDays }),
                result.GasPrice.HasValue
                    ? f("≈ {0:N0} zł przy cenie {1:N3} zł/m³ (paliwo + dystrybucja zmienna, bez kosztu drewna)", new object[] { saving * fpDays * result.GasPrice.Value, result.GasPrice.Value })
                    : "brak cen w tabeli Prices");

            const string cTemp = "3. Temperatura";
            double perDegree = -m.Beta[1];
            add(cTemp, "Wpływ 1 °C na zużycie", f("{0:N2} m³/d", new object[] { perDegree }),
                f("o tyle więcej gazu na dobę na każdy 1 °C chłodniej (95%: {0:N2} - {1:N2})", new object[] { perDegree - m.Ci95[1], perDegree + m.Ci95[1] }));
            add(cTemp, "Doba -5 °C vs +5 °C", f("+{0:N1} m³/d", new object[] { 10 * perDegree }), "różnica zużycia przy tym samym trybie grzania");
            add(cTemp, "Model: zużycie bez kominka", f("{0:N2} - {1:N3} × T m³/d", new object[] { m.Beta[0], perDegree }), "T - średnia temperatura doby gazowej");
            add(cTemp, "Model: zużycie z kominkiem", f("{0:N2} - {1:N3} × T m³/d", new object[] { m.Beta[0] + m.Beta[2], perDegree }), "");
            add(cTemp, "Dopasowanie modelu (R²)", f("{0:N2}", new object[] { m.R2 }), "część zmienności zużycia wyjaśniona przez temperaturę i kominek");
            if (result.SummerBaseline.HasValue)
                add(cTemp, "Zużycie bazowe (lato VI-VIII)", f("{0:N2} m³/d", new object[] { result.SummerBaseline.Value }), "ciepła woda i kuchnia - z całej historii");
        }
    }
}
