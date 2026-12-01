namespace RealEstate.Expenses
{
    partial class frmAddEditExpense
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
            cbBuildings = new ComboBox();
            btnClose = new Button();
            label3 = new Label();
            cbCategories = new ComboBox();
            dtpExpenseDate = new DateTimePicker();
            label4 = new Label();
            nudAmount = new NumericUpDown();
            label5 = new Label();
            txtDescription = new TextBox();
            label6 = new Label();
            btnSave = new Button();
            errorProvider1 = new ErrorProvider(components);
            label2 = new Label();
            cbApartments = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)nudAmount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.White;
            lblTitle.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(99, 9);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(313, 39);
            lblTitle.TabIndex = 33;
            lblTitle.Tag = "MainTitle";
            lblTitle.Text = "إضافة و تعديل مصروف";
            // 
            // label1
            // 
            label1.AllowDrop = true;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(418, 100);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 32;
            label1.Text = "العمارة";
            // 
            // cbBuildings
            // 
            cbBuildings.AllowDrop = true;
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "None", "User ID", "Person ID", "User Name", "Is Active", "Full Name", "Permissions" });
            cbBuildings.Location = new Point(67, 97);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbBuildings";
            cbBuildings.Size = new Size(286, 23);
            cbBuildings.TabIndex = 0;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(80, 533);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 7;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // label3
            // 
            label3.AllowDrop = true;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(407, 210);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 142;
            label3.Text = "التصنيف";
            // 
            // cbCategories
            // 
            cbCategories.AllowDrop = true;
            cbCategories.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategories.FormattingEnabled = true;
            cbCategories.Items.AddRange(new object[] { "None", "User ID", "Person ID", "User Name", "Is Active", "Full Name", "Permissions" });
            cbCategories.Location = new Point(67, 207);
            cbCategories.Margin = new Padding(4, 3, 4, 3);
            cbCategories.Name = "cbCategories";
            cbCategories.Size = new Size(286, 23);
            cbCategories.TabIndex = 2;
            // 
            // dtpExpenseDate
            // 
            dtpExpenseDate.Location = new Point(67, 262);
            dtpExpenseDate.Name = "dtpExpenseDate";
            dtpExpenseDate.Size = new Size(286, 23);
            dtpExpenseDate.TabIndex = 3;
            // 
            // label4
            // 
            label4.AllowDrop = true;
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(417, 265);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(52, 20);
            label4.TabIndex = 144;
            label4.Text = "التاريخ";
            // 
            // nudAmount
            // 
            nudAmount.Location = new Point(67, 317);
            nudAmount.Name = "nudAmount";
            nudAmount.Size = new Size(286, 23);
            nudAmount.TabIndex = 4;
            nudAmount.Validating += nudAmount_Validating;
            // 
            // label5
            // 
            label5.AllowDrop = true;
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(428, 320);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(41, 20);
            label5.TabIndex = 146;
            label5.Text = "المبلغ";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(24, 393);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(445, 126);
            txtDescription.TabIndex = 5;
            // 
            // label6
            // 
            label6.AllowDrop = true;
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(427, 361);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(42, 20);
            label6.TabIndex = 148;
            label6.Text = "البيان";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(273, 533);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(161, 48);
            btnSave.TabIndex = 6;
            btnSave.Text = "حفظ";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label2
            // 
            label2.AllowDrop = true;
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(361, 155);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(108, 20);
            label2.TabIndex = 151;
            label2.Text = "الشقة (اختياري)";
            // 
            // cbApartments
            // 
            cbApartments.AllowDrop = true;
            cbApartments.DropDownStyle = ComboBoxStyle.DropDownList;
            cbApartments.FormattingEnabled = true;
            cbApartments.Items.AddRange(new object[] { "None", "User ID", "Person ID", "User Name", "Is Active", "Full Name", "Permissions" });
            cbApartments.Location = new Point(67, 152);
            cbApartments.Margin = new Padding(4, 3, 4, 3);
            cbApartments.Name = "cbApartments";
            cbApartments.Size = new Size(286, 23);
            cbApartments.TabIndex = 1;
            // 
            // frmAddEditExpense
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(491, 592);
            Controls.Add(label2);
            Controls.Add(cbApartments);
            Controls.Add(btnSave);
            Controls.Add(label6);
            Controls.Add(txtDescription);
            Controls.Add(label5);
            Controls.Add(nudAmount);
            Controls.Add(label4);
            Controls.Add(dtpExpenseDate);
            Controls.Add(label3);
            Controls.Add(cbCategories);
            Controls.Add(btnClose);
            Controls.Add(lblTitle);
            Controls.Add(label1);
            Controls.Add(cbBuildings);
            Name = "frmAddEditExpense";
            Text = "frmAddEditExpense";
            Load += frmAddEditExpense_Load;
            ((System.ComponentModel.ISupportInitialize)nudAmount).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label label1;
        private ComboBox cbBuildings;
        private Button btnClose;
        private Label label3;
        private ComboBox cbCategories;
        private DateTimePicker dtpExpenseDate;
        private Label label4;
        private NumericUpDown nudAmount;
        private Label label5;
        private TextBox txtDescription;
        private Label label6;
        private Button btnSave;
        private ErrorProvider errorProvider1;
        private Label label2;
        private ComboBox cbApartments;
    }
}