namespace RealEstate.Inventory
{
    partial class frmAddEditItem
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
            txtItemName = new TextBox();
            label2 = new Label();
            cbUnits = new ComboBox();
            btnSave = new Button();
            label5 = new Label();
            label3 = new Label();
            cbCategories = new ComboBox();
            btnClose = new Button();
            lblTitle = new Label();
            chkIsActive = new CheckBox();
            label6 = new Label();
            txtNotes = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // txtItemName
            // 
            txtItemName.Location = new Point(53, 105);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(286, 23);
            txtItemName.TabIndex = 167;
            txtItemName.Validating += txtItemName_Validating;
            // 
            // label2
            // 
            label2.AllowDrop = true;
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(375, 158);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(82, 20);
            label2.TabIndex = 166;
            label2.Text = "وحدة القياس";
            // 
            // cbUnits
            // 
            cbUnits.AllowDrop = true;
            cbUnits.DropDownStyle = ComboBoxStyle.DropDownList;
            cbUnits.FormattingEnabled = true;
            cbUnits.Items.AddRange(new object[] { "Active", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbUnits.Location = new Point(53, 157);
            cbUnits.Margin = new Padding(4, 3, 4, 3);
            cbUnits.Name = "cbUnits";
            cbUnits.Size = new Size(286, 23);
            cbUnits.TabIndex = 154;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(260, 433);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(161, 48);
            btnSave.TabIndex = 158;
            btnSave.Text = "حفظ";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // label5
            // 
            label5.AllowDrop = true;
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(375, 106);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(78, 20);
            label5.TabIndex = 164;
            label5.Text = "اسم الصنف";
            // 
            // label3
            // 
            label3.AllowDrop = true;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(375, 210);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 162;
            label3.Text = "التصنيف";
            // 
            // cbCategories
            // 
            cbCategories.AllowDrop = true;
            cbCategories.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategories.FormattingEnabled = true;
            cbCategories.Items.AddRange(new object[] { "Active", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbCategories.Location = new Point(53, 209);
            cbCategories.Margin = new Padding(4, 3, 4, 3);
            cbCategories.Name = "cbCategories";
            cbCategories.Size = new Size(286, 23);
            cbCategories.TabIndex = 155;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(67, 433);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 159;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.White;
            lblTitle.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(102, 9);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(274, 39);
            lblTitle.TabIndex = 161;
            lblTitle.Tag = "MainTitle";
            lblTitle.Text = "إضافة و تعديل صنف";
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Location = new Point(54, 259);
            chkIsActive.Margin = new Padding(4, 3, 4, 3);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(50, 19);
            chkIsActive.TabIndex = 168;
            chkIsActive.Text = "نشط";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AllowDrop = true;
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(416, 259);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(42, 20);
            label6.TabIndex = 170;
            label6.Text = "البيان";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(13, 291);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(445, 126);
            txtNotes.TabIndex = 169;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmAddEditItem
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(470, 495);
            Controls.Add(label6);
            Controls.Add(txtNotes);
            Controls.Add(chkIsActive);
            Controls.Add(txtItemName);
            Controls.Add(label2);
            Controls.Add(cbUnits);
            Controls.Add(btnSave);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(cbCategories);
            Controls.Add(btnClose);
            Controls.Add(lblTitle);
            Name = "frmAddEditItem";
            Text = "frmAddEditItem";
            Load += frmAddEditItem_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtItemName;
        private Label label2;
        private ComboBox cbUnits;
        private Button btnSave;
        private Label label5;
        private Label label3;
        private ComboBox cbCategories;
        private Button btnClose;
        private Label lblTitle;
        private CheckBox chkIsActive;
        private Label label6;
        private TextBox txtNotes;
        private ErrorProvider errorProvider1;
    }
}