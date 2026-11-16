namespace RealEstate.Company
{
    partial class frmAddEditCompanyInformation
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
            txtMainPhone = new TextBox();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            btnClose = new Button();
            btnSave = new Button();
            lblTitle = new Label();
            txtAddress = new TextBox();
            txtSubPhone = new TextBox();
            label5 = new Label();
            label4 = new Label();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            txtCompanyName = new TextBox();
            label3 = new Label();
            pictureBox2 = new PictureBox();
            pbLogo = new PictureBox();
            llSetImage = new LinkLabel();
            llRemoveImage = new LinkLabel();
            openFileDialog1 = new OpenFileDialog();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // txtMainPhone
            // 
            txtMainPhone.Location = new Point(258, 407);
            txtMainPhone.Margin = new Padding(4, 3, 4, 3);
            txtMainPhone.Name = "txtMainPhone";
            txtMainPhone.Size = new Size(301, 23);
            txtMainPhone.TabIndex = 80;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(89, 407);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 81;
            label1.Text = "رقم الهاتف";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.phone;
            pictureBox1.Location = new Point(196, 402);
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
            btnClose.Location = new Point(178, 598);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 79;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(359, 598);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(161, 48);
            btnSave.TabIndex = 78;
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
            lblTitle.Location = new Point(208, 11);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(173, 37);
            lblTitle.TabIndex = 75;
            lblTitle.Tag = "MainTitle";
            lblTitle.Text = "بيانات الشركة";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(258, 523);
            txtAddress.Margin = new Padding(4, 3, 4, 3);
            txtAddress.Name = "txtAddress";
            txtAddress.PasswordChar = '*';
            txtAddress.Size = new Size(301, 23);
            txtAddress.TabIndex = 70;
            // 
            // txtSubPhone
            // 
            txtSubPhone.Location = new Point(257, 465);
            txtSubPhone.Margin = new Padding(4, 3, 4, 3);
            txtSubPhone.Name = "txtSubPhone";
            txtSubPhone.PasswordChar = '*';
            txtSubPhone.Size = new Size(301, 23);
            txtSubPhone.TabIndex = 69;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(111, 523);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(52, 20);
            label5.TabIndex = 72;
            label5.Text = "العنوان";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(52, 465);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(111, 20);
            label4.TabIndex = 71;
            label4.Text = "رقم هاتف إضافي";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.address;
            pictureBox4.Location = new Point(195, 514);
            pictureBox4.Margin = new Padding(4, 3, 4, 3);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(32, 32);
            pictureBox4.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox4.TabIndex = 74;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.phone2;
            pictureBox3.Location = new Point(195, 458);
            pictureBox3.Margin = new Padding(4, 3, 4, 3);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(32, 32);
            pictureBox3.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox3.TabIndex = 73;
            pictureBox3.TabStop = false;
            // 
            // txtCompanyName
            // 
            txtCompanyName.Location = new Point(258, 349);
            txtCompanyName.Margin = new Padding(4, 3, 4, 3);
            txtCompanyName.Name = "txtCompanyName";
            txtCompanyName.Size = new Size(301, 23);
            txtCompanyName.TabIndex = 63;
            txtCompanyName.Validating += txtCompanyName_Validating;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(27, 349);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(136, 20);
            label3.TabIndex = 64;
            label3.Text = "اسم الشركة / المقاول";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Id;
            pictureBox2.Location = new Point(196, 346);
            pictureBox2.Margin = new Padding(4, 3, 4, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(32, 32);
            pictureBox2.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox2.TabIndex = 65;
            pictureBox2.TabStop = false;
            // 
            // pbLogo
            // 
            pbLogo.Image = Properties.Resources.logo_placeholer;
            pbLogo.Location = new Point(178, 62);
            pbLogo.Margin = new Padding(4, 3, 4, 3);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(233, 212);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabIndex = 83;
            pbLogo.TabStop = false;
            // 
            // llSetImage
            // 
            llSetImage.AutoSize = true;
            llSetImage.LinkBehavior = LinkBehavior.HoverUnderline;
            llSetImage.Location = new Point(258, 284);
            llSetImage.Margin = new Padding(4, 0, 4, 0);
            llSetImage.Name = "llSetImage";
            llSetImage.Size = new Size(63, 15);
            llSetImage.TabIndex = 84;
            llSetImage.TabStop = true;
            llSetImage.Text = "وضع صورة";
            llSetImage.LinkClicked += llSetImage_LinkClicked;
            // 
            // llRemoveImage
            // 
            llRemoveImage.AutoSize = true;
            llRemoveImage.LinkBehavior = LinkBehavior.HoverUnderline;
            llRemoveImage.Location = new Point(257, 309);
            llRemoveImage.Margin = new Padding(4, 0, 4, 0);
            llRemoveImage.Name = "llRemoveImage";
            llRemoveImage.Size = new Size(65, 15);
            llRemoveImage.TabIndex = 85;
            llRemoveImage.TabStop = true;
            llRemoveImage.Text = "إزالة الصورة";
            llRemoveImage.LinkClicked += llRemoveImage_LinkClicked;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmAddEditCompanyInformation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(597, 658);
            Controls.Add(llSetImage);
            Controls.Add(llRemoveImage);
            Controls.Add(pbLogo);
            Controls.Add(txtMainPhone);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(btnClose);
            Controls.Add(btnSave);
            Controls.Add(lblTitle);
            Controls.Add(txtAddress);
            Controls.Add(txtSubPhone);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(txtCompanyName);
            Controls.Add(label3);
            Controls.Add(pictureBox2);
            Name = "frmAddEditCompanyInformation";
            Text = "frmCompanyInformation";
            Load += frmCompanyInformation_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMainPhone;
        private Label label1;
        private PictureBox pictureBox1;
        private Button btnClose;
        private Button btnSave;
        private Label lblTitle;
        private TextBox txtAddress;
        private TextBox txtSubPhone;
        private Label label5;
        private Label label4;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private TextBox txtCompanyName;
        private Label label3;
        private PictureBox pictureBox2;
        private PictureBox pbLogo;
        private LinkLabel llSetImage;
        private LinkLabel llRemoveImage;
        private OpenFileDialog openFileDialog1;
        private ErrorProvider errorProvider1;
    }
}