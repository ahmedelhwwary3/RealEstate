namespace RealEstate.Dashboards
{
    partial class frmBuildingProfitability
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
            btnRefresh = new Button();
            label2 = new Label();
            label1 = new Label();
            cbBuildings = new ComboBox();
            btnExportExcel = new Button();
            btnClose = new Button();
            panel41 = new Panel();
            dgvReport = new DataGridView();
            dtpEnd = new DateTimePicker();
            label4 = new Label();
            dtpStart = new DateTimePicker();
            label3 = new Label();
            panel41.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // btnRefresh
            // 
            btnRefresh.AllowDrop = true;
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(1011, 81);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 64);
            btnRefresh.TabIndex = 36;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(432, 9);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(260, 39);
            label2.TabIndex = 35;
            label2.Tag = "";
            label2.Text = "تقرير ربحية المباني";
            // 
            // label1
            // 
            label1.AllowDrop = true;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(828, 81);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 34;
            label1.Text = "العمارة";
            // 
            // cbBuildings
            // 
            cbBuildings.AllowDrop = true;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "Active", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbBuildings.Location = new Point(485, 79);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbInvoices";
            cbBuildings.Size = new Size(319, 23);
            cbBuildings.TabIndex = 33;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(899, 81);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 165;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(904, 621);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(133, 54);
            btnClose.TabIndex = 164;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // panel41
            // 
            panel41.BorderStyle = BorderStyle.FixedSingle;
            panel41.Controls.Add(dgvReport);
            panel41.Location = new Point(12, 150);
            panel41.Name = "panel41";
            panel41.Size = new Size(1071, 465);
            panel41.TabIndex = 166;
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
            dgvReport.Size = new Size(1069, 463);
            dgvReport.TabIndex = 138;
            dgvReport.DataBindingComplete += dgvReport_DataBindingComplete;
            // 
            // dtpEnd
            // 
            dtpEnd.Location = new Point(77, 112);
            dtpEnd.Name = "dtpMax";
            dtpEnd.Size = new Size(319, 23);
            dtpEnd.TabIndex = 170;
            // 
            // label4
            // 
            label4.AllowDrop = true;
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(404, 112);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(67, 20);
            label4.TabIndex = 169;
            label4.Text = "إلى تاريخ";
            // 
            // dtpStart
            // 
            dtpStart.Location = new Point(485, 112);
            dtpStart.Name = "dtpMin";
            dtpStart.Size = new Size(319, 23);
            dtpStart.TabIndex = 168;
            // 
            // label3
            // 
            label3.AllowDrop = true;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(812, 112);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(63, 20);
            label3.TabIndex = 167;
            label3.Text = "من تاريخ";
            // 
            // frmBuildingProfitability
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1092, 683);
            Controls.Add(dtpEnd);
            Controls.Add(label4);
            Controls.Add(dtpStart);
            Controls.Add(label3);
            Controls.Add(panel41);
            Controls.Add(btnExportExcel);
            Controls.Add(btnClose);
            Controls.Add(btnRefresh);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cbBuildings);
            Name = "frmBuildingProfitability";
            Text = "frmBuildingProfitability";
            Load += frmBuildingProfitability_Load;
            panel41.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRefresh;
        private Label label2;
        private Label label1;
        private ComboBox cbBuildings;
        private Button btnExportExcel;
        private Button btnClose;
        private Panel panel41;
        private DataGridView dgvReport;
        private DateTimePicker dtpEnd;
        private Label label4;
        private DateTimePicker dtpStart;
        private Label label3;
    }
}