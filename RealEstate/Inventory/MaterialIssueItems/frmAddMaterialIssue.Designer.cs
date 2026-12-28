namespace RealEstate.Inventory
{
    partial class frmAddMaterialIssue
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            label4 = new Label();
            dtpIssueDate = new DateTimePicker();
            label7 = new Label();
            txtNotes = new TextBox();
            label1 = new Label();
            btnAddItem = new Button();
            lblCount = new Label();
            label3 = new Label();
            dgvMaterials = new DataGridView();
            lblTotalAmount = new Label();
            lblTitle = new Label();
            cbBuildings = new ComboBox();
            label22 = new Label();
            cbApartments = new ComboBox();
            label2 = new Label();
            btnSave = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMaterials).BeginInit();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AllowDrop = true;
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(437, 261);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(100, 20);
            label4.TabIndex = 226;
            label4.Text = "إجمالي الصرف";
            // 
            // dtpIssueDate
            // 
            dtpIssueDate.Location = new Point(184, 208);
            dtpIssueDate.Name = "dtpIssueDate";
            dtpIssueDate.Size = new Size(238, 23);
            dtpIssueDate.TabIndex = 224;
            // 
            // label7
            // 
            label7.AllowDrop = true;
            label7.AutoSize = true;
            label7.BackColor = Color.White;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(442, 209);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(95, 20);
            label7.TabIndex = 225;
            label7.Text = "تاريخ الصرف";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(13, 312);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(633, 66);
            txtNotes.TabIndex = 234;
            txtNotes.TextAlign = HorizontalAlignment.Right;
            // 
            // label1
            // 
            label1.AllowDrop = true;
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(584, 288);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(62, 20);
            label1.TabIndex = 235;
            label1.Text = "ملاحظات";
            // 
            // btnAddItem
            // 
            btnAddItem.Location = new Point(485, 399);
            btnAddItem.Margin = new Padding(4, 3, 4, 3);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(161, 48);
            btnAddItem.TabIndex = 239;
            btnAddItem.Text = "إضافة صنف";
            btnAddItem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAddItem.UseVisualStyleBackColor = true;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(157, 818);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 238;
            lblCount.Text = "???";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(65, 818);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 237;
            label3.Text = "الإجمالي";
            // 
            // dgvMaterials
            // 
            dgvMaterials.AllowUserToAddRows = false;
            dgvMaterials.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvMaterials.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvMaterials.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvMaterials.DefaultCellStyle = dataGridViewCellStyle2;
            dgvMaterials.Location = new Point(13, 453);
            dgvMaterials.Margin = new Padding(4, 3, 4, 3);
            dgvMaterials.Name = "dgvMaterials";
            dgvMaterials.ReadOnly = true;
            dgvMaterials.Size = new Size(633, 351);
            dgvMaterials.TabIndex = 236;
            dgvMaterials.CellFormatting += dgvMaterials_CellFormatting;
            dgvMaterials.DataBindingComplete += dgvMaterials_DataBindingComplete;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AllowDrop = true;
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.BackColor = Color.White;
            lblTotalAmount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalAmount.ForeColor = Color.Red;
            lblTotalAmount.Location = new Point(300, 261);
            lblTotalAmount.Margin = new Padding(4, 0, 4, 0);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(19, 20);
            lblTotalAmount.TabIndex = 227;
            lblTotalAmount.Text = "0";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.White;
            lblTitle.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(168, 19);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(327, 39);
            lblTitle.TabIndex = 240;
            lblTitle.Tag = "MainTitle";
            lblTitle.Text = "تسجيل عملية صرف مواد";
            // 
            // cbBuildings
            // 
            cbBuildings.AllowDrop = true;
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "Active", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbBuildings.Location = new Point(143, 104);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbBuildings";
            cbBuildings.Size = new Size(286, 23);
            cbBuildings.TabIndex = 241;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // label22
            // 
            label22.AllowDrop = true;
            label22.AutoSize = true;
            label22.BackColor = Color.White;
            label22.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.Location = new Point(486, 105);
            label22.Margin = new Padding(4, 0, 4, 0);
            label22.Name = "label22";
            label22.Size = new Size(51, 20);
            label22.TabIndex = 243;
            label22.Text = "العمارة";
            // 
            // cbApartments
            // 
            cbApartments.AllowDrop = true;
            cbApartments.DropDownStyle = ComboBoxStyle.DropDownList;
            cbApartments.FormattingEnabled = true;
            cbApartments.Location = new Point(143, 156);
            cbApartments.Margin = new Padding(4, 3, 4, 3);
            cbApartments.Name = "cbApartments";
            cbApartments.Size = new Size(286, 23);
            cbApartments.TabIndex = 242;
            // 
            // label2
            // 
            label2.AllowDrop = true;
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(490, 157);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(42, 20);
            label2.TabIndex = 244;
            label2.Text = "الشقة";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(456, 811);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(161, 48);
            btnSave.TabIndex = 245;
            btnSave.Text = "حفظ";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(263, 811);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 246;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // frmAddMaterialIssue
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(662, 867);
            Controls.Add(btnSave);
            Controls.Add(btnClose);
            Controls.Add(cbBuildings);
            Controls.Add(label22);
            Controls.Add(cbApartments);
            Controls.Add(label2);
            Controls.Add(lblTitle);
            Controls.Add(btnAddItem);
            Controls.Add(lblCount);
            Controls.Add(label3);
            Controls.Add(dgvMaterials);
            Controls.Add(label1);
            Controls.Add(txtNotes);
            Controls.Add(lblTotalAmount);
            Controls.Add(label4);
            Controls.Add(dtpIssueDate);
            Controls.Add(label7);
            Name = "frmAddMaterialIssue";
            Text = "frmAddMaterialIssue";
            Load += frmAddMaterialIssue_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMaterials).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label4;
        private DateTimePicker dtpIssueDate;
        private Label label7;
        private TextBox txtNotes;
        private Label label1;
        private Button btnAddItem;
        private Label lblCount;
        private Label label3;
        private DataGridView dgvMaterials;
        private Label lblTotalAmount;
        private Label lblTitle;
        private ComboBox cbBuildings;
        private Label label22;
        private ComboBox cbApartments;
        private Label label2;
        private Button btnSave;
        private Button btnClose;
    }
}