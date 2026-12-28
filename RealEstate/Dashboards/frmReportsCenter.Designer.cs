namespace RealEstate.Dashboards
{
    partial class frmReportsCenter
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
            panel41 = new Panel();
            dgvReport = new DataGridView();
            btnClose = new Button();
            btnRefresh = new Button();
            label2 = new Label();
            label1 = new Label();
            cbReportType = new ComboBox();
            label3 = new Label();
            dtpStart = new DateTimePicker();
            dtpEnd = new DateTimePicker();
            label4 = new Label();
            label5 = new Label();
            cbBuildings = new ComboBox();
            btnExportExcel = new Button();
            pictureBox1 = new PictureBox();
            panel41.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel41
            // 
            panel41.BorderStyle = BorderStyle.FixedSingle;
            panel41.Controls.Add(dgvReport);
            panel41.Location = new Point(12, 371);
            panel41.Name = "panel41";
            panel41.Size = new Size(1170, 592);
            panel41.TabIndex = 155;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Dock = DockStyle.Fill;
            dgvReport.Location = new Point(0, 0);
            dgvReport.Margin = new Padding(4, 3, 4, 3);
            dgvReport.Name = "dgvApartments";
            dgvReport.ReadOnly = true;
            dgvReport.Size = new Size(1168, 590);
            dgvReport.TabIndex = 138;
            dgvReport.CellFormatting += dgvReport_CellFormatting;
            dgvReport.DataBindingComplete += dgvReport_DataBindingComplete;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(1009, 969);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(133, 54);
            btnClose.TabIndex = 154;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.AllowDrop = true;
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(1110, 293);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 70);
            btnRefresh.TabIndex = 153;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(520, 237);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(187, 39);
            label2.TabIndex = 152;
            label2.Tag = "MainTitle";
            label2.Text = "مركز التقارير";
            // 
            // label1
            // 
            label1.AllowDrop = true;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(903, 294);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(80, 20);
            label1.TabIndex = 151;
            label1.Text = "نوع التقرير";
            // 
            // cbReportType
            // 
            cbReportType.AllowDrop = true;
            cbReportType.FormattingEnabled = true;
            cbReportType.Items.AddRange(new object[] { "Active", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbReportType.Location = new Point(575, 294);
            cbReportType.Margin = new Padding(4, 3, 4, 3);
            cbReportType.Name = "cbReportType";
            cbReportType.Size = new Size(320, 23);
            cbReportType.TabIndex = 150;
            cbReportType.SelectedValueChanged += cbFilters_SelectedValueChanged;
            // 
            // label3
            // 
            label3.AllowDrop = true;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(903, 340);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(63, 20);
            label3.TabIndex = 157;
            label3.Text = "من تاريخ";
            // 
            // dtpStart
            // 
            dtpStart.Location = new Point(576, 340);
            dtpStart.Name = "dtpMin";
            dtpStart.Size = new Size(319, 23);
            dtpStart.TabIndex = 158;
            // 
            // dtpEnd
            // 
            dtpEnd.Location = new Point(168, 340);
            dtpEnd.Name = "dtpMax";
            dtpEnd.Size = new Size(319, 23);
            dtpEnd.TabIndex = 160;
            // 
            // label4
            // 
            label4.AllowDrop = true;
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(495, 340);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(67, 20);
            label4.TabIndex = 159;
            label4.Text = "إلى تاريخ";
            // 
            // label5
            // 
            label5.AllowDrop = true;
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(495, 295);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(44, 20);
            label5.TabIndex = 162;
            label5.Text = "المبنى";
            // 
            // cbBuildings
            // 
            cbBuildings.AllowDrop = true;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "Active", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbBuildings.Location = new Point(167, 295);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbInvoices";
            cbBuildings.Size = new Size(320, 23);
            cbBuildings.TabIndex = 161;
            cbBuildings.SelectedValueChanged += cbFilters_SelectedValueChanged;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(1014, 294);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 70);
            btnExportExcel.TabIndex = 163;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.report256;
            pictureBox1.Location = new Point(481, 4);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pbAction";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 164;
            pictureBox1.TabStop = false;
            // 
            // frmReportsCenter
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1194, 1032);
            Controls.Add(pictureBox1);
            Controls.Add(btnExportExcel);
            Controls.Add(label5);
            Controls.Add(cbBuildings);
            Controls.Add(dtpEnd);
            Controls.Add(label4);
            Controls.Add(dtpStart);
            Controls.Add(label3);
            Controls.Add(panel41);
            Controls.Add(btnClose);
            Controls.Add(btnRefresh);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cbReportType);
            Name = "frmReportsCenter";
            Text = "frmReportsCenter";
            Load += frmReportsCenter_Load;
            panel41.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel41;
        private DataGridView dgvReport;
        private Button btnClose;
        private Button btnRefresh;
        private Label label2;
        private Label label1;
        private ComboBox cbReportType;
        private Label label3;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private Label label4;
        private Label label5;
        private ComboBox cbBuildings;
        private Button btnExportExcel;
        private PictureBox pictureBox1;
    }
}