namespace RealEstate.Buildings
{
    partial class frmBuildingDetails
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
            lblCount = new Label();
            label1 = new Label();
            lblExpensesAmount = new Label();
            label14 = new Label();
            lblIsActive = new Label();
            label10 = new Label();
            btnExportExcel = new Button();
            btnRefresh = new Button();
            panel41 = new Panel();
            dgvApartments = new DataGridView();
            cmsApartments = new ContextMenuStrip(components);
            detailsToolStripMenuItem = new ToolStripMenuItem();
            lblFloorsCount = new Label();
            lblMaterialIssuesCount = new Label();
            lblConstructionStatus = new Label();
            lblNotes = new Label();
            lblBuildingAddress = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label2 = new Label();
            lblBuildingName = new Label();
            btnClose = new Button();
            label3 = new Label();
            lblTitle = new Label();
            label9 = new Label();
            lblConstructionDate = new Label();
            panel1 = new Panel();
            panel41.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvApartments).BeginInit();
            cmsApartments.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(127, 723);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 240;
            lblCount.Text = "???";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(35, 723);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 239;
            label1.Text = "الإجمالي";
            // 
            // lblExpensesAmount
            // 
            lblExpensesAmount.AutoSize = true;
            lblExpensesAmount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExpensesAmount.ForeColor = Color.Green;
            lblExpensesAmount.Location = new Point(461, 117);
            lblExpensesAmount.Margin = new Padding(4, 0, 4, 0);
            lblExpensesAmount.Name = "lblExpensesAmount";
            lblExpensesAmount.Size = new Size(70, 20);
            lblExpensesAmount.TabIndex = 236;
            lblExpensesAmount.Text = "اسم المبنى";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(700, 117);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(122, 20);
            label14.TabIndex = 234;
            label14.Text = "إجمالي المصروفات";
            // 
            // lblIsActive
            // 
            lblIsActive.AutoSize = true;
            lblIsActive.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIsActive.ForeColor = Color.Green;
            lblIsActive.Location = new Point(106, 135);
            lblIsActive.Margin = new Padding(4, 0, 4, 0);
            lblIsActive.Name = "lblIsActive";
            lblIsActive.Size = new Size(70, 20);
            lblIsActive.TabIndex = 232;
            lblIsActive.Text = "اسم المبنى";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(323, 135);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(79, 20);
            label10.TabIndex = 230;
            label10.Text = "حالة النشاط";
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(733, 285);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 1;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.AllowDrop = true;
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(832, 285);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 64);
            btnRefresh.TabIndex = 0;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // panel41
            // 
            panel41.BorderStyle = BorderStyle.FixedSingle;
            panel41.Controls.Add(dgvApartments);
            panel41.Location = new Point(15, 355);
            panel41.Name = "panel41";
            panel41.Size = new Size(888, 347);
            panel41.TabIndex = 227;
            // 
            // dgvApartments
            // 
            dgvApartments.AllowUserToAddRows = false;
            dgvApartments.AllowUserToDeleteRows = false;
            dgvApartments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvApartments.ContextMenuStrip = cmsApartments;
            dgvApartments.Dock = DockStyle.Fill;
            dgvApartments.Location = new Point(0, 0);
            dgvApartments.Margin = new Padding(4, 3, 4, 3);
            dgvApartments.Name = "dgvApartments";
            dgvApartments.ReadOnly = true;
            dgvApartments.Size = new Size(886, 345);
            dgvApartments.TabIndex = 138;
            dgvApartments.CellFormatting += dgvContracts_CellFormatting;
            dgvApartments.DataBindingComplete += dgvApartments_DataBindingComplete;
            // 
            // cmsApartments
            // 
            cmsApartments.Items.AddRange(new ToolStripItem[] { detailsToolStripMenuItem });
            cmsApartments.Name = "contextMenuStrip1";
            cmsApartments.Size = new Size(160, 42);
            // 
            // detailsToolStripMenuItem
            // 
            detailsToolStripMenuItem.Image = Properties.Resources.details32;
            detailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            detailsToolStripMenuItem.Name = "detailsToolStripMenuItem";
            detailsToolStripMenuItem.Size = new Size(159, 38);
            detailsToolStripMenuItem.Text = "تفاصيل الشقة";
            detailsToolStripMenuItem.Click += detailsToolStripMenuItem_Click;
            // 
            // lblFloorsCount
            // 
            lblFloorsCount.AutoSize = true;
            lblFloorsCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFloorsCount.ForeColor = Color.Green;
            lblFloorsCount.Location = new Point(106, 171);
            lblFloorsCount.Margin = new Padding(4, 0, 4, 0);
            lblFloorsCount.Name = "lblFloorsCount";
            lblFloorsCount.Size = new Size(70, 20);
            lblFloorsCount.TabIndex = 226;
            lblFloorsCount.Text = "اسم المبنى";
            // 
            // lblMaterialIssuesCount
            // 
            lblMaterialIssuesCount.AutoSize = true;
            lblMaterialIssuesCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMaterialIssuesCount.ForeColor = Color.Green;
            lblMaterialIssuesCount.Location = new Point(106, 99);
            lblMaterialIssuesCount.Margin = new Padding(4, 0, 4, 0);
            lblMaterialIssuesCount.Name = "lblMaterialIssuesCount";
            lblMaterialIssuesCount.Size = new Size(70, 20);
            lblMaterialIssuesCount.TabIndex = 225;
            lblMaterialIssuesCount.Text = "اسم المبنى";
            // 
            // lblConstructionStatus
            // 
            lblConstructionStatus.AutoSize = true;
            lblConstructionStatus.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConstructionStatus.ForeColor = Color.Green;
            lblConstructionStatus.Location = new Point(106, 63);
            lblConstructionStatus.Margin = new Padding(4, 0, 4, 0);
            lblConstructionStatus.Name = "lblConstructionStatus";
            lblConstructionStatus.Size = new Size(70, 20);
            lblConstructionStatus.TabIndex = 224;
            lblConstructionStatus.Text = "اسم المبنى";
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNotes.ForeColor = Color.Red;
            lblNotes.Location = new Point(461, 171);
            lblNotes.Margin = new Padding(4, 0, 4, 0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(70, 20);
            lblNotes.TabIndex = 223;
            lblNotes.Text = "اسم المبنى";
            // 
            // lblBuildingAddress
            // 
            lblBuildingAddress.AutoSize = true;
            lblBuildingAddress.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBuildingAddress.ForeColor = Color.Green;
            lblBuildingAddress.Location = new Point(461, 72);
            lblBuildingAddress.Margin = new Padding(4, 0, 4, 0);
            lblBuildingAddress.Name = "lblBuildingAddress";
            lblBuildingAddress.Size = new Size(70, 20);
            lblBuildingAddress.TabIndex = 222;
            lblBuildingAddress.Text = "اسم المبنى";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(324, 171);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(78, 20);
            label7.TabIndex = 221;
            label7.Text = "عدد الأدوار";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(267, 99);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(135, 20);
            label6.TabIndex = 220;
            label6.Text = "كمية المواد المستهلكة";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(319, 63);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(83, 20);
            label5.TabIndex = 219;
            label5.Text = "حالة الإنشاء";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(770, 72);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 217;
            label2.Text = "العنوان";
            // 
            // lblBuildingName
            // 
            lblBuildingName.AutoSize = true;
            lblBuildingName.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBuildingName.ForeColor = Color.Green;
            lblBuildingName.Location = new Point(461, 27);
            lblBuildingName.Margin = new Padding(4, 0, 4, 0);
            lblBuildingName.Name = "lblBuildingName";
            lblBuildingName.Size = new Size(70, 20);
            lblBuildingName.TabIndex = 216;
            lblBuildingName.Text = "اسم المبنى";
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(707, 708);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 2;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(752, 27);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 214;
            label3.Text = "اسم المبنى";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.White;
            lblTitle.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(373, 9);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(192, 39);
            lblTitle.TabIndex = 213;
            lblTitle.Tag = "";
            lblTitle.Text = "تفاصيل المبنى";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(311, 27);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(91, 20);
            label9.TabIndex = 231;
            label9.Text = "تاريخ الإنشاء";
            // 
            // lblConstructionDate
            // 
            lblConstructionDate.AutoSize = true;
            lblConstructionDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConstructionDate.ForeColor = Color.Green;
            lblConstructionDate.Location = new Point(106, 27);
            lblConstructionDate.Margin = new Padding(4, 0, 4, 0);
            lblConstructionDate.Name = "lblConstructionDate";
            lblConstructionDate.Size = new Size(70, 20);
            lblConstructionDate.TabIndex = 233;
            lblConstructionDate.Text = "اسم المبنى";
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblExpensesAmount);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(lblConstructionDate);
            panel1.Controls.Add(lblIsActive);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(lblFloorsCount);
            panel1.Controls.Add(lblMaterialIssuesCount);
            panel1.Controls.Add(lblConstructionStatus);
            panel1.Controls.Add(lblNotes);
            panel1.Controls.Add(lblBuildingAddress);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblBuildingName);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(16, 57);
            panel1.Name = "panel1";
            panel1.Size = new Size(886, 219);
            panel1.TabIndex = 241;
            // 
            // frmBuildingDetails
            // 
            AcceptButton = btnRefresh;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(915, 764);
            Controls.Add(panel1);
            Controls.Add(lblCount);
            Controls.Add(label1);
            Controls.Add(btnExportExcel);
            Controls.Add(btnRefresh);
            Controls.Add(panel41);
            Controls.Add(btnClose);
            Controls.Add(lblTitle);
            Name = "frmBuildingDetails";
            Text = "frmBuildingDetails";
            Load += frmBuildingDetails_Load;
            panel41.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvApartments).EndInit();
            cmsApartments.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCount;
        private Label label1;
        private Label lblExpensesAmount;
        private Label label14;
        private Label lblIsActive;
        private Label label10;
        private Button btnExportExcel;
        private Button btnRefresh;
        private Panel panel41;
        private DataGridView dgvApartments;
        private Label lblFloorsCount;
        private Label lblMaterialIssuesCount;
        private Label lblConstructionStatus;
        private Label lblNotes;
        private Label lblBuildingAddress;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label2;
        private Label lblBuildingName;
        private Button btnClose;
        private Label label3;
        private Label lblTitle;
        private Label label9;
        private Label lblConstructionDate;
        private ContextMenuStrip cmsApartments;
        private ToolStripMenuItem detailsToolStripMenuItem;
        private Panel panel1;
    }
}