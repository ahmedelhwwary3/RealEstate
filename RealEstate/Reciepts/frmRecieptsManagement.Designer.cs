namespace RealEstate.Reciepts
{
    partial class frmRecieptsManagement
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
            components = new System.ComponentModel.Container();
            btnRefresh = new Button();
            btnAddNewReciept = new Button();
            label2 = new Label();
            dgvReciepts = new DataGridView();
            cmsSaleContracts = new ContextMenuStrip(components);
            addToolStripMenuItem = new ToolStripMenuItem();
            detailsToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            apartmentDetailsToolStripMenuItem = new ToolStripMenuItem();
            btnClose = new Button();
            lblCount = new Label();
            label3 = new Label();
            label1 = new Label();
            cbBuildings = new ComboBox();
            cbRecieptType = new ComboBox();
            txtFilterValue = new TextBox();
            pictureBox1 = new PictureBox();
            btnExportExcel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReciepts).BeginInit();
            cmsSaleContracts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnRefresh
            // 
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(1030, 272);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 64);
            btnRefresh.TabIndex = 36;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnAddNewReciept
            // 
            btnAddNewReciept.Image = Properties.Resources.add_new;
            btnAddNewReciept.Location = new Point(1119, 272);
            btnAddNewReciept.Name = "btnAddNewReciept";
            btnAddNewReciept.Size = new Size(71, 64);
            btnAddNewReciept.TabIndex = 35;
            btnAddNewReciept.UseVisualStyleBackColor = true;
            btnAddNewReciept.Click += btnAddNewReciept_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(442, 241);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(311, 39);
            label2.TabIndex = 34;
            label2.Tag = "MainTitle";
            label2.Text = "إدارة إيصالات التحصيل";
            // 
            // dgvReciepts
            // 
            dgvReciepts.AllowUserToAddRows = false;
            dgvReciepts.AllowUserToDeleteRows = false;
            dgvReciepts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReciepts.ContextMenuStrip = cmsSaleContracts;
            dgvReciepts.Location = new Point(12, 342);
            dgvReciepts.Margin = new Padding(4, 3, 4, 3);
            dgvReciepts.Name = "dgvReciepts";
            dgvReciepts.ReadOnly = true;
            dgvReciepts.Size = new Size(1178, 439);
            dgvReciepts.TabIndex = 33;
            dgvReciepts.CellFormatting += dgvReciepts_CellFormatting;
            dgvReciepts.DataBindingComplete += dgvReciepts_DataBindingComplete;
            // 
            // cmsSaleContracts
            // 
            cmsSaleContracts.Items.AddRange(new ToolStripItem[] { addToolStripMenuItem, detailsToolStripMenuItem, toolStripMenuItem1, apartmentDetailsToolStripMenuItem });
            cmsSaleContracts.Name = "cmsExpense";
            cmsSaleContracts.Size = new Size(197, 146);
            cmsSaleContracts.Opening += cmsSaleContracts_Opening;
            // 
            // addToolStripMenuItem
            // 
            addToolStripMenuItem.Image = Properties.Resources.add32_;
            addToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            addToolStripMenuItem.Name = "addToolStripMenuItem";
            addToolStripMenuItem.Size = new Size(196, 38);
            addToolStripMenuItem.Text = "إضافة الإيصال";
            addToolStripMenuItem.Click += addToolStripMenuItem_Click;
            // 
            // detailsToolStripMenuItem
            // 
            detailsToolStripMenuItem.Image = Properties.Resources.details32;
            detailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            detailsToolStripMenuItem.Name = "detailsToolStripMenuItem";
            detailsToolStripMenuItem.Size = new Size(196, 38);
            detailsToolStripMenuItem.Text = "تفاصيل الإيصال";
            detailsToolStripMenuItem.Click += detailsToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(193, 6);
            // 
            // apartmentDetailsToolStripMenuItem
            // 
            apartmentDetailsToolStripMenuItem.Image = Properties.Resources.apartment;
            apartmentDetailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            apartmentDetailsToolStripMenuItem.Name = "apartmentDetailsToolStripMenuItem";
            apartmentDetailsToolStripMenuItem.Size = new Size(196, 38);
            apartmentDetailsToolStripMenuItem.Text = "تفاصيل الشقة";
            apartmentDetailsToolStripMenuItem.Click += apartmentDetailsToolStripMenuItem_Click;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(1002, 793);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(138, 47);
            btnClose.TabIndex = 32;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(150, 807);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 31;
            lblCount.Text = "???";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(58, 807);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 30;
            label3.Text = "الإجمالي";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(572, 313);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(35, 20);
            label1.TabIndex = 29;
            label1.Text = "بحث";
            // 
            // cbBuildings
            // 
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "None", "User ID", "PersonType ID", "User ItemName", "Is Active", "Full ItemName", "Permissions" });
            cbBuildings.Location = new Point(72, 313);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbBuildings";
            cbBuildings.Size = new Size(195, 23);
            cbBuildings.TabIndex = 28;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // cbRecieptType
            // 
            cbRecieptType.DropDownStyle = ComboBoxStyle.DropDownList;
            cbRecieptType.FormattingEnabled = true;
            cbRecieptType.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbRecieptType.Location = new Point(326, 313);
            cbRecieptType.Margin = new Padding(4, 3, 4, 3);
            cbRecieptType.Name = "cbRecieptType";
            cbRecieptType.Size = new Size(195, 23);
            cbRecieptType.TabIndex = 27;
            cbRecieptType.SelectedIndexChanged += cbRecieptType_SelectedIndexChanged;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(617, 313);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.PlaceholderText = "العميل أو اسمه أو الهاتف أو رقم الإيصال أو الرقم القومي Id";
            txtFilterValue.Size = new Size(299, 23);
            txtFilterValue.TabIndex = 26;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.reciept256;
            pictureBox1.Location = new Point(468, 12);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 25;
            pictureBox1.TabStop = false;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(941, 272);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 188;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // frmRecieptsManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1204, 852);
            Controls.Add(btnExportExcel);
            Controls.Add(btnRefresh);
            Controls.Add(btnAddNewReciept);
            Controls.Add(label2);
            Controls.Add(dgvReciepts);
            Controls.Add(btnClose);
            Controls.Add(lblCount);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(cbBuildings);
            Controls.Add(cbRecieptType);
            Controls.Add(txtFilterValue);
            Controls.Add(pictureBox1);
            Name = "frmRecieptsManagement";
            Text = "frmReciepts";
            Load += frmRecieptsManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReciepts).EndInit();
            cmsSaleContracts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRefresh;
        private Button btnAddNewReciept;
        private Label label2;
        private DataGridView dgvReciepts;
        private Button btnClose;
        private Label lblCount;
        private Label label3;
        private Label label1;
        private ComboBox cbBuildings;
        private ComboBox cbRecieptType;
        private TextBox txtFilterValue;
        private PictureBox pictureBox1;
        private ContextMenuStrip cmsSaleContracts;
        private ToolStripMenuItem addToolStripMenuItem;
        private ToolStripMenuItem detailsToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem apartmentDetailsToolStripMenuItem;
        private Button btnExportExcel;
    }
}