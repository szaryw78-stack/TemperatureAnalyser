namespace TemperatureAnalyser.Forms
{
    partial class GasAnalysisForm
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
            this.panelFilter = new DevExpress.XtraEditors.PanelControl();
            this.lblFrom = new DevExpress.XtraEditors.LabelControl();
            this.dtFrom = new DevExpress.XtraEditors.DateEdit();
            this.lblTo = new DevExpress.XtraEditors.LabelControl();
            this.dtTo = new DevExpress.XtraEditors.DateEdit();
            this.chkHeatingSeasonOnly = new DevExpress.XtraEditors.CheckEdit();
            this.btnCalculate = new DevExpress.XtraEditors.SimpleButton();
            this.btnAllData = new DevExpress.XtraEditors.SimpleButton();
            this.btnLastSeason = new DevExpress.XtraEditors.SimpleButton();
            this.btnClose = new DevExpress.XtraEditors.SimpleButton();
            this.lblHeadline = new DevExpress.XtraEditors.LabelControl();
            this.tabs = new DevExpress.XtraTab.XtraTabControl();
            this.tabSummary = new DevExpress.XtraTab.XtraTabPage();
            this.gridSummary = new DevExpress.XtraGrid.GridControl();
            this.gridSummaryView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.tabBins = new DevExpress.XtraTab.XtraTabPage();
            this.splitBins = new DevExpress.XtraEditors.SplitContainerControl();
            this.gridBins = new DevExpress.XtraGrid.GridControl();
            this.gridBinsView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.chartBins = new DevExpress.XtraCharts.ChartControl();
            this.tabScatter = new DevExpress.XtraTab.XtraTabPage();
            this.chartScatter = new DevExpress.XtraCharts.ChartControl();
            this.tabSeasons = new DevExpress.XtraTab.XtraTabPage();
            this.gridSeasons = new DevExpress.XtraGrid.GridControl();
            this.gridSeasonsView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.tabModels = new DevExpress.XtraTab.XtraTabPage();
            this.gridModels = new DevExpress.XtraGrid.GridControl();
            this.gridModelsView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.tabIntervals = new DevExpress.XtraTab.XtraTabPage();
            this.gridIntervals = new DevExpress.XtraGrid.GridControl();
            this.gridIntervalsView = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.panelFilter)).BeginInit();
            this.panelFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtFrom.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtFrom.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTo.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkHeatingSeasonOnly.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabs)).BeginInit();
            this.tabs.SuspendLayout();
            this.tabSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSummaryView)).BeginInit();
            this.tabBins.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitBins)).BeginInit();
            this.splitBins.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridBins)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridBinsView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartBins)).BeginInit();
            this.tabScatter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartScatter)).BeginInit();
            this.tabSeasons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSeasons)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSeasonsView)).BeginInit();
            this.tabModels.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridModels)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridModelsView)).BeginInit();
            this.tabIntervals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridIntervals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridIntervalsView)).BeginInit();
            this.SuspendLayout();
            // 
            // panelFilter
            // 
            this.panelFilter.Controls.Add(this.lblFrom);
            this.panelFilter.Controls.Add(this.dtFrom);
            this.panelFilter.Controls.Add(this.lblTo);
            this.panelFilter.Controls.Add(this.dtTo);
            this.panelFilter.Controls.Add(this.chkHeatingSeasonOnly);
            this.panelFilter.Controls.Add(this.btnCalculate);
            this.panelFilter.Controls.Add(this.btnAllData);
            this.panelFilter.Controls.Add(this.btnLastSeason);
            this.panelFilter.Controls.Add(this.btnClose);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new System.Drawing.Size(1184, 48);
            this.panelFilter.TabIndex = 0;
            // 
            // lblFrom
            // 
            this.lblFrom.Location = new System.Drawing.Point(12, 17);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.TabIndex = 0;
            this.lblFrom.Text = "Od:";
            // 
            // dtFrom
            // 
            this.dtFrom.EditValue = null;
            this.dtFrom.Location = new System.Drawing.Point(36, 14);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtFrom.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtFrom.Size = new System.Drawing.Size(110, 20);
            this.dtFrom.TabIndex = 1;
            // 
            // lblTo
            // 
            this.lblTo.Location = new System.Drawing.Point(158, 17);
            this.lblTo.Name = "lblTo";
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "Do:";
            // 
            // dtTo
            // 
            this.dtTo.EditValue = null;
            this.dtTo.Location = new System.Drawing.Point(182, 14);
            this.dtTo.Name = "dtTo";
            this.dtTo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtTo.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtTo.Size = new System.Drawing.Size(110, 20);
            this.dtTo.TabIndex = 3;
            // 
            // chkHeatingSeasonOnly
            // 
            this.chkHeatingSeasonOnly.EditValue = true;
            this.chkHeatingSeasonOnly.Location = new System.Drawing.Point(306, 14);
            this.chkHeatingSeasonOnly.Name = "chkHeatingSeasonOnly";
            this.chkHeatingSeasonOnly.Properties.Caption = "Tylko sezon grzewczy (XI-III)";
            this.chkHeatingSeasonOnly.Size = new System.Drawing.Size(180, 20);
            this.chkHeatingSeasonOnly.TabIndex = 4;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(496, 11);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(100, 26);
            this.btnCalculate.TabIndex = 5;
            this.btnCalculate.Text = "Przelicz";
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnAllData
            // 
            this.btnAllData.Location = new System.Drawing.Point(606, 11);
            this.btnAllData.Name = "btnAllData";
            this.btnAllData.Size = new System.Drawing.Size(100, 26);
            this.btnAllData.TabIndex = 6;
            this.btnAllData.Text = "Wszystkie dane";
            this.btnAllData.Click += new System.EventHandler(this.btnAllData_Click);
            // 
            // btnLastSeason
            // 
            this.btnLastSeason.Location = new System.Drawing.Point(716, 11);
            this.btnLastSeason.Name = "btnLastSeason";
            this.btnLastSeason.Size = new System.Drawing.Size(110, 26);
            this.btnLastSeason.TabIndex = 7;
            this.btnLastSeason.Text = "Ostatni sezon";
            this.btnLastSeason.Click += new System.EventHandler(this.btnLastSeason_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(1072, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 26);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "Zamknij";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblHeadline
            // 
            this.lblHeadline.AllowHtmlString = true;
            this.lblHeadline.Appearance.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblHeadline.Appearance.Options.UseFont = true;
            this.lblHeadline.Appearance.Options.UseTextOptions = true;
            this.lblHeadline.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblHeadline.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblHeadline.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeadline.Location = new System.Drawing.Point(0, 48);
            this.lblHeadline.Name = "lblHeadline";
            this.lblHeadline.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.lblHeadline.Size = new System.Drawing.Size(1184, 32);
            this.lblHeadline.TabIndex = 1;
            // 
            // tabs
            // 
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Location = new System.Drawing.Point(0, 80);
            this.tabs.Name = "tabs";
            this.tabs.SelectedTabPage = this.tabSummary;
            this.tabs.Size = new System.Drawing.Size(1184, 581);
            this.tabs.TabIndex = 2;
            this.tabs.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.tabSummary,
            this.tabBins,
            this.tabScatter,
            this.tabSeasons,
            this.tabModels,
            this.tabIntervals});
            // 
            // tabSummary
            // 
            this.tabSummary.Controls.Add(this.gridSummary);
            this.tabSummary.Name = "tabSummary";
            this.tabSummary.Text = "Podsumowanie";
            // 
            // gridSummary
            // 
            this.gridSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSummary.MainView = this.gridSummaryView;
            this.gridSummary.Name = "gridSummary";
            this.gridSummary.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridSummaryView});
            // 
            // gridSummaryView
            // 
            this.gridSummaryView.GridControl = this.gridSummary;
            this.gridSummaryView.Name = "gridSummaryView";
            // 
            // tabBins
            // 
            this.tabBins.Controls.Add(this.splitBins);
            this.tabBins.Name = "tabBins";
            this.tabBins.Text = "Kominek wg temperatury";
            // 
            // splitBins
            // 
            this.splitBins.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitBins.Horizontal = false;
            this.splitBins.Name = "splitBins";
            this.splitBins.Panel1.Controls.Add(this.gridBins);
            this.splitBins.Panel2.Controls.Add(this.chartBins);
            this.splitBins.SplitterPosition = 230;
            // 
            // gridBins
            // 
            this.gridBins.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridBins.MainView = this.gridBinsView;
            this.gridBins.Name = "gridBins";
            this.gridBins.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridBinsView});
            // 
            // gridBinsView
            // 
            this.gridBinsView.GridControl = this.gridBins;
            this.gridBinsView.Name = "gridBinsView";
            // 
            // chartBins
            // 
            this.chartBins.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartBins.Name = "chartBins";
            // 
            // tabScatter
            // 
            this.tabScatter.Controls.Add(this.chartScatter);
            this.tabScatter.Name = "tabScatter";
            this.tabScatter.Text = "Zużycie a temperatura";
            // 
            // chartScatter
            // 
            this.chartScatter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartScatter.Name = "chartScatter";
            // 
            // tabSeasons
            // 
            this.tabSeasons.Controls.Add(this.gridSeasons);
            this.tabSeasons.Name = "tabSeasons";
            this.tabSeasons.Text = "Sezony";
            // 
            // gridSeasons
            // 
            this.gridSeasons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSeasons.MainView = this.gridSeasonsView;
            this.gridSeasons.Name = "gridSeasons";
            this.gridSeasons.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridSeasonsView});
            // 
            // gridSeasonsView
            // 
            this.gridSeasonsView.GridControl = this.gridSeasons;
            this.gridSeasonsView.Name = "gridSeasonsView";
            // 
            // tabModels
            // 
            this.tabModels.Controls.Add(this.gridModels);
            this.tabModels.Name = "tabModels";
            this.tabModels.Text = "Modele regresji";
            // 
            // gridModels
            // 
            this.gridModels.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridModels.MainView = this.gridModelsView;
            this.gridModels.Name = "gridModels";
            this.gridModels.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridModelsView});
            // 
            // gridModelsView
            // 
            this.gridModelsView.GridControl = this.gridModels;
            this.gridModelsView.Name = "gridModelsView";
            // 
            // tabIntervals
            // 
            this.tabIntervals.Controls.Add(this.gridIntervals);
            this.tabIntervals.Name = "tabIntervals";
            this.tabIntervals.Text = "Dane (okresy odczytów)";
            // 
            // gridIntervals
            // 
            this.gridIntervals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridIntervals.MainView = this.gridIntervalsView;
            this.gridIntervals.Name = "gridIntervals";
            this.gridIntervals.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridIntervalsView});
            // 
            // gridIntervalsView
            // 
            this.gridIntervalsView.GridControl = this.gridIntervals;
            this.gridIntervalsView.Name = "gridIntervalsView";
            // 
            // GasAnalysisForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1184, 661);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.lblHeadline);
            this.Controls.Add(this.panelFilter);
            this.MinimumSize = new System.Drawing.Size(900, 500);
            this.Name = "GasAnalysisForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Analiza zużycia gazu - kominek i temperatura";
            this.Load += new System.EventHandler(this.GasAnalysisForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelFilter)).EndInit();
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtFrom.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtFrom.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTo.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkHeatingSeasonOnly.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabs)).EndInit();
            this.tabs.ResumeLayout(false);
            this.tabSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridSummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSummaryView)).EndInit();
            this.tabBins.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitBins)).EndInit();
            this.splitBins.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridBins)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridBinsView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartBins)).EndInit();
            this.tabScatter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartScatter)).EndInit();
            this.tabSeasons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridSeasons)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSeasonsView)).EndInit();
            this.tabModels.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridModels)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridModelsView)).EndInit();
            this.tabIntervals.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridIntervals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridIntervalsView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelFilter;
        private DevExpress.XtraEditors.LabelControl lblFrom;
        private DevExpress.XtraEditors.DateEdit dtFrom;
        private DevExpress.XtraEditors.LabelControl lblTo;
        private DevExpress.XtraEditors.DateEdit dtTo;
        private DevExpress.XtraEditors.CheckEdit chkHeatingSeasonOnly;
        private DevExpress.XtraEditors.SimpleButton btnCalculate;
        private DevExpress.XtraEditors.SimpleButton btnAllData;
        private DevExpress.XtraEditors.SimpleButton btnLastSeason;
        private DevExpress.XtraEditors.SimpleButton btnClose;
        private DevExpress.XtraEditors.LabelControl lblHeadline;
        private DevExpress.XtraTab.XtraTabControl tabs;
        private DevExpress.XtraTab.XtraTabPage tabSummary;
        private DevExpress.XtraGrid.GridControl gridSummary;
        private DevExpress.XtraGrid.Views.Grid.GridView gridSummaryView;
        private DevExpress.XtraTab.XtraTabPage tabBins;
        private DevExpress.XtraEditors.SplitContainerControl splitBins;
        private DevExpress.XtraGrid.GridControl gridBins;
        private DevExpress.XtraGrid.Views.Grid.GridView gridBinsView;
        private DevExpress.XtraCharts.ChartControl chartBins;
        private DevExpress.XtraTab.XtraTabPage tabScatter;
        private DevExpress.XtraCharts.ChartControl chartScatter;
        private DevExpress.XtraTab.XtraTabPage tabSeasons;
        private DevExpress.XtraGrid.GridControl gridSeasons;
        private DevExpress.XtraGrid.Views.Grid.GridView gridSeasonsView;
        private DevExpress.XtraTab.XtraTabPage tabModels;
        private DevExpress.XtraGrid.GridControl gridModels;
        private DevExpress.XtraGrid.Views.Grid.GridView gridModelsView;
        private DevExpress.XtraTab.XtraTabPage tabIntervals;
        private DevExpress.XtraGrid.GridControl gridIntervals;
        private DevExpress.XtraGrid.Views.Grid.GridView gridIntervalsView;
    }
}
