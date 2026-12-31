namespace RealEstate.PurchaseInvoices
{
    partial class frmSelectItems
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
            dgvSelectedItems = new DataGridView();
            dgvAvailableItems = new DataGridView();
            lblTitle = new Label();
            label1 = new Label();
            label2 = new Label();
            btnSave = new Button();
            lblAvailableItemsCount = new Label();
            label3 = new Label();
            lblSelectedItemsCount = new Label();
            label5 = new Label();
            cbCategory = new ComboBox();
            txtFilterValue = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)dgvSelectedItems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAvailableItems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // dgvSelectedItems
            // 
            dgvSelectedItems.AllowUserToAddRows = false;
            dgvSelectedItems.AllowUserToDeleteRows = false;
            dgvSelectedItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSelectedItems.Location = new Point(12, 143);
            dgvSelectedItems.Margin = new Padding(4, 3, 4, 3);
            dgvSelectedItems.Name = "dgvSelectedItems";
            dgvSelectedItems.ReadOnly = true;
            dgvSelectedItems.Size = new Size(459, 475);
            dgvSelectedItems.TabIndex = 23;
            dgvSelectedItems.CellFormatting += dgvSelectedItems_CellFormatting;
            dgvSelectedItems.CellValidating += dgvSelectedItems_CellValidating;
            dgvSelectedItems.CellValueChanged += dgvSelectedItems_CellValueChanged;
            dgvSelectedItems.DataBindingComplete += dgvSelectedItems_DataBindingComplete;
            // 
            // dgvAvailableItems
            // 
            dgvAvailableItems.AllowUserToAddRows = false;
            dgvAvailableItems.AllowUserToDeleteRows = false;
            dgvAvailableItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAvailableItems.Location = new Point(501, 143);
            dgvAvailableItems.Margin = new Padding(4, 3, 4, 3);
            dgvAvailableItems.Name = "dgvAvailableItems";
            dgvAvailableItems.ReadOnly = true;
            dgvAvailableItems.Size = new Size(723, 475);
            dgvAvailableItems.TabIndex = 24;
            dgvAvailableItems.CellFormatting += dgvAvailableItems_CellFormatting;
            dgvAvailableItems.CellValueChanged += dgvAvailableItems_CellValueChanged;
            dgvAvailableItems.CurrentCellDirtyStateChanged += dgvAvailableItems_CurrentCellDirtyStateChanged;
            dgvAvailableItems.DataBindingComplete += dgvAvailableItems_DataBindingComplete;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.White;
            lblTitle.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(544, 29);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(211, 39);
            lblTitle.TabIndex = 166;
            lblTitle.Tag = "MainTitle";
            lblTitle.Text = "اختيار الأصناف";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Microsoft Sans Serif", 26.25F);
            label1.ForeColor = Color.FromArgb(192, 0, 0);
            label1.Location = new Point(1017, 97);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(207, 39);
            label1.TabIndex = 167;
            label1.Tag = " ";
            label1.Text = "الأصناف المتاحة";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(249, 97);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(222, 39);
            label2.TabIndex = 168;
            label2.Tag = " ";
            label2.Text = "الأصناف المختارة";
            // 
            // btnSave
            // 
            btnSave.BackgroundImage = Properties.Resources.Save_32;
            btnSave.BackgroundImageLayout = ImageLayout.Center;
            btnSave.Location = new Point(1151, 12);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(73, 56);
            btnSave.TabIndex = 169;
            btnSave.Text = " ";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // lblAvailableItemsCount
            // 
            lblAvailableItemsCount.AutoSize = true;
            lblAvailableItemsCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAvailableItemsCount.Location = new Point(1165, 632);
            lblAvailableItemsCount.Margin = new Padding(4, 0, 4, 0);
            lblAvailableItemsCount.Name = "lblAvailableItemsCount";
            lblAvailableItemsCount.Size = new Size(36, 20);
            lblAvailableItemsCount.TabIndex = 171;
            lblAvailableItemsCount.Text = "???";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(1078, 632);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 170;
            label3.Text = "الإجمالي";
            // 
            // lblSelectedItemsCount
            // 
            lblSelectedItemsCount.AutoSize = true;
            lblSelectedItemsCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSelectedItemsCount.Location = new Point(416, 632);
            lblSelectedItemsCount.Margin = new Padding(4, 0, 4, 0);
            lblSelectedItemsCount.Name = "lblSelectedItemsCount";
            lblSelectedItemsCount.Size = new Size(36, 20);
            lblSelectedItemsCount.TabIndex = 173;
            lblSelectedItemsCount.Text = "???";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(334, 632);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(58, 20);
            label5.TabIndex = 172;
            label5.Text = "الإجمالي";
            // 
            // cbCategory
            // 
            cbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategory.FormattingEnabled = true;
            cbCategory.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbCategory.Location = new Point(568, 114);
            cbCategory.Margin = new Padding(4, 3, 4, 3);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(199, 23);
            cbCategory.TabIndex = 175;
            cbCategory.SelectedIndexChanged += cbCategory_SelectedIndexChanged;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(787, 114);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.PlaceholderText = "بحث باسم الصنف";
            txtFilterValue.Size = new Size(199, 23);
            txtFilterValue.TabIndex = 174;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmSelectItems
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1237, 665);
            Controls.Add(cbCategory);
            Controls.Add(txtFilterValue);
            Controls.Add(lblSelectedItemsCount);
            Controls.Add(label5);
            Controls.Add(lblAvailableItemsCount);
            Controls.Add(label3);
            Controls.Add(btnSave);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblTitle);
            Controls.Add(dgvAvailableItems);
            Controls.Add(dgvSelectedItems);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmSelectItems";
            Text = "frmEditPurchaseInvoiceItems";
            Load += frmEditPurchaseInvoiceItems_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSelectedItems).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAvailableItems).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvSelectedItems;
        private DataGridView dgvAvailableItems;
        private Label lblTitle;
        private Label label1;
        private Label label2;
        private Button btnSave;
        private Label lblAvailableItemsCount;
        private Label label3;
        private Label lblSelectedItemsCount;
        private Label label5;
        private ComboBox cbCategory;
        private TextBox txtFilterValue;
        private ErrorProvider errorProvider1;
    }
}