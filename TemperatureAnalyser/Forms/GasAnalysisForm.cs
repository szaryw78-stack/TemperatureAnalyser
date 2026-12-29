using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TemperatureAnalyser.Analysis;

namespace TemperatureAnalyser.Forms
{
    public partial class GasAnalysisForm : XtraForm
    {
        private const int MinChartDays = 5;
        private static readonly System.Drawing.Color ColorWithout = System.Drawing.Color.FromArgb(70, 140, 200);
        private static readonly System.Drawing.Color ColorWith = System.Drawing.Color.FromArgb(220, 90, 70);

        private readonly GasConsumptionAnalyzer analyzer = new GasConsumptionAnalyzer();
        private DateTime dataFrom, dataTo;

        public GasAnalysisForm()
        {
            InitializeComponent();
            foreach (var view in new[] { gridSummaryView, gridBinsView, gridSeasonsView, gridModelsView, gridIntervalsView })
            {
                view.OptionsBehavior.Editable = false;
                view.OptionsView.ShowGroupPanel = false;
                view.OptionsView.ColumnAutoWidth = true;
                view.OptionsView.ColumnHeaderAutoHeight = DefaultBoolean.True;
                view.Appearance.HeaderPanel.TextOptions.WordWrap = WordWrap.Wrap;
            }
            gridIntervalsView.OptionsView.ShowGroupPanel = true;
            gridIntervalsView.OptionsView.ShowAutoFilterRow = true;
            gridIntervalsView.OptionsView.ColumnAutoWidth = false;
            gridSummaryView.OptionsView.RowAutoHeight = true;
            gridSummaryView.OptionsView.ShowIndicator = false;
            gridModelsView.OptionsView.RowAutoHeight = true;
        }

        private async void GasAnalysisForm_Load(object sender, EventArgs e)
        {
            try
            {
                if (!analyzer.TryGetAvailableRange(out dataFrom, out dataTo))
                {
                    XtraMessageBox.Show("Brak odczytów licznika gazu w bazie.", "Analiza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Nie udało się odczytać danych: " + ex.Message, "Analiza", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            dtFrom.EditValue = dataFrom;
            dtTo.EditValue = dataTo;
            await CalculateAsync();
        }

        private async void btnCalculate_Click(object sender, EventArgs e)
        {
            await CalculateAsync();
        }

        private async void btnAllData_Click(object sender, EventArgs e)
        {
            dtFrom.EditValue = dataFrom;
            dtTo.EditValue = dataTo;
            await CalculateAsync();
        }

        private async void btnLastSeason_Click(object sender, EventArgs e)
        {
            int startYear = dataTo.Month >= 11 ? dataTo.Year : dataTo.Year - 1;
            var to = new DateTime(startYear + 1, 3, 31);
            dtFrom.EditValue = new DateTime(startYear, 11, 1);
            dtTo.EditValue = to < dataTo ? to : dataTo;
            chkHeatingSeasonOnly.Checked = true;
            await CalculateAsync();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async Task CalculateAsync()
        {
            if (!(dtFrom.EditValue is DateTime) || !(dtTo.EditValue is DateTime) || (DateTime)dtFrom.EditValue > (DateTime)dtTo.EditValue)
            {
                XtraMessageBox.Show("Podaj poprawny zakres dat (Od <= Do).", "Analiza", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var options = new GasAnalysisOptions
            {
                From = ((DateTime)dtFrom.EditValue).Date,
                To = ((DateTime)dtTo.EditValue).Date,
                HeatingSeasonOnly = chkHeatingSeasonOnly.Checked
            };

            panelFilter.Enabled = false;
            lblHeadline.Text = "Trwa przeliczanie analizy...";
            UseWaitCursor = true;
            try
            {
                // Dane są za każdym razem czytane z bazy, więc analiza uwzględnia nowe odczyty.
                var result = await Task.Run(() => analyzer.Analyze(options));
                ShowResult(result);
            }
            catch (Exception ex)
            {
                lblHeadline.Text = "Błąd analizy";
                XtraMessageBox.Show("Błąd podczas analizy: " + ex.Message, "Analiza", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
                panelFilter.Enabled = true;
            }
        }

        private void ShowResult(GasAnalysisResult result)
        {
            lblHeadline.Text = BuildHeadline(result);

            Bind(gridSummary, gridSummaryView, result.Summary);
            var category = gridSummaryView.Columns["Category"];
            category.GroupIndex = 0;
            gridSummaryView.Columns["Metric"].Width = 220;
            gridSummaryView.Columns["Value"].Width = 260;
            gridSummaryView.Columns["Value"].AppearanceCell.Font = new System.Drawing.Font(gridSummary.Font, System.Drawing.FontStyle.Bold);
            gridSummaryView.Columns["Comment"].Width = 600;
            gridSummaryView.Columns["Comment"].ColumnEdit = new RepositoryItemMemoEdit { WordWrap = true };
            gridSummaryView.OptionsView.ShowGroupedColumns = false;
            gridSummaryView.ExpandAllGroups();

            Bind(gridBins, gridBinsView, result.TemperatureBins);
            Format(gridBinsView, "DifferencePercent", "N0");

            Bind(gridSeasons, gridSeasonsView, result.Seasons);
            Format(gridSeasonsView, "FireplaceDays", "N0");
            Format(gridSeasonsView, "TotalUsage", "N0");
            Format(gridSeasonsView, "AvgTemperature", "N1");
            Format(gridSeasonsView, "EstimatedSavingM3", "N0");
            Format(gridSeasonsView, "EstimatedSavingPln", "N0");

            Bind(gridModels, gridModelsView, result.Coefficients);
            foreach (var name in new[] { "Value", "Ci95", "Low", "High" })
                Format(gridModelsView, name, "N3");
            gridModelsView.Columns["Model"].GroupIndex = 0;
            gridModelsView.Columns["Meaning"].Width = 400;
            gridModelsView.ExpandAllGroups();

            Bind(gridIntervals, gridIntervalsView, result.Intervals);
            Format(gridIntervalsView, "FireplaceShare", "P0");
            Format(gridIntervalsView, "TempDay", "N1");
            Format(gridIntervalsView, "TempEvening", "N1");
            Format(gridIntervalsView, "TempRest", "N1");
            gridIntervalsView.BestFitColumns();

            FillBinsChart(result);
            FillScatterChart(result);
        }

        private static string BuildHeadline(GasAnalysisResult result)
        {
            var m = result.MainModel;
            if (m == null)
                return "<b>Za mało danych do analizy w wybranym zakresie.</b> Wybierz szerszy zakres dat - potrzebne są dni z kominkiem i bez kominka.";

            double saving = -m.Beta[2];
            double avgTemp = result.Intervals.Where(i => i.HasTemperature).Sum(i => i.Days * i.TempDay.Value) / m.Days;
            double percent = 100 * saving / m.Predict(avgTemp, 0);
            string text = string.Format("Kominek oszczędza średnio <b>{0:N2} m³ gazu na dobę</b> (<b>{1:N0}%</b>)   •   " +
                                        "każdy 1 °C chłodniej to <b>+{2:N2} m³/d</b>   •   R² = {3:N2}, dni: {4:N0}",
                                        saving, percent, -m.Beta[1], m.R2, m.Days);
            if (result.GasPrice.HasValue)
            {
                double fireplaceDays = result.Intervals.Where(i => i.HasTemperature).Sum(i => i.Days * i.FireplaceShare);
                text += string.Format("   •   oszczędność w okresie: <b>{0:N0} m³ ≈ {1:N0} zł</b>", saving * fireplaceDays, saving * fireplaceDays * result.GasPrice.Value);
            }
            return text;
        }

        private static void Bind(GridControl grid, GridView view, IList data)
        {
            grid.BeginUpdate();
            try
            {
                view.Columns.Clear();
                grid.DataSource = null;
                grid.DataSource = data;
                view.PopulateColumns();
                foreach (DevExpress.XtraGrid.Columns.GridColumn column in view.Columns)
                {
                    var type = Nullable.GetUnderlyingType(column.ColumnType) ?? column.ColumnType;
                    if (type == typeof(double))
                    {
                        column.DisplayFormat.FormatType = FormatType.Numeric;
                        column.DisplayFormat.FormatString = "N2";
                    }
                    else if (type == typeof(DateTime))
                    {
                        column.DisplayFormat.FormatType = FormatType.DateTime;
                        column.DisplayFormat.FormatString = "dd.MM.yyyy";
                    }
                }
            }
            finally
            {
                grid.EndUpdate();
            }
        }

        private static void Format(GridView view, string column, string format)
        {
            var col = view.Columns[column];
            if (col != null)
                col.DisplayFormat.FormatString = format;
        }

        private void FillBinsChart(GasAnalysisResult result)
        {
            chartBins.Series.Clear();
            chartBins.Titles.Clear();
            chartBins.Titles.Add(new ChartTitle { Text = "Średnie dobowe zużycie gazu wg temperatury doby [m³/d]" });

            var without = new Series("Bez kominka", ViewType.Bar);
            var with = new Series("Z kominkiem", ViewType.Bar);
            foreach (var bin in result.TemperatureBins)
            {
                // Przedziały z kilkoma dniami tylko zaciemniają wykres - zostają w tabeli z adnotacją.
                // Pusty punkt zachowuje kolejność kategorii na osi.
                without.Points.Add(bin.UsageWithout.HasValue && bin.DaysWithout >= MinChartDays
                    ? new SeriesPoint(bin.Range, Math.Round(bin.UsageWithout.Value, 2))
                    : new SeriesPoint(bin.Range));
                with.Points.Add(bin.UsageWith.HasValue && bin.DaysWith >= MinChartDays
                    ? new SeriesPoint(bin.Range, Math.Round(bin.UsageWith.Value, 2))
                    : new SeriesPoint(bin.Range));
            }
            without.View.Color = ColorWithout;
            with.View.Color = ColorWith;
            foreach (var s in new[] { without, with })
            {
                s.ArgumentScaleType = ScaleType.Qualitative;
                s.LabelsVisibility = DefaultBoolean.True;
                s.Label.TextPattern = "{V:N2}";
            }
            chartBins.Series.AddRange(new[] { without, with });
            chartBins.Legend.Visibility = DefaultBoolean.True;
        }

        private void FillScatterChart(GasAnalysisResult result)
        {
            chartScatter.Series.Clear();
            chartScatter.Titles.Clear();
            chartScatter.Titles.Add(new ChartTitle { Text = "Dobowe zużycie gazu a średnia temperatura doby (każdy punkt to okres odczytu)" });

            var data = result.Intervals.Where(i => i.HasTemperature).ToList();
            var without = new Series("Bez kominka", ViewType.Point);
            var with = new Series("Z kominkiem", ViewType.Point);
            var mixed = new Series("Okres mieszany", ViewType.Point);
            foreach (var i in data)
            {
                var target = i.FireplaceShare == 0 ? without : i.FireplaceShare == 1 ? with : mixed;
                target.Points.Add(new SeriesPoint(Math.Round(i.TempDay.Value, 2), Math.Round(i.UsagePerDay, 2)));
            }
            chartScatter.Series.AddRange(new[] { without, with, mixed });

            var m = result.MainModel;
            if (m != null && data.Count > 0)
            {
                double min = Math.Floor(data.Min(i => i.TempDay.Value));
                double max = Math.Ceiling(data.Max(i => i.TempDay.Value));
                var lineWithout = new Series("Model - bez kominka", ViewType.Line);
                var lineWith = new Series("Model - z kominkiem", ViewType.Line);
                foreach (var t in new[] { min, max })
                {
                    lineWithout.Points.Add(new SeriesPoint(t, Math.Round(m.Predict(t, 0), 2)));
                    lineWith.Points.Add(new SeriesPoint(t, Math.Round(m.Predict(t, 1), 2)));
                }
                chartScatter.Series.AddRange(new[] { lineWithout, lineWith });
                lineWithout.View.Color = ColorWithout;
                lineWith.View.Color = ColorWith;
            }
            without.View.Color = ColorWithout;
            with.View.Color = ColorWith;
            mixed.View.Color = System.Drawing.Color.FromArgb(140, 180, 120);

            foreach (Series s in chartScatter.Series)
                s.ArgumentScaleType = ScaleType.Numerical;

            if (chartScatter.Diagram is XYDiagram diagram)
            {
                diagram.AxisX.Title.Text = "Średnia temperatura doby [°C]";
                diagram.AxisX.Title.Visibility = DefaultBoolean.True;
                diagram.AxisY.Title.Text = "Zużycie gazu [m³/d]";
                diagram.AxisY.Title.Visibility = DefaultBoolean.True;
            }
            chartScatter.Legend.Visibility = DefaultBoolean.True;
        }
    }
}
