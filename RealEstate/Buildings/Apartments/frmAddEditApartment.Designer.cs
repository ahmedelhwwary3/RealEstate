namespace RealEstate.Buildings
{
    partial class frmAddEditApartment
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
            chkIsActive = new CheckBox();
            btnSave = new Button();
            btnClose = new Button();
            label3 = new Label();
            lblTitle = new Label();
            label1 = new Label();
            cbConstructionStatus = new ComboBox();
            errorProvider1 = new ErrorProvider(components);
            cbBuildings = new ComboBox();
            label6 = new Label();
            txtApartmentNumber = new TextBox();
            label7 = new Label();
            cbFinishingType = new ComboBox();
            label4 = new Label();
            label2 = new Label();
            nudFloorNumber = new NumericUpDown();
            label5 = new Label();
            nudRoomsCount = new NumericUpDown();
            label8 = new Label();
            nudBathroomsCount = new NumericUpDown();
            txtNotes = new TextBox();
            txtArea = new TextBox();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFloorNumber).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRoomsCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBathroomsCount).BeginInit();
            SuspendLayout();
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Location = new Point(412, 402);
            chkIsActive.Margin = new Padding(4, 3, 4, 3);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(50, 19);
            chkIsActive.TabIndex = 8;
            chkIsActive.Text = "نشط";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(296, 535);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(161, 48);
            btnSave.TabIndex = 10;
            btnSave.Text = "حفظ";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(103, 535);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 11;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(450, 153);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(44, 20);
            label3.TabIndex = 194;
            label3.Text = "المبنى";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.White;
            lblTitle.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(140, 9);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(251, 39);
            lblTitle.TabIndex = 193;
            lblTitle.Tag = "";
            lblTitle.Text = "إضافة و تعديل شقة";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(411, 201);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(83, 20);
            label1.TabIndex = 192;
            label1.Text = "حالة الإنشاء";
            // 
            // cbConstructionStatus
            // 
            cbConstructionStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbConstructionStatus.FormattingEnabled = true;
            cbConstructionStatus.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbConstructionStatus.Location = new Point(132, 200);
            cbConstructionStatus.Margin = new Padding(4, 3, 4, 3);
            cbConstructionStatus.Name = "cbConstructionStatus";
            cbConstructionStatus.Size = new Size(262, 23);
            cbConstructionStatus.TabIndex = 2;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // cbBuildings
            // 
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbBuildings.Location = new Point(132, 152);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbBuildings";
            cbBuildings.Size = new Size(262, 23);
            cbBuildings.TabIndex = 0;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(427, 105);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(67, 20);
            label6.TabIndex = 207;
            label6.Text = "رقم الشقة";
            // 
            // txtApartmentNumber
            // 
            txtApartmentNumber.Location = new Point(131, 104);
            txtApartmentNumber.Margin = new Padding(4, 3, 4, 3);
            txtApartmentNumber.Name = "txtApartmentNumber";
            txtApartmentNumber.Size = new Size(262, 23);
            txtApartmentNumber.TabIndex = 1;
            txtApartmentNumber.Validating += txtApartmentNumber_Validating;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(223, 356);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(56, 20);
            label7.TabIndex = 209;
            label7.Text = "المساحة";
            // 
            // cbFinishingType
            // 
            cbFinishingType.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFinishingType.FormattingEnabled = true;
            cbFinishingType.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbFinishingType.Location = new Point(132, 248);
            cbFinishingType.Margin = new Padding(4, 3, 4, 3);
            cbFinishingType.Name = "cbFinishingType";
            cbFinishingType.Size = new Size(262, 23);
            cbFinishingType.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(406, 249);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(88, 20);
            label4.TabIndex = 210;
            label4.Text = "نوع التشطيب";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(428, 356);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 213;
            label2.Text = "رقم الدور";
            // 
            // nudFloorNumber
            // 
            nudFloorNumber.Location = new Point(293, 355);
            nudFloorNumber.Name = "nudFloorNumber";
            nudFloorNumber.Size = new Size(114, 23);
            nudFloorNumber.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(420, 309);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(74, 20);
            label5.TabIndex = 215;
            label5.Text = "عدد الغرف";
            // 
            // nudRoomsCount
            // 
            nudRoomsCount.Location = new Point(293, 308);
            nudRoomsCount.Name = "nudRoomsCount";
            nudRoomsCount.Size = new Size(114, 23);
            nudRoomsCount.TabIndex = 4;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(192, 309);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(87, 20);
            label8.TabIndex = 217;
            label8.Text = "عدد الحمامات";
            // 
            // nudBathroomsCount
            // 
            nudBathroomsCount.Location = new Point(69, 308);
            nudBathroomsCount.Name = "nudBathroomsCount";
            nudBathroomsCount.Size = new Size(114, 23);
            nudBathroomsCount.TabIndex = 5;
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(69, 427);
            txtNotes.Margin = new Padding(4, 3, 4, 3);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(417, 97);
            txtNotes.TabIndex = 9;
            // 
            // txtArea
            // 
            txtArea.Location = new Point(69, 355);
            txtArea.Name = "txtArea";
            txtArea.Size = new Size(112, 23);
            txtArea.TabIndex = 7;
            txtArea.KeyPress += txtArea_KeyPress;
            txtArea.Validating += txtArea_Validating;
            // 
            // frmAddEditApartment
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(534, 592);
            Controls.Add(txtArea);
            Controls.Add(txtNotes);
            Controls.Add(label8);
            Controls.Add(nudBathroomsCount);
            Controls.Add(label5);
            Controls.Add(nudRoomsCount);
            Controls.Add(label2);
            Controls.Add(nudFloorNumber);
            Controls.Add(cbFinishingType);
            Controls.Add(label4);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtApartmentNumber);
            Controls.Add(cbBuildings);
            Controls.Add(chkIsActive);
            Controls.Add(btnSave);
            Controls.Add(btnClose);
            Controls.Add(label3);
            Controls.Add(lblTitle);
            Controls.Add(label1);
            Controls.Add(cbConstructionStatus);
            Name = "frmAddEditApartment";
            Text = "frmAddEditApartment";
            Load += frmAddEditApartment_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudFloorNumber).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRoomsCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBathroomsCount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private CheckBox chkIsActive;
        private Button btnSave;
        private Button btnClose;
        private Label label3;
        private Label lblTitle;
        private Label label1;
        private ComboBox cbConstructionStatus;
        private ErrorProvider errorProvider1;
        private ComboBox cbBuildings;
        private ComboBox cbFinishingType;
        private Label label4;
        private Label label7;
        private Label label6;
        private TextBox txtApartmentNumber;
        private Label label5;
        private NumericUpDown nudRoomsCount;
        private Label label2;
        private NumericUpDown nudFloorNumber;
        private TextBox txtNotes;
        private Label label8;
        private NumericUpDown nudBathroomsCount;
        private TextBox txtArea;
    }
}