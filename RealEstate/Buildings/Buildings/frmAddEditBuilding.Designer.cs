namespace RealEstate.Buildings
{
    partial class frmAddEditBuilding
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
            lblTitle = new Label();
            label1 = new Label();
            cbConstructionStatus = new ComboBox();
            txtBuildingName = new TextBox();
            label3 = new Label();
            dtpConstructinDate = new DateTimePicker();
            label4 = new Label();
            btnSave = new Button();
            btnClose = new Button();
            chkIsActive = new CheckBox();
            errorProvider1 = new ErrorProvider(components);
            label2 = new Label();
            txtAddress = new TextBox();
            label5 = new Label();
            txtNotes = new TextBox();
            llAddApartment = new LinkLabel();
            label6 = new Label();
            nudFloorsCount = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFloorsCount).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.White;
            lblTitle.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(118, 9);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(261, 39);
            lblTitle.TabIndex = 177;
            lblTitle.Tag = "";
            lblTitle.Text = "إضافة و تعديل مبنى";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(385, 165);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(72, 20);
            label1.TabIndex = 176;
            label1.Text = "حالة البناء";
            // 
            // cbConstructionStatus
            // 
            cbConstructionStatus.FormattingEnabled = true;
            cbConstructionStatus.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbConstructionStatus.Location = new Point(91, 164);
            cbConstructionStatus.Margin = new Padding(4, 3, 4, 3);
            cbConstructionStatus.Name = "cbConstructionStatus";
            cbConstructionStatus.Size = new Size(262, 23);
            cbConstructionStatus.TabIndex = 2;
            // 
            // txtBuildingName
            // 
            txtBuildingName.Location = new Point(93, 110);
            txtBuildingName.Margin = new Padding(4, 3, 4, 3);
            txtBuildingName.Name = "txtBuildingName";
            txtBuildingName.Size = new Size(262, 23);
            txtBuildingName.TabIndex = 1;
            txtBuildingName.Validating += txtBuildingName_Validating;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(385, 111);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 179;
            label3.Text = "اسم المبنى";
            // 
            // dtpConstructinDate
            // 
            dtpConstructinDate.Location = new Point(91, 218);
            dtpConstructinDate.Name = "dtpConstructinDate";
            dtpConstructinDate.Size = new Size(262, 23);
            dtpConstructinDate.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(385, 219);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(91, 20);
            label4.TabIndex = 181;
            label4.Text = "تاريخ الإنشاء";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(280, 557);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(161, 48);
            btnSave.TabIndex = 7;
            btnSave.Text = "حفظ";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(87, 557);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 8;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Location = new Point(76, 424);
            chkIsActive.Margin = new Padding(4, 3, 4, 3);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(50, 19);
            chkIsActive.TabIndex = 5;
            chkIsActive.Text = "نشط";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(395, 303);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 186;
            label2.Text = "العنوان";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(76, 326);
            txtAddress.Margin = new Padding(4, 3, 4, 3);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(371, 68);
            txtAddress.TabIndex = 4;
            txtAddress.Validating += txtAddress_Validating;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(385, 421);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(62, 20);
            label5.TabIndex = 188;
            label5.Text = "ملاحظات";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(76, 444);
            txtNotes.Margin = new Padding(4, 3, 4, 3);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(371, 86);
            txtNotes.TabIndex = 6;
            // 
            // llAddApartment
            // 
            llAddApartment.AutoSize = true;
            llAddApartment.Font = new Font("Microsoft Sans Serif", 12F);
            llAddApartment.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llAddApartment.Location = new Point(372, 74);
            llAddApartment.Margin = new Padding(4, 0, 4, 0);
            llAddApartment.Name = "llAddApartment";
            llAddApartment.Size = new Size(67, 20);
            llAddApartment.TabIndex = 9;
            llAddApartment.TabStop = true;
            llAddApartment.Text = "إضافة شقة";
            llAddApartment.LinkClicked += llAddApartment_LinkClicked;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(385, 261);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(78, 20);
            label6.TabIndex = 215;
            label6.Text = "عدد الأدوار";
            // 
            // nudFloorsCount
            // 
            nudFloorsCount.Location = new Point(239, 260);
            nudFloorsCount.Name = "nudFloorsCount";
            nudFloorsCount.Size = new Size(114, 23);
            nudFloorsCount.TabIndex = 3;
            nudFloorsCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // frmAddEditBuilding
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(511, 612);
            Controls.Add(label6);
            Controls.Add(nudFloorsCount);
            Controls.Add(llAddApartment);
            Controls.Add(label5);
            Controls.Add(txtNotes);
            Controls.Add(label2);
            Controls.Add(txtAddress);
            Controls.Add(chkIsActive);
            Controls.Add(btnSave);
            Controls.Add(btnClose);
            Controls.Add(label4);
            Controls.Add(dtpConstructinDate);
            Controls.Add(label3);
            Controls.Add(lblTitle);
            Controls.Add(label1);
            Controls.Add(cbConstructionStatus);
            Controls.Add(txtBuildingName);
            Name = "frmAddEditBuilding";
            Text = "frmAddEditBuilding";
            Load += frmAddEditBuilding_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudFloorsCount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTitle;
        private Label label1;
        private ComboBox cbConstructionStatus;
        private TextBox txtBuildingName;
        private Label label3;
        private DateTimePicker dtpConstructinDate;
        private Label label4;
        private Button btnSave;
        private Button btnClose;
        private CheckBox chkIsActive;
        private ErrorProvider errorProvider1;
        private Label label2;
        private TextBox txtAddress;
        private Label label5;
        private TextBox txtNotes;
        private LinkLabel llAddApartment;
        private Label label6;
        private NumericUpDown nudFloorsCount;
    }
}