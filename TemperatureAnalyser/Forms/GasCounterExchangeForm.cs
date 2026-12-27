using DevExpress.XtraEditors;
using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace TemperatureAnalyser.Forms
{
    public partial class GasCounterExchangeForm : DevExpress.XtraEditors.XtraForm
    {
        ApplicationConfig apc = new ApplicationConfig();

        public bool DataChanged { get; private set; }

        public GasCounterExchangeForm()
        {
            InitializeComponent();
        }

        private void GasCounterExchangeForm_Load(object sender, EventArgs e)
        {
            dtExchangeDate.EditValue = DateTime.Now.Date;
            tbOldCounterValue.Text = "0";
            tbNewCounterValue.Text = "0";
            tbNote.Text = string.Empty;
            LoadExchanges();
        }

        private void LoadExchanges()
        {
            gridExchanges.DataSource = apc.GetGasCounterExchanges().OrderByDescending(i => i.ExchangeDate).ToList();
            gridExchangesView.PopulateColumns();
            gridExchangesView.Columns["Id"].Visible = false;
            gridExchangesView.Columns["CreatedDatetime"].Visible = false;
            gridExchangesView.Columns["ExchangeDate"].Caption = "Data wymiany";
            gridExchangesView.Columns["OldCounterValue"].Caption = "Końcowe wskazanie starego";
            gridExchangesView.Columns["NewCounterValue"].Caption = "Początkowe wskazanie nowego";
            gridExchangesView.Columns["Note"].Caption = "Uwagi";
            gridExchangesView.BestFitColumns();
        }

        private static bool TryParseCounter(string text, out double value)
        {
            return double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value)
                || double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dtExchangeDate.EditValue == null)
            {
                XtraMessageBox.Show("Podaj datę wymiany licznika", "INFO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryParseCounter(tbOldCounterValue.Text, out double oldValue) || !TryParseCounter(tbNewCounterValue.Text, out double newValue))
            {
                XtraMessageBox.Show("Niepoprawne wskazanie licznika", "INFO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime exchangeDate = ((DateTime)dtExchangeDate.EditValue).Date;
            if (apc.GetGasCounterExchanges().Any(i => i.ExchangeDate.Date == exchangeDate))
            {
                XtraMessageBox.Show("Wymiana licznika w tym dniu jest już zarejestrowana", "INFO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            apc.InsertGasCounterExchange(new DataCollector.GasCounterExchange
            {
                ExchangeDate = exchangeDate,
                OldCounterValue = oldValue,
                NewCounterValue = newValue,
                Note = tbNote.Text
            });
            DataChanged = true;
            XtraMessageBox.Show("Wymiana licznika została zapisana");
            LoadExchanges();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var row = gridExchangesView.GetFocusedRow() as DataCollector.GasCounterExchange;
            if (row == null)
            {
                XtraMessageBox.Show("Zaznacz wymianę do usunięcia");
                return;
            }

            var res = XtraMessageBox.Show("Czy usunąć wymianę licznika z dnia " + row.ExchangeDate.ToShortDateString() + "?", "PYTANIE", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                apc.DeleteGasCounterExchange(row.Id);
                DataChanged = true;
                LoadExchanges();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
