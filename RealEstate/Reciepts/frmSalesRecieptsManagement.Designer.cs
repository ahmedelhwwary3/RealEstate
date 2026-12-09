namespace RealEstate.Reciepts
{
    partial class frmSalesRecieptsManagement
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
            btnAddNewReciept = new Button();
            label2 = new Label();
            dgvReciepts = new DataGridView();
            btnClose = new Button();
            lblCount = new Label();
            label3 = new Label();
            label1 = new Label();
            cbUserType = new ComboBox();
            cbStatus = new ComboBox();
            txtFilterValue = new TextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvReciepts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnRefresh
            // 
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(1014, 262);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(78, 74);
            btnRefresh.TabIndex = 36;
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnAddNewReciept
            // 
            btnAddNewReciept.Image = Properties.Resources.Add_New_User_321;
            btnAddNewReciept.Location = new Point(1114, 261);
            btnAddNewReciept.Name = "btnAddNewReciept";
            btnAddNewReciept.Size = new Size(78, 75);
            btnAddNewReciept.TabIndex = 35;
            btnAddNewReciept.UseVisualStyleBackColor = true;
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
            dgvReciepts.Location = new Point(12, 342);
            dgvReciepts.Margin = new Padding(4, 3, 4, 3);
            dgvReciepts.Name = "dgvReciepts";
            dgvReciepts.ReadOnly = true;
            dgvReciepts.Size = new Size(1178, 439);
            dgvReciepts.TabIndex = 33;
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
            label1.Location = new Point(613, 314);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(35, 20);
            label1.TabIndex = 29;
            label1.Text = "بحث";
            // 
            // cbUserType
            // 
            cbUserType.FormattingEnabled = true;
            cbUserType.Items.AddRange(new object[] { "None", "User ID", "Person ID", "User Name", "Is Active", "Full Name", "Permissions" });
            cbUserType.Location = new Point(111, 313);
            cbUserType.Margin = new Padding(4, 3, 4, 3);
            cbUserType.Name = "cbUserType";
            cbUserType.Size = new Size(195, 23);
            cbUserType.TabIndex = 28;
            // 
            // cbStatus
            // 
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbStatus.Location = new Point(365, 313);
            cbStatus.Margin = new Padding(4, 3, 4, 3);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(195, 23);
            cbStatus.TabIndex = 27;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(656, 313);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.PlaceholderText = "الاسم الشخصي أو اسم المستخدم";
            txtFilterValue.Size = new Size(262, 23);
            txtFilterValue.TabIndex = 26;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.reciept256;
            pictureBox1.Location = new Point(468, 12);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pbAction";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 25;
            pictureBox1.TabStop = false;
            // 
            // frmRecieptsManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1204, 852);
            Controls.Add(btnRefresh);
            Controls.Add(btnAddNewReciept);
            Controls.Add(label2);
            Controls.Add(dgvReciepts);
            Controls.Add(btnClose);
            Controls.Add(lblCount);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(cbUserType);
            Controls.Add(cbStatus);
            Controls.Add(txtFilterValue);
            Controls.Add(pictureBox1);
            Name = "frmRecieptsManagement";
            Text = "frmReciepts";
            ((System.ComponentModel.ISupportInitialize)dgvReciepts).EndInit();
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
        private ComboBox cbUserType;
        private ComboBox cbStatus;
        private TextBox txtFilterValue;
        private PictureBox pictureBox1;
    }
}