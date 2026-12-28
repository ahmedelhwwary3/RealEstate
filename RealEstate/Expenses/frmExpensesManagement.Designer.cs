namespace RealEstate.Expenses {  
    partial class frmExpensesManagement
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
            label2 = new Label();
            label1 = new Label();
            cbBuildings = new ComboBox();
            txtFilterValue = new TextBox();
            label4 = new Label();
            dtpMax = new DateTimePicker();
            label5 = new Label();
            dtpMin = new DateTimePicker();
            label6 = new Label();
            btnAddExpense = new Button();
            panel41 = new Panel();
            dgvExports = new DataGridView();
            cmsExpense = new ContextMenuStrip(components);
            addExpenseToolStripMenuItem = new ToolStripMenuItem();
            editExpenseToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            deleteExpenseToolStripMenuItem = new ToolStripMenuItem();
            btnClose = new Button();
            btnExportExcel = new Button();
            lblCount = new Label();
            label7 = new Label();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            cbCategory = new ComboBox();
            panel41.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExports).BeginInit();
            cmsExpense.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnRefresh
            // 
            btnRefresh.AllowDrop = true;
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(1052, 333);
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
            label2.Location = new Point(467, 239);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(232, 39);
            label2.TabIndex = 35;
            label2.Tag = "";
            label2.Text = "إدارة المصروفات";
            // 
            // label1
            // 
            label1.AllowDrop = true;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(699, 298);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 34;
            label1.Text = "العمارة";
            // 
            // cbBuildings
            // 
            cbBuildings.AllowDrop = true;
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "Active", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbBuildings.Location = new Point(403, 298);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbInvoices";
            cbBuildings.Size = new Size(288, 23);
            cbBuildings.TabIndex = 33;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(773, 298);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.PlaceholderText = "رقم الدور أو رقم الشقة";
            txtFilterValue.Size = new Size(288, 23);
            txtFilterValue.TabIndex = 37;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // label4
            // 
            label4.AllowDrop = true;
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(1069, 299);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(35, 20);
            label4.TabIndex = 40;
            label4.Text = "بحث";
            // 
            // dtpMax
            // 
            dtpMax.Location = new Point(33, 352);
            dtpMax.Name = "dtpMax";
            dtpMax.Size = new Size(319, 23);
            dtpMax.TabIndex = 164;
            dtpMax.ValueChanged += dtpEnd_ValueChanged;
            // 
            // label5
            // 
            label5.AllowDrop = true;
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(360, 352);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(67, 20);
            label5.TabIndex = 163;
            label5.Text = "إلى تاريخ"; 
            // 
            // dtpMin
            // 
            dtpMin.Location = new Point(447, 352);
            dtpMin.Name = "dtpMin";
            dtpMin.Size = new Size(319, 23);
            dtpMin.TabIndex = 162;
            dtpMin.ValueChanged += dtpStart_ValueChanged;
            // 
            // label6
            // 
            label6.AllowDrop = true;
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(774, 352);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(63, 20);
            label6.TabIndex = 161;
            label6.Text = "من تاريخ";
            label6.Click += label6_Click;
            // 
            // btnAddExpense
            // 
            btnAddExpense.AllowDrop = true;
            btnAddExpense.Image = Properties.Resources.add_new;
            btnAddExpense.Location = new Point(957, 333);
            btnAddExpense.Name = "btnAddInvoice";
            btnAddExpense.Size = new Size(71, 64);
            btnAddExpense.TabIndex = 165;
            btnAddExpense.UseVisualStyleBackColor = true;
            btnAddExpense.Click += btnAddExpense_Click;
            // 
            // panel41
            // 
            panel41.BorderStyle = BorderStyle.FixedSingle;
            panel41.Controls.Add(dgvExports);
            panel41.Location = new Point(13, 407);
            panel41.Name = "panel41";
            panel41.Size = new Size(1111, 441);
            panel41.TabIndex = 166;
            // 
            // dgvExports
            // 
            dgvExports.AllowUserToAddRows = false;
            dgvExports.AllowUserToDeleteRows = false;
            dgvExports.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvExports.ContextMenuStrip = cmsExpense;
            dgvExports.Dock = DockStyle.Fill;
            dgvExports.Location = new Point(0, 0);
            dgvExports.Margin = new Padding(4, 3, 4, 3);
            dgvExports.Name = "dgvExports";
            dgvExports.ReadOnly = true;
            dgvExports.Size = new Size(1109, 439);
            dgvExports.TabIndex = 138;
            dgvExports.CellFormatting += dgvReport_CellFormatting;
            dgvExports.DataBindingComplete += dgvReport_DataBindingComplete;
            // 
            // cmsExpense
            // 
            cmsExpense.Items.AddRange(new ToolStripItem[] { addExpenseToolStripMenuItem, editExpenseToolStripMenuItem, toolStripMenuItem1, deleteExpenseToolStripMenuItem });
            cmsExpense.Name = "cmsExpense";
            cmsExpense.Size = new Size(170, 124);
            cmsExpense.Opening += cmsExpense_Opening;
            // 
            // addExpenseToolStripMenuItem
            // 
            addExpenseToolStripMenuItem.Image = Properties.Resources.add32_;
            addExpenseToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            addExpenseToolStripMenuItem.Name = "addExpenseToolStripMenuItem";
            addExpenseToolStripMenuItem.Size = new Size(169, 38);
            addExpenseToolStripMenuItem.Text = "إضافة مصروف";
            addExpenseToolStripMenuItem.Click += addExpenseToolStripMenuItem_Click;
            // 
            // editExpenseToolStripMenuItem
            // 
            editExpenseToolStripMenuItem.Image = Properties.Resources.edit_32;
            editExpenseToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            editExpenseToolStripMenuItem.Name = "editExpenseToolStripMenuItem";
            editExpenseToolStripMenuItem.Size = new Size(169, 38);
            editExpenseToolStripMenuItem.Text = "تعديل المصروف";
            editExpenseToolStripMenuItem.Click += editExpenseToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(166, 6);
            // 
            // deleteExpenseToolStripMenuItem
            // 
            deleteExpenseToolStripMenuItem.Image = Properties.Resources.delete;
            deleteExpenseToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            deleteExpenseToolStripMenuItem.Name = "deleteExpenseToolStripMenuItem";
            deleteExpenseToolStripMenuItem.Size = new Size(169, 38);
            deleteExpenseToolStripMenuItem.Text = "حذف المصروف";
            deleteExpenseToolStripMenuItem.Click += deleteExpenseToolStripMenuItem_Click;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(979, 854);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(133, 54);
            btnClose.TabIndex = 167;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(862, 333);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 168;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(125, 870);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 170;
            lblCount.Text = "???";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(33, 870);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(58, 20);
            label7.TabIndex = 169;
            label7.Text = "الإجمالي";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.expense256_2;
            pictureBox1.Location = new Point(451, 5);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 171;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AllowDrop = true;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(329, 299);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 180;
            label3.Text = "التصنيف";
            // 
            // cbCategory
            // 
            cbCategory.AllowDrop = true;
            cbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategory.FormattingEnabled = true;
            cbCategory.Items.AddRange(new object[] { "Active", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbCategory.Location = new Point(33, 298);
            cbCategory.Margin = new Padding(4, 3, 4, 3);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(288, 23);
            cbCategory.TabIndex = 179;
            cbCategory.SelectedIndexChanged += cbCategory_SelectedIndexChanged;
            // 
            // frmExpensesManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1135, 912);
            Controls.Add(label3);
            Controls.Add(cbCategory);
            Controls.Add(pictureBox1);
            Controls.Add(lblCount);
            Controls.Add(label7);
            Controls.Add(btnExportExcel);
            Controls.Add(btnClose);
            Controls.Add(panel41);
            Controls.Add(btnAddExpense);
            Controls.Add(dtpMax);
            Controls.Add(label5);
            Controls.Add(dtpMin);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(txtFilterValue);
            Controls.Add(btnRefresh);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cbBuildings);
            Name = "frmExpensesManagement";
            Text = "frmExpensesManagement";
            Load += frmExpensesManagement_Load;
            panel41.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvExports).EndInit();
            cmsExpense.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRefresh;
    private Label label2;
    private Label label1;
    private ComboBox cbBuildings;
    private TextBox txtFilterValue;
    private Label label4;
    private DateTimePicker dtpMax;
    private Label label5;
    private DateTimePicker dtpMin;
    private Label label6;
    private Button btnAddExpense;
    private Panel panel41;
    private DataGridView dgvExports;
    private Button btnClose;
    private Button btnExportExcel;
        private Label lblCount;
        private Label label7;
        private ContextMenuStrip cmsExpense;
        private ToolStripMenuItem addExpenseToolStripMenuItem;
        private ToolStripMenuItem editExpenseToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem deleteExpenseToolStripMenuItem;
        private PictureBox pictureBox1;
        private Label label3;
        private ComboBox cbCategory;
    }
}