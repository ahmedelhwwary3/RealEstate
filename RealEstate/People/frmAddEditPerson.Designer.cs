namespace RealEstate.People
{
    partial class frmAddEditPerson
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
            errorProvider1 = new ErrorProvider(components);
            txtPhone = new TextBox();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            btnClose = new Button();
            btnSave = new Button();
            lblTitle = new Label();
            label5 = new Label();
            label4 = new Label();
            pictureBox3 = new PictureBox();
            chkIsActive = new CheckBox();
            txtFullName = new TextBox();
            label3 = new Label();
            pictureBox2 = new PictureBox();
            txtAlternatePhone = new TextBox();
            txtNotes = new TextBox();
            txtAddress = new TextBox();
            label2 = new Label();
            pictureBox4 = new PictureBox();
            txtNationalId = new TextBox();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(58, 210);
            txtPhone.Margin = new Padding(4, 3, 4, 3);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(301, 23);
            txtPhone.TabIndex = 1;
            txtPhone.Validating += txtPhone_Validating;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(458, 211);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 81;
            label1.Text = "الهاتف";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Id;
            pictureBox1.Location = new Point(367, 152);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(32, 32);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 82;
            pictureBox1.TabStop = false;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(147, 541);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 6;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(328, 541);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(161, 48);
            btnSave.TabIndex = 5;
            btnSave.Text = "حفظ";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(147, 20);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(263, 37);
            lblTitle.TabIndex = 80;
            lblTitle.Tag = "MainTitle";
            lblTitle.Text = "إضافة و تعديل شخص";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(455, 402);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(62, 20);
            label5.TabIndex = 77;
            label5.Text = "ملاحظات";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(419, 264);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(88, 20);
            label4.TabIndex = 76;
            label4.Text = "الهاتف البديل";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.phone2;
            pictureBox3.Location = new Point(366, 258);
            pictureBox3.Margin = new Padding(4, 3, 4, 3);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(32, 32);
            pictureBox3.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox3.TabIndex = 78;
            pictureBox3.TabStop = false;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Location = new Point(360, 403);
            chkIsActive.Margin = new Padding(4, 3, 4, 3);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(50, 19);
            chkIsActive.TabIndex = 4;
            chkIsActive.Text = "نشط";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(58, 157);
            txtFullName.Margin = new Padding(4, 3, 4, 3);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(301, 23);
            txtFullName.TabIndex = 0;
            txtFullName.Validating += txtFullName_Validating;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(421, 158);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(86, 20);
            label3.TabIndex = 72;
            label3.Text = "الاسم بالكامل";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.phone;
            pictureBox2.Location = new Point(366, 205);
            pictureBox2.Margin = new Padding(4, 3, 4, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(32, 32);
            pictureBox2.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox2.TabIndex = 73;
            pictureBox2.TabStop = false;
            // 
            // txtAlternatePhone
            // 
            txtAlternatePhone.Location = new Point(57, 263);
            txtAlternatePhone.Margin = new Padding(4, 3, 4, 3);
            txtAlternatePhone.Name = "txtAlternatePhone";
            txtAlternatePhone.Size = new Size(301, 23);
            txtAlternatePhone.TabIndex = 2;
            txtAlternatePhone.Validating += txtAlternatePhone_Validating;
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(58, 431);
            txtNotes.Margin = new Padding(4, 3, 4, 3);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(449, 97);
            txtNotes.TabIndex = 3;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(58, 338);
            txtAddress.Margin = new Padding(4, 3, 4, 3);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(449, 55);
            txtAddress.TabIndex = 83;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(455, 315);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 85;
            label2.Text = "العنوان";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.Id;
            pictureBox4.Location = new Point(367, 99);
            pictureBox4.Margin = new Padding(4, 3, 4, 3);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(32, 32);
            pictureBox4.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox4.TabIndex = 88;
            pictureBox4.TabStop = false;
            // 
            // txtNationalId
            // 
            txtNationalId.Location = new Point(58, 104);
            txtNationalId.Margin = new Padding(4, 3, 4, 3);
            txtNationalId.Name = "txtNationalId";
            txtNationalId.Size = new Size(301, 23);
            txtNationalId.TabIndex = 86;
            txtNationalId.Validating += txtNationalId_Validating;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(421, 105);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(82, 20);
            label6.TabIndex = 87;
            label6.Text = "الرقم القومي";
            // 
            // frmAddEditPerson
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(551, 596);
            Controls.Add(pictureBox4);
            Controls.Add(txtNationalId);
            Controls.Add(label6);
            Controls.Add(txtAddress);
            Controls.Add(label2);
            Controls.Add(txtNotes);
            Controls.Add(txtAlternatePhone);
            Controls.Add(txtPhone);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(btnClose);
            Controls.Add(btnSave);
            Controls.Add(lblTitle);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(pictureBox3);
            Controls.Add(chkIsActive);
            Controls.Add(txtFullName);
            Controls.Add(label3);
            Controls.Add(pictureBox2);
            Name = "frmAddEditPerson";
            Text = "frmAddEditPerson";
            Load += frmAddEditPerson_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ErrorProvider errorProvider1;
        private TextBox txtPhone;
        private Label label1;
        private PictureBox pictureBox1;
        private Button btnClose;
        private Button btnSave;
        private Label lblTitle;
        private Label label5;
        private Label label4;
        private PictureBox pictureBox3;
        private CheckBox chkIsActive;
        private TextBox txtFullName;
        private Label label3;
        private PictureBox pictureBox2;
        private TextBox txtNotes;
        private TextBox txtAlternatePhone;
        private TextBox txtAddress;
        private Label label2;
        private PictureBox pictureBox4;
        private TextBox txtNationalId;
        private Label label6;
    }
}