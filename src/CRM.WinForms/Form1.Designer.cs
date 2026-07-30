namespace CRM_uygulamas
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            var chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            var legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            var series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            var chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            var legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            var series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            var chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            var legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            var series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            tpRFMData = new TabPage();
            txtSegmentDetails = new TextBox();
            btnLoadData1 = new Button();
            lblMonetaryAvg = new Label();
            lblFrequencyAvg = new Label();
            lblRecencyAvg = new Label();
            cmbLoyalGroups = new ComboBox();
            dgvRFM = new DataGridView();
            tpRFMAnalysis = new TabPage();
            btnRFMChard = new Button();
            chartLoyal = new System.Windows.Forms.DataVisualization.Charting.Chart();
            btnRfm = new Button();
            tpLeads = new TabPage();
            btnAIAssistantLead = new Button();
            btnStatusLead = new Button();
            btnSourceLead = new Button();
            btnAgeLead = new Button();
            btnGanderLead = new Button();
            chartLead = new System.Windows.Forms.DataVisualization.Charting.Chart();
            tpSales = new TabPage();
            btnSalesByHobby = new Button();
            btnAIAssistantSales = new Button();
            btnSalesByGender = new Button();
            btnSalesByAge = new Button();
            btnSalesByMonth = new Button();
            chartSales = new System.Windows.Forms.DataVisualization.Charting.Chart();
            tpComplaints = new TabPage();
            btnUpdateSituation = new Button();
            cmbSituations = new ComboBox();
            dgvComplaints = new DataGridView();
            tabControl = new TabControl();
            tpRFMData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRFM).BeginInit();
            tpRFMAnalysis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartLoyal).BeginInit();
            tpLeads.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartLead).BeginInit();
            tpSales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartSales).BeginInit();
            tpComplaints.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvComplaints).BeginInit();
            tabControl.SuspendLayout();
            SuspendLayout();
            // 
            // tpRFMData
            // 
            tpRFMData.Controls.Add(txtSegmentDetails);
            tpRFMData.Controls.Add(btnLoadData1);
            tpRFMData.Controls.Add(lblMonetaryAvg);
            tpRFMData.Controls.Add(lblFrequencyAvg);
            tpRFMData.Controls.Add(lblRecencyAvg);
            tpRFMData.Controls.Add(cmbLoyalGroups);
            tpRFMData.Controls.Add(dgvRFM);
            tpRFMData.Location = new Point(4, 29);
            tpRFMData.Margin = new Padding(3, 4, 3, 4);
            tpRFMData.Name = "tpRFMData";
            tpRFMData.Size = new Size(1075, 626);
            tpRFMData.TabIndex = 5;
            tpRFMData.UseVisualStyleBackColor = true;
            // 
            // txtSegmentDetails
            // 
            txtSegmentDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtSegmentDetails.Location = new Point(309, 424);
            txtSegmentDetails.Margin = new Padding(3, 4, 3, 4);
            txtSegmentDetails.Multiline = true;
            txtSegmentDetails.Name = "txtSegmentDetails";
            txtSegmentDetails.ReadOnly = true;
            txtSegmentDetails.ScrollBars = ScrollBars.Horizontal;
            txtSegmentDetails.Size = new Size(762, 192);
            txtSegmentDetails.TabIndex = 6;
            // 
            // btnLoadData1
            // 
            btnLoadData1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLoadData1.Location = new Point(182, 424);
            btnLoadData1.Margin = new Padding(3, 4, 3, 4);
            btnLoadData1.Name = "btnLoadData1";
            btnLoadData1.Size = new Size(105, 53);
            btnLoadData1.TabIndex = 5;
            btnLoadData1.Text = "Rfm verilerini güncelle";
            btnLoadData1.UseVisualStyleBackColor = true;
            btnLoadData1.Click += btnLoadData1_Click;
            // 
            // lblMonetaryAvg
            // 
            lblMonetaryAvg.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMonetaryAvg.AutoSize = true;
            lblMonetaryAvg.Location = new Point(3, 555);
            lblMonetaryAvg.Name = "lblMonetaryAvg";
            lblMonetaryAvg.Size = new Size(134, 20);
            lblMonetaryAvg.TabIndex = 4;
            lblMonetaryAvg.Text = "Monetary Average:";
            // 
            // lblFrequencyAvg
            // 
            lblFrequencyAvg.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblFrequencyAvg.AutoSize = true;
            lblFrequencyAvg.Location = new Point(3, 515);
            lblFrequencyAvg.Name = "lblFrequencyAvg";
            lblFrequencyAvg.Size = new Size(138, 20);
            lblFrequencyAvg.TabIndex = 3;
            lblFrequencyAvg.Text = "Frequency Average:";
            // 
            // lblRecencyAvg
            // 
            lblRecencyAvg.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblRecencyAvg.AutoSize = true;
            lblRecencyAvg.Location = new Point(3, 475);
            lblRecencyAvg.Name = "lblRecencyAvg";
            lblRecencyAvg.Size = new Size(125, 20);
            lblRecencyAvg.TabIndex = 2;
            lblRecencyAvg.Text = "Recency Average:";
            // 
            // cmbLoyalGroups
            // 
            cmbLoyalGroups.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cmbLoyalGroups.FormattingEnabled = true;
            cmbLoyalGroups.Location = new Point(3, 424);
            cmbLoyalGroups.Margin = new Padding(3, 4, 3, 4);
            cmbLoyalGroups.Name = "cmbLoyalGroups";
            cmbLoyalGroups.Size = new Size(156, 28);
            cmbLoyalGroups.TabIndex = 1;
            cmbLoyalGroups.SelectedIndexChanged += cmbLoyalGroups_SelectedIndexChanged;
            // 
            // dgvRFM
            // 
            dgvRFM.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvRFM.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRFM.Location = new Point(3, 29);
            dgvRFM.Margin = new Padding(3, 4, 3, 4);
            dgvRFM.Name = "dgvRFM";
            dgvRFM.RowHeadersWidth = 51;
            dgvRFM.Size = new Size(1067, 357);
            dgvRFM.TabIndex = 0;
            // 
            // tpRFMAnalysis
            // 
            tpRFMAnalysis.Controls.Add(btnRFMChard);
            tpRFMAnalysis.Controls.Add(chartLoyal);
            tpRFMAnalysis.Controls.Add(btnRfm);
            tpRFMAnalysis.Location = new Point(4, 29);
            tpRFMAnalysis.Margin = new Padding(3, 4, 3, 4);
            tpRFMAnalysis.Name = "tpRFMAnalysis";
            tpRFMAnalysis.Size = new Size(1075, 626);
            tpRFMAnalysis.TabIndex = 3;
            tpRFMAnalysis.UseVisualStyleBackColor = true;
            // 
            // btnRFMChard
            // 
            btnRFMChard.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRFMChard.Location = new Point(901, 591);
            btnRFMChard.Margin = new Padding(3, 4, 3, 4);
            btnRFMChard.Name = "btnRFMChard";
            btnRFMChard.Size = new Size(171, 31);
            btnRFMChard.TabIndex = 2;
            btnRFMChard.Text = "RFM verilerini göster";
            btnRFMChard.UseVisualStyleBackColor = true;
            btnRFMChard.Click += btnRFMChard_Click;
            // 
            // chartLoyal
            // 
            chartLoyal.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartArea1.Name = "ChartArea1";
            chartLoyal.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartLoyal.Legends.Add(legend1);
            chartLoyal.Location = new Point(3, 4);
            chartLoyal.Margin = new Padding(3, 4, 3, 4);
            chartLoyal.Name = "chartLoyal";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartLoyal.Series.Add(series1);
            chartLoyal.Size = new Size(1069, 579);
            chartLoyal.TabIndex = 1;
            chartLoyal.Text = "chartLoyal";
            // 
            // btnRfm
            // 
            btnRfm.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRfm.Location = new Point(725, 591);
            btnRfm.Margin = new Padding(3, 4, 3, 4);
            btnRfm.Name = "btnRfm";
            btnRfm.Size = new Size(171, 31);
            btnRfm.TabIndex = 0;
            btnRfm.Text = "RFM verilerini güncelle";
            btnRfm.UseVisualStyleBackColor = true;
            btnRfm.Click += btnRfm_Click;
            // 
            // tpLeads
            // 
            tpLeads.Controls.Add(btnAIAssistantLead);
            tpLeads.Controls.Add(btnStatusLead);
            tpLeads.Controls.Add(btnSourceLead);
            tpLeads.Controls.Add(btnAgeLead);
            tpLeads.Controls.Add(btnGanderLead);
            tpLeads.Controls.Add(chartLead);
            tpLeads.Location = new Point(4, 29);
            tpLeads.Name = "tpLeads";
            tpLeads.Padding = new Padding(3);
            tpLeads.Size = new Size(1075, 626);
            tpLeads.TabIndex = 2;
            tpLeads.UseVisualStyleBackColor = true;
            // 
            // btnAIAssistantLead
            // 
            btnAIAssistantLead.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAIAssistantLead.Location = new Point(6, 571);
            btnAIAssistantLead.Name = "btnAIAssistantLead";
            btnAIAssistantLead.Size = new Size(169, 49);
            btnAIAssistantLead.TabIndex = 6;
            btnAIAssistantLead.Text = "AI Asistana Danış";
            btnAIAssistantLead.UseVisualStyleBackColor = true;
            btnAIAssistantLead.Click += btnAIAssistantLead_Click;
            // 
            // btnStatusLead
            // 
            btnStatusLead.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnStatusLead.Location = new Point(957, 571);
            btnStatusLead.Margin = new Padding(3, 4, 3, 4);
            btnStatusLead.Name = "btnStatusLead";
            btnStatusLead.Size = new Size(112, 49);
            btnStatusLead.TabIndex = 5;
            btnStatusLead.Text = "Duruma Göre";
            btnStatusLead.UseVisualStyleBackColor = true;
            btnStatusLead.Click += btnStatusLead_Click;
            // 
            // btnSourceLead
            // 
            btnSourceLead.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSourceLead.Location = new Point(793, 571);
            btnSourceLead.Margin = new Padding(3, 4, 3, 4);
            btnSourceLead.Name = "btnSourceLead";
            btnSourceLead.Size = new Size(158, 49);
            btnSourceLead.TabIndex = 4;
            btnSourceLead.Text = "Kaynağa Göre Veriler";
            btnSourceLead.UseVisualStyleBackColor = true;
            btnSourceLead.Click += btnSourceLead_Click;
            // 
            // btnAgeLead
            // 
            btnAgeLead.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAgeLead.Location = new Point(664, 571);
            btnAgeLead.Margin = new Padding(3, 4, 3, 4);
            btnAgeLead.Name = "btnAgeLead";
            btnAgeLead.Size = new Size(123, 49);
            btnAgeLead.TabIndex = 3;
            btnAgeLead.Text = "Yaşa Göre Veriler";
            btnAgeLead.UseVisualStyleBackColor = true;
            btnAgeLead.Click += btnAgeLead_Click;
            // 
            // btnGanderLead
            // 
            btnGanderLead.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGanderLead.Location = new Point(507, 571);
            btnGanderLead.Margin = new Padding(3, 4, 3, 4);
            btnGanderLead.Name = "btnGanderLead";
            btnGanderLead.Size = new Size(151, 49);
            btnGanderLead.TabIndex = 1;
            btnGanderLead.Text = "Cinsiyete Göre Veriler";
            btnGanderLead.UseVisualStyleBackColor = true;
            btnGanderLead.Click += btnGanderLead_Click;
            // 
            // chartLead
            // 
            chartLead.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartArea2.Name = "ChartArea1";
            chartLead.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartLead.Legends.Add(legend2);
            chartLead.Location = new Point(6, 7);
            chartLead.Margin = new Padding(3, 4, 3, 4);
            chartLead.Name = "chartLead";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartLead.Series.Add(series2);
            chartLead.Size = new Size(1063, 555);
            chartLead.TabIndex = 0;
            chartLead.Text = "chartLead";
            // 
            // tpSales
            // 
            tpSales.Controls.Add(btnSalesByHobby);
            tpSales.Controls.Add(btnAIAssistantSales);
            tpSales.Controls.Add(btnSalesByGender);
            tpSales.Controls.Add(btnSalesByAge);
            tpSales.Controls.Add(btnSalesByMonth);
            tpSales.Controls.Add(chartSales);
            tpSales.Location = new Point(4, 29);
            tpSales.Name = "tpSales";
            tpSales.Padding = new Padding(3);
            tpSales.Size = new Size(1075, 626);
            tpSales.TabIndex = 1;
            tpSales.UseVisualStyleBackColor = true;
            // 
            // btnSalesByHobby
            // 
            btnSalesByHobby.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSalesByHobby.Font = new Font("Segoe UI", 9F);
            btnSalesByHobby.Location = new Point(592, 580);
            btnSalesByHobby.Name = "btnSalesByHobby";
            btnSalesByHobby.Size = new Size(170, 43);
            btnSalesByHobby.TabIndex = 8;
            btnSalesByHobby.Text = "İlgilere Göre Veriler";
            btnSalesByHobby.UseVisualStyleBackColor = true;
            btnSalesByHobby.Click += btnSalesByHobby_Click;
            // 
            // btnAIAssistantSales
            // 
            btnAIAssistantSales.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAIAssistantSales.Location = new Point(6, 574);
            btnAIAssistantSales.Name = "btnAIAssistantSales";
            btnAIAssistantSales.Size = new Size(169, 49);
            btnAIAssistantSales.TabIndex = 7;
            btnAIAssistantSales.Text = "AI Asistana Danış";
            btnAIAssistantSales.UseVisualStyleBackColor = true;
            btnAIAssistantSales.Click += btnAIAssistantSales_Click;
            // 
            // btnSalesByGender
            // 
            btnSalesByGender.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSalesByGender.Location = new Point(768, 580);
            btnSalesByGender.Name = "btnSalesByGender";
            btnSalesByGender.Size = new Size(157, 43);
            btnSalesByGender.TabIndex = 5;
            btnSalesByGender.Text = "Cinsiyete göre veriler";
            btnSalesByGender.UseVisualStyleBackColor = true;
            btnSalesByGender.Click += btnSalesByGender_Click;
            // 
            // btnSalesByAge
            // 
            btnSalesByAge.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSalesByAge.Location = new Point(401, 580);
            btnSalesByAge.Name = "btnSalesByAge";
            btnSalesByAge.Size = new Size(185, 43);
            btnSalesByAge.TabIndex = 3;
            btnSalesByAge.Text = "Yaş aralığına göre veriler";
            btnSalesByAge.UseVisualStyleBackColor = true;
            btnSalesByAge.Click += btnSalesByAge_Click;
            // 
            // btnSalesByMonth
            // 
            btnSalesByMonth.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSalesByMonth.Location = new Point(928, 580);
            btnSalesByMonth.Name = "btnSalesByMonth";
            btnSalesByMonth.Size = new Size(141, 43);
            btnSalesByMonth.TabIndex = 2;
            btnSalesByMonth.Text = "Aya göre veriler";
            btnSalesByMonth.UseVisualStyleBackColor = true;
            btnSalesByMonth.Click += btnSalesByMonth_Click;
            // 
            // chartSales
            // 
            chartSales.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartArea3.Name = "ChartArea1";
            chartSales.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            chartSales.Legends.Add(legend3);
            chartSales.Location = new Point(6, 5);
            chartSales.Name = "chartSales";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            chartSales.Series.Add(series3);
            chartSales.Size = new Size(1063, 565);
            chartSales.TabIndex = 0;
            chartSales.Text = "chartSales";
            // 
            // tpComplaints
            // 
            tpComplaints.Controls.Add(btnUpdateSituation);
            tpComplaints.Controls.Add(cmbSituations);
            tpComplaints.Controls.Add(dgvComplaints);
            tpComplaints.Location = new Point(4, 29);
            tpComplaints.Name = "tpComplaints";
            tpComplaints.Padding = new Padding(3);
            tpComplaints.Size = new Size(1075, 626);
            tpComplaints.TabIndex = 0;
            tpComplaints.UseVisualStyleBackColor = true;
            // 
            // btnUpdateSituation
            // 
            btnUpdateSituation.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnUpdateSituation.Location = new Point(983, 588);
            btnUpdateSituation.Margin = new Padding(3, 4, 3, 4);
            btnUpdateSituation.Name = "btnUpdateSituation";
            btnUpdateSituation.Size = new Size(86, 31);
            btnUpdateSituation.TabIndex = 2;
            btnUpdateSituation.Text = "Güncelle";
            btnUpdateSituation.UseVisualStyleBackColor = true;
            btnUpdateSituation.Click += btnUpdateSituation_Click;
            // 
            // cmbSituations
            // 
            cmbSituations.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmbSituations.FormattingEnabled = true;
            cmbSituations.Items.AddRange(new object[] { "Beklemede ", "Çözülmüş  ", "Çözülemedi" });
            cmbSituations.Location = new Point(839, 591);
            cmbSituations.Margin = new Padding(3, 4, 3, 4);
            cmbSituations.Name = "cmbSituations";
            cmbSituations.Size = new Size(138, 28);
            cmbSituations.TabIndex = 1;
            // 
            // dgvComplaints
            // 
            dgvComplaints.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvComplaints.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvComplaints.Location = new Point(6, 5);
            dgvComplaints.Name = "dgvComplaints";
            dgvComplaints.RowHeadersWidth = 51;
            dgvComplaints.Size = new Size(1063, 576);
            dgvComplaints.TabIndex = 0;
            // 
            // tabControl
            // 
            tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl.Controls.Add(tpComplaints);
            tabControl.Controls.Add(tpSales);
            tabControl.Controls.Add(tpLeads);
            tabControl.Controls.Add(tpRFMAnalysis);
            tabControl.Controls.Add(tpRFMData);
            tabControl.Location = new Point(11, 12);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1083, 659);
            tabControl.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1109, 691);
            Controls.Add(tabControl);
            MinimumSize = new Size(1124, 727);
            Name = "Form1";
            Text = "CRM";
            Load += Form1_Load;
            tpRFMData.ResumeLayout(false);
            tpRFMData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRFM).EndInit();
            tpRFMAnalysis.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartLoyal).EndInit();
            tpLeads.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartLead).EndInit();
            tpSales.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartSales).EndInit();
            tpComplaints.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvComplaints).EndInit();
            tabControl.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TabPage tpRFMData;
        private TextBox txtSegmentDetails;
        private Button btnLoadData1;
        private Label lblMonetaryAvg;
        private Label lblFrequencyAvg;
        private Label lblRecencyAvg;
        private ComboBox cmbLoyalGroups;
        private DataGridView dgvRFM;
        private TabPage tpRFMAnalysis;
        private Button btnRFMChard;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartLoyal;
        private Button btnRfm;
        private TabPage tpLeads;
        private Button btnAIAssistantLead;
        private Button btnStatusLead;
        private Button btnSourceLead;
        private Button btnAgeLead;
        private Button btnGanderLead;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartLead;
        private TabPage tpSales;
        private Button btnSalesByHobby;
        private Button btnAIAssistantSales;
        private Button btnSalesByGender;
        private Button btnSalesByAge;
        private Button btnSalesByMonth;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSales;
        private TabPage tpComplaints;
        private Button btnUpdateSituation;
        private ComboBox cmbSituations;
        private DataGridView dgvComplaints;
        private TabControl tabControl;
    }
}
