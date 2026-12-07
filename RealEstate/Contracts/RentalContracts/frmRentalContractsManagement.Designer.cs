namespace RealEstate.Contracts
{
    partial class frmRentalContractsManagement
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
            btnExportExcel = new Button();
            btnRefresh = new Button();
            label2 = new Label();
            dgvRentalContracts = new DataGridView();
            btnClose = new Button();
            lblCount = new Label();
            label3 = new Label();
            label1 = new Label();
            cbBuildings = new ComboBox();
            cbContractStatus = new ComboBox();
            txtFilterValue = new TextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvRentalContracts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(1042, 296);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 185;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(1120, 296);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 64);
            btnRefresh.TabIndex = 180;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(473, 236);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(256, 39);
            label2.TabIndex = 179;
            label2.Tag = "MainTitle";
            label2.Text = "إدارة أقساط الإيجار";
            // 
            // dgvRentalContracts
            // 
            dgvRentalContracts.AllowUserToAddRows = false;
            dgvRentalContracts.AllowUserToDeleteRows = false;
            dgvRentalContracts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRentalContracts.Location = new Point(13, 369);
            dgvRentalContracts.Margin = new Padding(4, 3, 4, 3);
            dgvRentalContracts.Name = "dgvRentalContracts";
            dgvRentalContracts.ReadOnly = true;
            dgvRentalContracts.Size = new Size(1178, 407);
            dgvRentalContracts.TabIndex = 178;
            dgvRentalContracts.CellFormatting += dgvRentalContracts_CellFormatting;
            dgvRentalContracts.DataBindingComplete += dgvRentalContracts_DataBindingComplete;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(1003, 788);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(138, 47);
            btnClose.TabIndex = 177;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(151, 804);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 176;
            lblCount.Text = "???";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(59, 804);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 175;
            label3.Text = "الإجمالي";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(667, 338);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(35, 20);
            label1.TabIndex = 174;
            label1.Text = "بحث";
            // 
            // cbBuildings
            // 
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "None", "User ID", "Person ID", "User Name", "Is Active", "Full Name", "Permissions" });
            cbBuildings.Location = new Point(97, 337);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbBuildings";
            cbBuildings.Size = new Size(240, 23);
            cbBuildings.TabIndex = 173;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // cbContractStatus
            // 
            cbContractStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbContractStatus.FormattingEnabled = true;
            cbContractStatus.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbContractStatus.Location = new Point(390, 337);
            cbContractStatus.Margin = new Padding(4, 3, 4, 3);
            cbContractStatus.Name = "cbContractStatus";
            cbContractStatus.Size = new Size(240, 23);
            cbContractStatus.TabIndex = 172;
            cbContractStatus.SelectedIndexChanged += cbContractStatus_SelectedIndexChanged;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(710, 337);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.PlaceholderText = "العقد Id العميل أو Id اسم العميل أو رقم الشقة أو الهاتف أو";
            txtFilterValue.Size = new Size(304, 23);
            txtFilterValue.TabIndex = 171;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.rental;
            pictureBox1.Location = new Point(469, 7);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 170;
            pictureBox1.TabStop = false;
            // 
            // frmRentalContractsManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1204, 852);
            Controls.Add(btnExportExcel);
            Controls.Add(btnRefresh);
            Controls.Add(label2);
            Controls.Add(dgvRentalContracts);
            Controls.Add(btnClose);
            Controls.Add(lblCount);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(cbBuildings);
            Controls.Add(cbContractStatus);
            Controls.Add(txtFilterValue);
            Controls.Add(pictureBox1);
            Name = "frmRentalContractsManagement";
            Text = "frmRentalContractsManagement";
            Load += frmRentalContractsManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRentalContracts).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnExportExcel;
        private Button btnRefresh;
        private Label label2;
        private DataGridView dgvRentalContracts;
        private Button btnClose;
        private Label lblCount;
        private Label label3;
        private Label label1;
        private ComboBox cbBuildings;
        private ComboBox cbContractStatus;
        private TextBox txtFilterValue;
        private PictureBox pictureBox1;
    }
}