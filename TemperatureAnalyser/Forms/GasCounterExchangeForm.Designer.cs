namespace TemperatureAnalyser.Forms
{
    partial class GasCounterExchangeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.dtExchangeDate = new DevExpress.XtraEditors.DateEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.tbOldCounterValue = new DevExpress.XtraEditors.TextEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.tbNewCounterValue = new DevExpress.XtraEditors.TextEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.tbNote = new DevExpress.XtraEditors.TextEdit();
            this.btnSave = new DevExpress.XtraEditors.SimpleButton();
            this.btnDelete = new DevExpress.XtraEditors.SimpleButton();
            this.btnClose = new DevExpress.XtraEditors.SimpleButton();
            this.gridExchanges = new DevExpress.XtraGrid.GridControl();
            this.gridExchangesView = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.dtExchangeDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtExchangeDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbOldCounterValue.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbNewCounterValue.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbNote.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridExchanges)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridExchangesView)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(12, 12);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "Data wymiany (odczyt z tego dnia = końcowe wskazanie starego licznika)";
            // 
            // dtExchangeDate
            // 
            this.dtExchangeDate.EditValue = null;
            this.dtExchangeDate.Location = new System.Drawing.Point(12, 31);
            this.dtExchangeDate.Name = "dtExchangeDate";
            this.dtExchangeDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtExchangeDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtExchangeDate.Size = new System.Drawing.Size(150, 20);
            this.dtExchangeDate.TabIndex = 1;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(12, 60);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "Końcowe wskazanie starego licznika [m3]";
            // 
            // tbOldCounterValue
            // 
            this.tbOldCounterValue.Location = new System.Drawing.Point(12, 79);
            this.tbOldCounterValue.Name = "tbOldCounterValue";
            this.tbOldCounterValue.Size = new System.Drawing.Size(150, 20);
            this.tbOldCounterValue.TabIndex = 3;
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(12, 108);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.TabIndex = 4;
            this.labelControl3.Text = "Początkowe wskazanie nowego licznika [m3]";
            // 
            // tbNewCounterValue
            // 
            this.tbNewCounterValue.Location = new System.Drawing.Point(12, 127);
            this.tbNewCounterValue.Name = "tbNewCounterValue";
            this.tbNewCounterValue.Size = new System.Drawing.Size(150, 20);
            this.tbNewCounterValue.TabIndex = 5;
            // 
            // labelControl4
            // 
            this.labelControl4.Location = new System.Drawing.Point(12, 156);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.TabIndex = 6;
            this.labelControl4.Text = "Uwagi";
            // 
            // tbNote
            // 
            this.tbNote.Location = new System.Drawing.Point(12, 175);
            this.tbNote.Name = "tbNote";
            this.tbNote.Size = new System.Drawing.Size(320, 20);
            this.tbNote.TabIndex = 7;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(12, 210);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Zapisz";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(122, 210);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 35);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "Usuń zaznaczoną";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(232, 210);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 35);
            this.btnClose.TabIndex = 10;
            this.btnClose.Text = "Zamknij";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // gridExchanges
            // 
            this.gridExchanges.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridExchanges.Location = new System.Drawing.Point(350, 12);
            this.gridExchanges.MainView = this.gridExchangesView;
            this.gridExchanges.Name = "gridExchanges";
            this.gridExchanges.Size = new System.Drawing.Size(520, 233);
            this.gridExchanges.TabIndex = 11;
            this.gridExchanges.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridExchangesView});
            // 
            // gridExchangesView
            // 
            this.gridExchangesView.GridControl = this.gridExchanges;
            this.gridExchangesView.Name = "gridExchangesView";
            this.gridExchangesView.OptionsBehavior.Editable = false;
            this.gridExchangesView.OptionsView.ShowGroupPanel = false;
            // 
            // GasCounterExchangeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 261);
            this.Controls.Add(this.gridExchanges);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tbNote);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.tbNewCounterValue);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.tbOldCounterValue);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.dtExchangeDate);
            this.Controls.Add(this.labelControl1);
            this.MinimumSize = new System.Drawing.Size(900, 300);
            this.Name = "GasCounterExchangeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Wymiana licznika gazu";
            this.Load += new System.EventHandler(this.GasCounterExchangeForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtExchangeDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtExchangeDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbOldCounterValue.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbNewCounterValue.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbNote.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridExchanges)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridExchangesView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.DateEdit dtExchangeDate;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.TextEdit tbOldCounterValue;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit tbNewCounterValue;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.TextEdit tbNote;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnDelete;
        private DevExpress.XtraEditors.SimpleButton btnClose;
        private DevExpress.XtraGrid.GridControl gridExchanges;
        private DevExpress.XtraGrid.Views.Grid.GridView gridExchangesView;
    }
}
