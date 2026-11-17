namespace RealEstate.Dashboard
{
    partial class frmMainDashboard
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
            msNav = new MenuStrip();
            peopleToolStripMenuItem = new ToolStripMenuItem();
            العماراتToolStripMenuItem = new ToolStripMenuItem();
            الأدوارToolStripMenuItem = new ToolStripMenuItem();
            الشققToolStripMenuItem = new ToolStripMenuItem();
            التشطيباتToolStripMenuItem = new ToolStripMenuItem();
            applicationsToolStripMenuItem = new ToolStripMenuItem();
            المبيعاتToolStripMenuItem = new ToolStripMenuItem();
            manageApplicationTypesToolStripMenuItem = new ToolStripMenuItem();
            manageTestTypesToolStripMenuItem = new ToolStripMenuItem();
            manageUsersPermissionsToolStripMenuItem = new ToolStripMenuItem();
            updateUsersToolStripMenuItem = new ToolStripMenuItem();
            usersToolStripMenuItem = new ToolStripMenuItem();
            الموردونToolStripMenuItem = new ToolStripMenuItem();
            واتيرالشراءToolStripMenuItem = new ToolStripMenuItem();
            المدفوعاتToolStripMenuItem = new ToolStripMenuItem();
            المرتجعاتToolStripMenuItem = new ToolStripMenuItem();
            accountSettingsToolStripMenuItem = new ToolStripMenuItem();
            currentUserInfoToolStripMenuItem = new ToolStripMenuItem();
            changePasswordToolStripMenuItem = new ToolStripMenuItem();
            الوحداتToolStripMenuItem = new ToolStripMenuItem();
            الأرصدةToolStripMenuItem = new ToolStripMenuItem();
            الصرفوالحركاتToolStripMenuItem = new ToolStripMenuItem();
            المصروفاتToolStripMenuItem = new ToolStripMenuItem();
            المصروفاتToolStripMenuItem1 = new ToolStripMenuItem();
            الإيراداتالأخرىToolStripMenuItem = new ToolStripMenuItem();
            التقاريرToolStripMenuItem = new ToolStripMenuItem();
            المستخدمونToolStripMenuItem = new ToolStripMenuItem();
            المستخدمونToolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            بياناتالشركةToolStripMenuItem2 = new ToolStripMenuItem();
            إعداداتالنظامToolStripMenuItem1 = new ToolStripMenuItem();
            الترقيمToolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            تسجيلخروجToolStripMenuItem = new ToolStripMenuItem();
            pbLogo = new PictureBox();
            msNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            SuspendLayout();
            // 
            // msNav
            // 
            msNav.BackColor = Color.White;
            msNav.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            msNav.Items.AddRange(new ToolStripItem[] { peopleToolStripMenuItem, applicationsToolStripMenuItem, usersToolStripMenuItem, accountSettingsToolStripMenuItem, المصروفاتToolStripMenuItem, التقاريرToolStripMenuItem, المستخدمونToolStripMenuItem });
            msNav.Location = new Point(0, 0);
            msNav.Name = "msNav";
            msNav.Padding = new Padding(7, 2, 0, 2);
            msNav.RightToLeft = RightToLeft.Yes;
            msNav.Size = new Size(1287, 72);
            msNav.TabIndex = 25;
            msNav.Text = "menuStrip2";
            // 
            // peopleToolStripMenuItem
            // 
            peopleToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { العماراتToolStripMenuItem, الأدوارToolStripMenuItem, الشققToolStripMenuItem, التشطيباتToolStripMenuItem });
            peopleToolStripMenuItem.Image = Properties.Resources.building;
            peopleToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            peopleToolStripMenuItem.Name = "peopleToolStripMenuItem";
            peopleToolStripMenuItem.Size = new Size(153, 68);
            peopleToolStripMenuItem.Text = "العقارات";
            // 
            // العماراتToolStripMenuItem
            // 
            العماراتToolStripMenuItem.Name = "العماراتToolStripMenuItem";
            العماراتToolStripMenuItem.Size = new Size(180, 30);
            العماراتToolStripMenuItem.Text = "العمارات";
            العماراتToolStripMenuItem.Click += العماراتToolStripMenuItem_Click;
            // 
            // الأدوارToolStripMenuItem
            // 
            الأدوارToolStripMenuItem.Name = "الأدوارToolStripMenuItem";
            الأدوارToolStripMenuItem.Size = new Size(180, 30);
            الأدوارToolStripMenuItem.Text = "الأدوار";
            الأدوارToolStripMenuItem.Click += الأدوارToolStripMenuItem_Click;
            // 
            // الشققToolStripMenuItem
            // 
            الشققToolStripMenuItem.Name = "الشققToolStripMenuItem";
            الشققToolStripMenuItem.Size = new Size(180, 30);
            الشققToolStripMenuItem.Text = "الشقق";
            الشققToolStripMenuItem.Click += الشققToolStripMenuItem_Click;
            // 
            // التشطيباتToolStripMenuItem
            // 
            التشطيباتToolStripMenuItem.Name = "التشطيباتToolStripMenuItem";
            التشطيباتToolStripMenuItem.Size = new Size(180, 30);
            التشطيباتToolStripMenuItem.Text = "التشطيبات";
            التشطيباتToolStripMenuItem.Click += التشطيباتToolStripMenuItem_Click;
            // 
            // applicationsToolStripMenuItem
            // 
            applicationsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { المبيعاتToolStripMenuItem, manageApplicationTypesToolStripMenuItem, manageTestTypesToolStripMenuItem, manageUsersPermissionsToolStripMenuItem, updateUsersToolStripMenuItem });
            applicationsToolStripMenuItem.Image = Properties.Resources.sales;
            applicationsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            applicationsToolStripMenuItem.Name = "applicationsToolStripMenuItem";
            applicationsToolStripMenuItem.Size = new Size(155, 68);
            applicationsToolStripMenuItem.Text = "المبيعات";
            // 
            // المبيعاتToolStripMenuItem
            // 
            المبيعاتToolStripMenuItem.Name = "المبيعاتToolStripMenuItem";
            المبيعاتToolStripMenuItem.Size = new Size(180, 30);
            المبيعاتToolStripMenuItem.Text = "المبيعات";
            المبيعاتToolStripMenuItem.Click += المبيعاتToolStripMenuItem_Click;
            // 
            // manageApplicationTypesToolStripMenuItem
            // 
            manageApplicationTypesToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            manageApplicationTypesToolStripMenuItem.Name = "manageApplicationTypesToolStripMenuItem";
            manageApplicationTypesToolStripMenuItem.Size = new Size(180, 30);
            manageApplicationTypesToolStripMenuItem.Text = "العملاء";
            manageApplicationTypesToolStripMenuItem.Click += manageApplicationTypesToolStripMenuItem_Click;
            // 
            // manageTestTypesToolStripMenuItem
            // 
            manageTestTypesToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            manageTestTypesToolStripMenuItem.Name = "manageTestTypesToolStripMenuItem";
            manageTestTypesToolStripMenuItem.Size = new Size(180, 30);
            manageTestTypesToolStripMenuItem.Text = "عقود البيع";
            manageTestTypesToolStripMenuItem.Click += manageTestTypesToolStripMenuItem_Click;
            // 
            // manageUsersPermissionsToolStripMenuItem
            // 
            manageUsersPermissionsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            manageUsersPermissionsToolStripMenuItem.Name = "manageUsersPermissionsToolStripMenuItem";
            manageUsersPermissionsToolStripMenuItem.Size = new Size(180, 30);
            manageUsersPermissionsToolStripMenuItem.Text = "الأقساط";
            manageUsersPermissionsToolStripMenuItem.Click += manageUsersPermissionsToolStripMenuItem_Click;
            // 
            // updateUsersToolStripMenuItem
            // 
            updateUsersToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            updateUsersToolStripMenuItem.Name = "updateUsersToolStripMenuItem";
            updateUsersToolStripMenuItem.Size = new Size(180, 30);
            updateUsersToolStripMenuItem.Text = "التحصيلات";
            updateUsersToolStripMenuItem.Click += updateUsersToolStripMenuItem_Click;
            // 
            // usersToolStripMenuItem
            // 
            usersToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { الموردونToolStripMenuItem, واتيرالشراءToolStripMenuItem, المدفوعاتToolStripMenuItem, المرتجعاتToolStripMenuItem });
            usersToolStripMenuItem.Image = Properties.Resources.purchase;
            usersToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            usersToolStripMenuItem.Size = new Size(170, 68);
            usersToolStripMenuItem.Text = "المشتريات";
            // 
            // الموردونToolStripMenuItem
            // 
            الموردونToolStripMenuItem.Name = "الموردونToolStripMenuItem";
            الموردونToolStripMenuItem.Size = new Size(180, 30);
            الموردونToolStripMenuItem.Text = "الموردون";
            الموردونToolStripMenuItem.Click += الموردونToolStripMenuItem_Click;
            // 
            // واتيرالشراءToolStripMenuItem
            // 
            واتيرالشراءToolStripMenuItem.Name = "واتيرالشراءToolStripMenuItem";
            واتيرالشراءToolStripMenuItem.Size = new Size(180, 30);
            واتيرالشراءToolStripMenuItem.Text = "فواتير الشراء";
            واتيرالشراءToolStripMenuItem.Click += واتيرالشراءToolStripMenuItem_Click;
            // 
            // المدفوعاتToolStripMenuItem
            // 
            المدفوعاتToolStripMenuItem.Name = "المدفوعاتToolStripMenuItem";
            المدفوعاتToolStripMenuItem.Size = new Size(180, 30);
            المدفوعاتToolStripMenuItem.Text = "المدفوعات";
            المدفوعاتToolStripMenuItem.Click += المدفوعاتToolStripMenuItem_Click;
            // 
            // المرتجعاتToolStripMenuItem
            // 
            المرتجعاتToolStripMenuItem.Name = "المرتجعاتToolStripMenuItem";
            المرتجعاتToolStripMenuItem.Size = new Size(180, 30);
            المرتجعاتToolStripMenuItem.Text = "المرتجعات";
            المرتجعاتToolStripMenuItem.Click += المرتجعاتToolStripMenuItem_Click;
            // 
            // accountSettingsToolStripMenuItem
            // 
            accountSettingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { currentUserInfoToolStripMenuItem, changePasswordToolStripMenuItem, الوحداتToolStripMenuItem, الأرصدةToolStripMenuItem, الصرفوالحركاتToolStripMenuItem });
            accountSettingsToolStripMenuItem.Image = Properties.Resources.inventory;
            accountSettingsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            accountSettingsToolStripMenuItem.Name = "accountSettingsToolStripMenuItem";
            accountSettingsToolStripMenuItem.Size = new Size(150, 68);
            accountSettingsToolStripMenuItem.Text = "المخزون";
            // 
            // currentUserInfoToolStripMenuItem
            // 
            currentUserInfoToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            currentUserInfoToolStripMenuItem.Name = "currentUserInfoToolStripMenuItem";
            currentUserInfoToolStripMenuItem.Size = new Size(212, 30);
            currentUserInfoToolStripMenuItem.Text = "الأصناف";
            currentUserInfoToolStripMenuItem.Click += ItemsToolStripMenuItem_Click;
            // 
            // changePasswordToolStripMenuItem
            // 
            changePasswordToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            changePasswordToolStripMenuItem.Size = new Size(212, 30);
            changePasswordToolStripMenuItem.Text = "التصنيفات";
            changePasswordToolStripMenuItem.Click += CategoriesToolStripMenuItem_Click;
            // 
            // الوحداتToolStripMenuItem
            // 
            الوحداتToolStripMenuItem.Name = "الوحداتToolStripMenuItem";
            الوحداتToolStripMenuItem.Size = new Size(212, 30);
            الوحداتToolStripMenuItem.Text = "الوحدات";
            الوحداتToolStripMenuItem.Click += UnitsToolStripMenuItem_Click;
            // 
            // الأرصدةToolStripMenuItem
            // 
            الأرصدةToolStripMenuItem.Name = "الأرصدةToolStripMenuItem";
            الأرصدةToolStripMenuItem.Size = new Size(212, 30);
            الأرصدةToolStripMenuItem.Text = "الأرصدة";
            الأرصدةToolStripMenuItem.Click += الأرصدةToolStripMenuItem_Click;
            // 
            // الصرفوالحركاتToolStripMenuItem
            // 
            الصرفوالحركاتToolStripMenuItem.Name = "الصرفوالحركاتToolStripMenuItem";
            الصرفوالحركاتToolStripMenuItem.Size = new Size(212, 30);
            الصرفوالحركاتToolStripMenuItem.Text = "الصرف والحركات";
            الصرفوالحركاتToolStripMenuItem.Click += الصرفوالحركاتToolStripMenuItem_Click;
            // 
            // المصروفاتToolStripMenuItem
            // 
            المصروفاتToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { المصروفاتToolStripMenuItem1, الإيراداتالأخرىToolStripMenuItem });
            المصروفاتToolStripMenuItem.Image = Properties.Resources.expensess;
            المصروفاتToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            المصروفاتToolStripMenuItem.Name = "المصروفاتToolStripMenuItem";
            المصروفاتToolStripMenuItem.Size = new Size(175, 68);
            المصروفاتToolStripMenuItem.Text = "المصروفات";
            // 
            // المصروفاتToolStripMenuItem1
            // 
            المصروفاتToolStripMenuItem1.Name = "المصروفاتToolStripMenuItem1";
            المصروفاتToolStripMenuItem1.Size = new Size(201, 30);
            المصروفاتToolStripMenuItem1.Text = "المصروفات";
            المصروفاتToolStripMenuItem1.Click += ExpensestoolStripMenuItem1_Click;
            // 
            // الإيراداتالأخرىToolStripMenuItem
            // 
            الإيراداتالأخرىToolStripMenuItem.Name = "الإيراداتالأخرىToolStripMenuItem";
            الإيراداتالأخرىToolStripMenuItem.Size = new Size(201, 30);
            الإيراداتالأخرىToolStripMenuItem.Text = "الإيرادات الأخرى";
            الإيراداتالأخرىToolStripMenuItem.Click += OtherExpensesToolStripMenuItem_Click;
            // 
            // التقاريرToolStripMenuItem
            // 
            التقاريرToolStripMenuItem.Image = Properties.Resources.report__1_;
            التقاريرToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            التقاريرToolStripMenuItem.Name = "التقاريرToolStripMenuItem";
            التقاريرToolStripMenuItem.Size = new Size(144, 68);
            التقاريرToolStripMenuItem.Text = "التقارير";
            التقاريرToolStripMenuItem.Click += ReportstoolStripMenuItem_Click;
            // 
            // المستخدمونToolStripMenuItem
            // 
            المستخدمونToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { المستخدمونToolStripMenuItem1, toolStripMenuItem1, بياناتالشركةToolStripMenuItem2, إعداداتالنظامToolStripMenuItem1, الترقيمToolStripMenuItem1, toolStripMenuItem2, تسجيلخروجToolStripMenuItem });
            المستخدمونToolStripMenuItem.Image = Properties.Resources.user64;
            المستخدمونToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            المستخدمونToolStripMenuItem.Name = "المستخدمونToolStripMenuItem";
            المستخدمونToolStripMenuItem.Size = new Size(281, 68);
            المستخدمونToolStripMenuItem.Text = "المستخدمون و الإعدادات";
            // 
            // المستخدمونToolStripMenuItem1
            // 
            المستخدمونToolStripMenuItem1.Name = "المستخدمونToolStripMenuItem1";
            المستخدمونToolStripMenuItem1.Size = new Size(201, 30);
            المستخدمونToolStripMenuItem1.Text = "المستخدمون";
            المستخدمونToolStripMenuItem1.Click += UsersToolStripMenuItem1_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(198, 6);
            // 
            // بياناتالشركةToolStripMenuItem2
            // 
            بياناتالشركةToolStripMenuItem2.Name = "بياناتالشركةToolStripMenuItem2";
            بياناتالشركةToolStripMenuItem2.Size = new Size(201, 30);
            بياناتالشركةToolStripMenuItem2.Text = "\tبيانات الشركة";
            بياناتالشركةToolStripMenuItem2.Click += CompanyInformationToolStripMenuItem2_Click;
            // 
            // إعداداتالنظامToolStripMenuItem1
            // 
            إعداداتالنظامToolStripMenuItem1.Name = "إعداداتالنظامToolStripMenuItem1";
            إعداداتالنظامToolStripMenuItem1.Size = new Size(201, 30);
            إعداداتالنظامToolStripMenuItem1.Text = "إعدادات النظام";
            إعداداتالنظامToolStripMenuItem1.Click += SystemSettingsToolStripMenuItem1_Click;
            // 
            // الترقيمToolStripMenuItem1
            // 
            الترقيمToolStripMenuItem1.Image = Properties.Resources.Add_New_User_321;
            الترقيمToolStripMenuItem1.Name = "الترقيمToolStripMenuItem1";
            الترقيمToolStripMenuItem1.Size = new Size(201, 30);
            الترقيمToolStripMenuItem1.Text = "الترقيم";
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(198, 6);
            // 
            // تسجيلخروجToolStripMenuItem
            // 
            تسجيلخروجToolStripMenuItem.Name = "تسجيلخروجToolStripMenuItem";
            تسجيلخروجToolStripMenuItem.Size = new Size(201, 30);
            تسجيلخروجToolStripMenuItem.Text = "تسجيل خروج";
            تسجيلخروجToolStripMenuItem.Click += LogoutToolStripMenuItem_Click;
            // 
            // pbLogo
            // 
            pbLogo.Dock = DockStyle.Fill;
            pbLogo.Image = Properties.Resources.logo1;
            pbLogo.Location = new Point(0, 72);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(1287, 561);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabIndex = 27;
            pbLogo.TabStop = false;
            // 
            // frmMainDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1287, 633);
            Controls.Add(pbLogo);
            Controls.Add(msNav);
            IsMdiContainer = true;
            Name = "frmMainDashboard";
            Text = "frmDashboard";
            Load += frmMain_Load;
            msNav.ResumeLayout(false);
            msNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip msNav;
        private ToolStripMenuItem applicationsToolStripMenuItem;
        private ToolStripMenuItem manageApplicationTypesToolStripMenuItem;
        private ToolStripMenuItem manageTestTypesToolStripMenuItem;
        private ToolStripMenuItem manageUsersPermissionsToolStripMenuItem;
        private ToolStripMenuItem updateUsersToolStripMenuItem;
        private ToolStripMenuItem peopleToolStripMenuItem;
        private ToolStripMenuItem usersToolStripMenuItem;
        private ToolStripMenuItem accountSettingsToolStripMenuItem;
        private ToolStripMenuItem currentUserInfoToolStripMenuItem;
        private ToolStripMenuItem changePasswordToolStripMenuItem;
        private ToolStripMenuItem المصروفاتToolStripMenuItem;
        private ToolStripMenuItem التقاريرToolStripMenuItem;
        private ToolStripMenuItem المستخدمونToolStripMenuItem;
        private ToolStripMenuItem العماراتToolStripMenuItem;
        private ToolStripMenuItem الأدوارToolStripMenuItem;
        private ToolStripMenuItem الشققToolStripMenuItem;
        private ToolStripMenuItem التشطيباتToolStripMenuItem;
        private ToolStripMenuItem الموردونToolStripMenuItem;
        private ToolStripMenuItem واتيرالشراءToolStripMenuItem;
        private ToolStripMenuItem المبيعاتToolStripMenuItem;
        private ToolStripMenuItem المدفوعاتToolStripMenuItem;
        private ToolStripMenuItem المرتجعاتToolStripMenuItem;
        private ToolStripMenuItem الوحداتToolStripMenuItem;
        private ToolStripMenuItem الأرصدةToolStripMenuItem;
        private ToolStripMenuItem الصرفوالحركاتToolStripMenuItem;
        private ToolStripMenuItem المصروفاتToolStripMenuItem1;
        private ToolStripMenuItem الإيراداتالأخرىToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem المستخدمونToolStripMenuItem1;
        private ToolStripMenuItem بياناتالشركةToolStripMenuItem2;
        private ToolStripMenuItem إعداداتالنظامToolStripMenuItem1;
        private ToolStripMenuItem الترقيمToolStripMenuItem1;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem تسجيلخروجToolStripMenuItem;
        private PictureBox pbLogo;
    }
}