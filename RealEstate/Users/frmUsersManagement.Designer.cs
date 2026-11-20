namespace PresentationLayer.Users
{
    partial class frmUsersManagement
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
            label2 = new Label();
            dgvUsers = new DataGridView();
            cmsModifyUser = new ContextMenuStrip(components);
            AddUserToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripSeparator();
            EditUserToolStripMenuItem = new ToolStripMenuItem();
            تغييرالباسووردToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            ActivateOrDeactivateToolStripMenuItem = new ToolStripMenuItem();
            DeleteUserToolStripMenuItem = new ToolStripMenuItem();
            addNewUserToolStripMenuItem = new ToolStripSeparator();
            toolStripMenuItem1 = new ToolStripSeparator();
            sendEmailToolStripMenuItem = new ToolStripMenuItem();
            sendSMSToolStripMenuItem = new ToolStripMenuItem();
            btnClose = new Button();
            lblCount = new Label();
            label3 = new Label();
            label1 = new Label();
            cbUserType = new ComboBox();
            cbStatus = new ComboBox();
            txtFilterValue = new TextBox();
            pictureBox1 = new PictureBox();
            btnAddNewUser = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            cmsModifyUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(615, 241);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(231, 39);
            label2.TabIndex = 22;
            label2.Tag = "MainTitle";
            label2.Text = "إدارة المستخدمين";
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.ContextMenuStrip = cmsModifyUser;
            dgvUsers.Location = new Point(12, 342);
            dgvUsers.Margin = new Padding(4, 3, 4, 3);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.Size = new Size(1352, 370);
            dgvUsers.TabIndex = 21;
            dgvUsers.DataBindingComplete += dgvUsers_DataBindingComplete;
            // 
            // cmsModifyUser
            // 
            cmsModifyUser.Items.AddRange(new ToolStripItem[] { AddUserToolStripMenuItem, toolStripMenuItem3, EditUserToolStripMenuItem, تغييرالباسووردToolStripMenuItem, toolStripMenuItem2, ActivateOrDeactivateToolStripMenuItem, DeleteUserToolStripMenuItem });
            cmsModifyUser.Name = "cmsModifyUser";
            cmsModifyUser.Size = new Size(219, 228);
            cmsModifyUser.Opening += contextMenuStrip1_Opening;
            // 
            // AddUserToolStripMenuItem
            // 
            AddUserToolStripMenuItem.Image = RealEstate.Properties.Resources.Add_New_User_321;
            AddUserToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            AddUserToolStripMenuItem.Name = "AddUserToolStripMenuItem";
            AddUserToolStripMenuItem.Size = new Size(218, 38);
            AddUserToolStripMenuItem.Text = "انشاء مستخدم جديد";
            AddUserToolStripMenuItem.Click += AddUserToolStripMenuItem_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(215, 6);
            // 
            // EditUserToolStripMenuItem
            // 
            EditUserToolStripMenuItem.Image = RealEstate.Properties.Resources.edit_32;
            EditUserToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            EditUserToolStripMenuItem.Name = "EditUserToolStripMenuItem";
            EditUserToolStripMenuItem.Size = new Size(218, 38);
            EditUserToolStripMenuItem.Text = "تعديل المستخدم";
            EditUserToolStripMenuItem.Click += EditUserToolStripMenuItem_Click;
            // 
            // تغييرالباسووردToolStripMenuItem
            // 
            تغييرالباسووردToolStripMenuItem.Image = RealEstate.Properties.Resources.change_password;
            تغييرالباسووردToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            تغييرالباسووردToolStripMenuItem.Name = "تغييرالباسووردToolStripMenuItem";
            تغييرالباسووردToolStripMenuItem.Size = new Size(218, 38);
            تغييرالباسووردToolStripMenuItem.Text = "تغيير كلمة السر";
            تغييرالباسووردToolStripMenuItem.Click += ChangePasswordToolStripMenuItem_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(215, 6);
            // 
            // ActivateOrDeactivateToolStripMenuItem
            // 
            ActivateOrDeactivateToolStripMenuItem.Image = RealEstate.Properties.Resources.deactivate;
            ActivateOrDeactivateToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            ActivateOrDeactivateToolStripMenuItem.Name = "ActivateOrDeactivateToolStripMenuItem";
            ActivateOrDeactivateToolStripMenuItem.Size = new Size(218, 38);
            ActivateOrDeactivateToolStripMenuItem.Text = "تعطيل المستخدم";
            ActivateOrDeactivateToolStripMenuItem.Click += ActivateOrDeactivateUserToolStripMenuItem_Click;
            // 
            // DeleteUserToolStripMenuItem
            // 
            DeleteUserToolStripMenuItem.Image = RealEstate.Properties.Resources.delete;
            DeleteUserToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            DeleteUserToolStripMenuItem.Name = "DeleteUserToolStripMenuItem";
            DeleteUserToolStripMenuItem.Size = new Size(218, 38);
            DeleteUserToolStripMenuItem.Text = "حذف المستخدم من النظام";
            DeleteUserToolStripMenuItem.Click += DeleteUserToolStripMenuItem_Click;
            // 
            // addNewUserToolStripMenuItem
            // 
            addNewUserToolStripMenuItem.Name = "addNewUserToolStripMenuItem";
            addNewUserToolStripMenuItem.Size = new Size(177, 6);
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(177, 6);
            // 
            // sendEmailToolStripMenuItem
            // 
            sendEmailToolStripMenuItem.Name = "sendEmailToolStripMenuItem";
            sendEmailToolStripMenuItem.Size = new Size(180, 22);
            // 
            // sendSMSToolStripMenuItem
            // 
            sendSMSToolStripMenuItem.Name = "sendSMSToolStripMenuItem";
            sendSMSToolStripMenuItem.Size = new Size(180, 22);
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Right;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(1226, 730);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(138, 47);
            btnClose.TabIndex = 20;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblCount
            // 
            lblCount.Anchor = AnchorStyles.Left;
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(138, 741);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 19;
            lblCount.Text = "???";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(46, 741);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 18;
            label3.Text = "الإجمالي";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(66, 308);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(38, 20);
            label1.TabIndex = 17;
            label1.Text = "فلترة";
            // 
            // cbUserType
            // 
            cbUserType.Anchor = AnchorStyles.Left;
            cbUserType.FormattingEnabled = true;
            cbUserType.Items.AddRange(new object[] { "None", "User ID", "Person ID", "User Name", "Is Active", "Full Name", "Permissions" });
            cbUserType.Location = new Point(150, 308);
            cbUserType.Margin = new Padding(4, 3, 4, 3);
            cbUserType.Name = "cbUserType";
            cbUserType.Size = new Size(195, 23);
            cbUserType.TabIndex = 16;
            cbUserType.SelectedIndexChanged += cbUserType_SelectedIndexChanged;
            // 
            // cbStatus
            // 
            cbStatus.Anchor = AnchorStyles.Right;
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbStatus.Location = new Point(404, 308);
            cbStatus.Margin = new Padding(4, 3, 4, 3);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(195, 23);
            cbStatus.TabIndex = 15;
            cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Anchor = AnchorStyles.None;
            txtFilterValue.Location = new Point(658, 308);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(262, 23);
            txtFilterValue.TabIndex = 14;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.Image = RealEstate.Properties.Resources.Users_2_400;
            pictureBox1.Location = new Point(598, 12);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // btnAddNewUser
            // 
            btnAddNewUser.Anchor = AnchorStyles.Right;
            btnAddNewUser.Image = RealEstate.Properties.Resources.Add_New_User_321;
            btnAddNewUser.Location = new Point(1286, 261);
            btnAddNewUser.Name = "btnAddNewUser";
            btnAddNewUser.Size = new Size(78, 75);
            btnAddNewUser.TabIndex = 23;
            btnAddNewUser.UseVisualStyleBackColor = true;
            btnAddNewUser.Click += btnAddUser_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Right;
            btnRefresh.Image = RealEstate.Properties.Resources.refresh;
            btnRefresh.Location = new Point(1186, 262);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(78, 74);
            btnRefresh.TabIndex = 24;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // frmUsersManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnClose;
            ClientSize = new Size(1378, 787);
            Controls.Add(btnRefresh);
            Controls.Add(btnAddNewUser);
            Controls.Add(label2);
            Controls.Add(dgvUsers);
            Controls.Add(btnClose);
            Controls.Add(lblCount);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(cbUserType);
            Controls.Add(cbStatus);
            Controls.Add(txtFilterValue);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmUsersManagement";
            Text = "frmUsersManagement";
            Load += frmUsersManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            cmsModifyUser.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbUserType;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ContextMenuStrip cmsModifyUser;
        private System.Windows.Forms.ToolStripMenuItem showDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator addNewUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addNewUserToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem; 
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem sendEmailToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sendSMSToolStripMenuItem;
        private Button btnAddNewUser;
        private ToolStripMenuItem AddUserToolStripMenuItem;
        private ToolStripMenuItem EditUserToolStripMenuItem;
        private ToolStripMenuItem ActivateOrDeactivateToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripSeparator toolStripMenuItem3;
        private ToolStripMenuItem تغييرالباسووردToolStripMenuItem;
        private ToolStripMenuItem DeleteUserToolStripMenuItem;
        private Button btnRefresh;
    }
}