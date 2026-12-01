namespace RealEstate.Buildings
{
    partial class frmApartmentDetails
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
            btnClose = new Button();
            label3 = new Label();
            lblTitle = new Label();
            lblBuildingName = new Label();
            label2 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            lblBlockStatus = new Label();
            lblFinishingType = new Label();
            lblConstructionStatus = new Label();
            lblArea = new Label();
            lblApartmentNumber = new Label();
            panel41 = new Panel();
            dgvContracts = new DataGridView();
            btnExportExcel = new Button();
            btnRefresh = new Button();
            lblBlockReason = new Label();
            lblIsActive = new Label();
            label9 = new Label();
            label10 = new Label();
            lblbathroomsCount = new Label();
            lblRoomsCount = new Label();
            label13 = new Label();
            label14 = new Label();
            llBuilding = new LinkLabel();
            lblCount = new Label();
            label1 = new Label();
            panel1 = new Panel();
            panel41.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvContracts).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(563, 736);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 187;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(596, 15);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 185;
            label3.Text = "اسم المبنى";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.White;
            lblTitle.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(295, 9);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(182, 39);
            lblTitle.TabIndex = 184;
            lblTitle.Tag = "";
            lblTitle.Text = "تفاصيل الشقة";
            // 
            // lblBuildingName
            // 
            lblBuildingName.AutoSize = true;
            lblBuildingName.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBuildingName.ForeColor = Color.Green;
            lblBuildingName.Location = new Point(402, 15);
            lblBuildingName.Margin = new Padding(4, 0, 4, 0);
            lblBuildingName.Name = "lblBuildingName";
            lblBuildingName.Size = new Size(70, 20);
            lblBuildingName.TabIndex = 188;
            lblBuildingName.Text = "اسم المبنى";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(599, 60);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 189;
            label2.Text = "رقم الشقة";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(610, 105);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(56, 20);
            label4.TabIndex = 190;
            label4.Text = "المساحة";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(263, 15);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(83, 20);
            label5.TabIndex = 191;
            label5.Text = "حالة الإنشاء";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(286, 60);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(60, 20);
            label6.TabIndex = 192;
            label6.Text = "التشطيب";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(267, 150);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(79, 20);
            label7.TabIndex = 193;
            label7.Text = "حالة الحجب";
            // 
            // lblBlockStatus
            // 
            lblBlockStatus.AutoSize = true;
            lblBlockStatus.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBlockStatus.ForeColor = Color.Green;
            lblBlockStatus.Location = new Point(64, 150);
            lblBlockStatus.Margin = new Padding(4, 0, 4, 0);
            lblBlockStatus.Name = "lblBlockStatus";
            lblBlockStatus.Size = new Size(70, 20);
            lblBlockStatus.TabIndex = 198;
            lblBlockStatus.Text = "اسم المبنى";
            // 
            // lblFinishingType
            // 
            lblFinishingType.AutoSize = true;
            lblFinishingType.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFinishingType.ForeColor = Color.Green;
            lblFinishingType.Location = new Point(64, 60);
            lblFinishingType.Margin = new Padding(4, 0, 4, 0);
            lblFinishingType.Name = "lblFinishingType";
            lblFinishingType.Size = new Size(70, 20);
            lblFinishingType.TabIndex = 197;
            lblFinishingType.Text = "اسم المبنى";
            // 
            // lblConstructionStatus
            // 
            lblConstructionStatus.AutoSize = true;
            lblConstructionStatus.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConstructionStatus.ForeColor = Color.Green;
            lblConstructionStatus.Location = new Point(64, 15);
            lblConstructionStatus.Margin = new Padding(4, 0, 4, 0);
            lblConstructionStatus.Name = "lblConstructionStatus";
            lblConstructionStatus.Size = new Size(70, 20);
            lblConstructionStatus.TabIndex = 196;
            lblConstructionStatus.Text = "اسم المبنى";
            // 
            // lblArea
            // 
            lblArea.AutoSize = true;
            lblArea.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblArea.ForeColor = Color.Green;
            lblArea.Location = new Point(402, 105);
            lblArea.Margin = new Padding(4, 0, 4, 0);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(70, 20);
            lblArea.TabIndex = 195;
            lblArea.Text = "اسم المبنى";
            // 
            // lblApartmentNumber
            // 
            lblApartmentNumber.AutoSize = true;
            lblApartmentNumber.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApartmentNumber.ForeColor = Color.Green;
            lblApartmentNumber.Location = new Point(402, 60);
            lblApartmentNumber.Margin = new Padding(4, 0, 4, 0);
            lblApartmentNumber.Name = "lblApartmentNumber";
            lblApartmentNumber.Size = new Size(70, 20);
            lblApartmentNumber.TabIndex = 194;
            lblApartmentNumber.Text = "اسم المبنى";
            // 
            // panel41
            // 
            panel41.BorderStyle = BorderStyle.FixedSingle;
            panel41.Controls.Add(dgvContracts);
            panel41.Location = new Point(8, 385);
            panel41.Name = "panel41";
            panel41.Size = new Size(744, 345);
            panel41.TabIndex = 199;
            // 
            // dgvContracts
            // 
            dgvContracts.AllowUserToAddRows = false;
            dgvContracts.AllowUserToDeleteRows = false;
            dgvContracts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContracts.Dock = DockStyle.Fill;
            dgvContracts.Location = new Point(0, 0);
            dgvContracts.Margin = new Padding(4, 3, 4, 3);
            dgvContracts.Name = "dgvContracts";
            dgvContracts.ReadOnly = true;
            dgvContracts.Size = new Size(742, 343);
            dgvContracts.TabIndex = 138;
            dgvContracts.CellFormatting += dgvContracts_CellFormatting;
            dgvContracts.DataBindingComplete += dgvContracts_DataBindingComplete;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(554, 315);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 201;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.AllowDrop = true;
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(653, 315);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 64);
            btnRefresh.TabIndex = 200;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblBlockReason
            // 
            lblBlockReason.AutoSize = true;
            lblBlockReason.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBlockReason.ForeColor = Color.Green;
            lblBlockReason.Location = new Point(64, 195);
            lblBlockReason.Margin = new Padding(4, 0, 4, 0);
            lblBlockReason.Name = "lblBlockReason";
            lblBlockReason.Size = new Size(70, 20);
            lblBlockReason.TabIndex = 205;
            lblBlockReason.Text = "اسم المبنى";
            // 
            // lblIsActive
            // 
            lblIsActive.AutoSize = true;
            lblIsActive.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIsActive.ForeColor = Color.Green;
            lblIsActive.Location = new Point(64, 105);
            lblIsActive.Margin = new Padding(4, 0, 4, 0);
            lblIsActive.Name = "lblIsActive";
            lblIsActive.Size = new Size(70, 20);
            lblIsActive.TabIndex = 204;
            lblIsActive.Text = "اسم المبنى";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(266, 195);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(80, 20);
            label9.TabIndex = 203;
            label9.Text = "سبب الحجب";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(267, 105);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(79, 20);
            label10.TabIndex = 202;
            label10.Text = "حالة النشاط";
            // 
            // lblbathroomsCount
            // 
            lblbathroomsCount.AutoSize = true;
            lblbathroomsCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblbathroomsCount.ForeColor = Color.Green;
            lblbathroomsCount.Location = new Point(402, 150);
            lblbathroomsCount.Margin = new Padding(4, 0, 4, 0);
            lblbathroomsCount.Name = "lblbathroomsCount";
            lblbathroomsCount.Size = new Size(70, 20);
            lblbathroomsCount.TabIndex = 209;
            lblbathroomsCount.Text = "اسم المبنى";
            // 
            // lblRoomsCount
            // 
            lblRoomsCount.AutoSize = true;
            lblRoomsCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoomsCount.ForeColor = Color.Green;
            lblRoomsCount.Location = new Point(402, 195);
            lblRoomsCount.Margin = new Padding(4, 0, 4, 0);
            lblRoomsCount.Name = "lblRoomsCount";
            lblRoomsCount.Size = new Size(70, 20);
            lblRoomsCount.TabIndex = 208;
            lblRoomsCount.Text = "اسم المبنى";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(579, 150);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(87, 20);
            label13.TabIndex = 207;
            label13.Text = "عدد الحمامات";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(592, 195);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(74, 20);
            label14.TabIndex = 206;
            label14.Text = "عدد الغرف";
            // 
            // llBuilding
            // 
            llBuilding.AutoSize = true;
            llBuilding.Font = new Font("Microsoft Sans Serif", 12F);
            llBuilding.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llBuilding.Location = new Point(609, 42);
            llBuilding.Margin = new Padding(4, 0, 4, 0);
            llBuilding.Name = "llBuilding";
            llBuilding.Size = new Size(81, 20);
            llBuilding.TabIndex = 210;
            llBuilding.TabStop = true;
            llBuilding.Text = "تفاصيل المبنى";
            llBuilding.LinkClicked += llBuilding_LinkClicked;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(120, 749);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 212;
            lblCount.Text = "???";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(28, 749);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 211;
            label1.Text = "الإجمالي";
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblbathroomsCount);
            panel1.Controls.Add(lblRoomsCount);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(lblBlockReason);
            panel1.Controls.Add(lblIsActive);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(lblBlockStatus);
            panel1.Controls.Add(lblFinishingType);
            panel1.Controls.Add(lblConstructionStatus);
            panel1.Controls.Add(lblArea);
            panel1.Controls.Add(lblApartmentNumber);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblBuildingName);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(12, 77);
            panel1.Name = "panel1";
            panel1.Size = new Size(736, 233);
            panel1.TabIndex = 213;
            // 
            // frmApartmentDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 792);
            Controls.Add(panel1);
            Controls.Add(lblCount);
            Controls.Add(label1);
            Controls.Add(llBuilding);
            Controls.Add(btnExportExcel);
            Controls.Add(btnRefresh);
            Controls.Add(panel41);
            Controls.Add(btnClose);
            Controls.Add(lblTitle);
            Name = "frmApartmentDetails";
            Text = "frmApartmentDetails";
            Load += frmApartmentDetails_Load;
            panel41.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvContracts).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnClose;
        private Label label3;
        private Label lblTitle;
        private Label lblBuildingName;
        private Label label2;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label lblBlockStatus;
        private Label lblFinishingType;
        private Label lblConstructionStatus;
        private Label lblArea;
        private Label lblApartmentNumber;
        private Panel panel41;
        private DataGridView dgvContracts;
        private Button btnExportExcel;
        private Button btnRefresh;
        private Label lblBlockReason;
        private Label lblIsActive;
        private Label label9;
        private Label label10;
        private Label lblbathroomsCount;
        private Label lblRoomsCount;
        private Label label13;
        private Label label14;
        private LinkLabel llBuilding;
        private Label lblCount;
        private Label label1;
        private Panel panel1;
    }
}