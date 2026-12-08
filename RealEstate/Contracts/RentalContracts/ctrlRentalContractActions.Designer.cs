namespace RealEstate.Contracts.RentalContracts
{
    partial class ctrlRentalContractActions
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            errorProvider1 = new ErrorProvider(components);
            btnClose = new Button();
            btnSave = new Button();
            panel1 = new Panel();
            lblApartmentNumber = new Label();
            label11 = new Label();
            lblBuildingName = new Label();
            label9 = new Label();
            lblContractDate = new Label();
            label7 = new Label();
            lblEndDate = new Label();
            label5 = new Label();
            lblStartDate = new Label();
            label1 = new Label();
            lblTitle = new Label();
            pbAction = new PictureBox();
            txtDepositRefundedAmount = new TextBox();
            lblDepositRefundedAmount = new Label();
            lblAction = new Label();
            dtpActionDate = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbAction).BeginInit();
            SuspendLayout();
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(57, 637);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 230;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(276, 637);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(161, 48);
            btnSave.TabIndex = 229;
            btnSave.Text = "حفظ";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblApartmentNumber);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(lblBuildingName);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(lblContractDate);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(lblEndDate);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(lblStartDate);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(24, 293);
            panel1.Name = "panel1";
            panel1.Size = new Size(436, 245);
            panel1.TabIndex = 228;
            // 
            // lblApartmentNumber
            // 
            lblApartmentNumber.AutoSize = true;
            lblApartmentNumber.Location = new Point(32, 199);
            lblApartmentNumber.Name = "lblApartmentNumber";
            lblApartmentNumber.Size = new Size(44, 15);
            lblApartmentNumber.TabIndex = 9;
            lblApartmentNumber.Text = "label10";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(361, 157);
            label11.Name = "label11";
            label11.Size = new Size(39, 15);
            label11.TabIndex = 8;
            label11.Text = "المبنى";
            // 
            // lblBuildingName
            // 
            lblBuildingName.AutoSize = true;
            lblBuildingName.Location = new Point(32, 157);
            lblBuildingName.Name = "lblBuildingName";
            lblBuildingName.Size = new Size(38, 15);
            lblBuildingName.TabIndex = 7;
            lblBuildingName.Text = "label8";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(352, 199);
            label9.Name = "label9";
            label9.Size = new Size(56, 15);
            label9.TabIndex = 6;
            label9.Text = "رقم الشقة";
            // 
            // lblContractDate
            // 
            lblContractDate.AutoSize = true;
            lblContractDate.Location = new Point(32, 115);
            lblContractDate.Name = "lblContractDate";
            lblContractDate.Size = new Size(38, 15);
            lblContractDate.TabIndex = 5;
            lblContractDate.Text = "label6";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(350, 115);
            label7.Name = "label7";
            label7.Size = new Size(60, 15);
            label7.TabIndex = 4;
            label7.Text = "تاريخ العقد";
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.Location = new Point(32, 73);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(38, 15);
            lblEndDate.TabIndex = 3;
            lblEndDate.Text = "label4";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(348, 73);
            label5.Name = "label5";
            label5.Size = new Size(64, 15);
            label5.TabIndex = 2;
            label5.Text = "تاريخ النهاية";
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Location = new Point(32, 31);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(38, 15);
            lblStartDate.TabIndex = 1;
            lblStartDate.Text = "label3";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(348, 31);
            label1.Name = "label1";
            label1.Size = new Size(64, 15);
            label1.TabIndex = 0;
            label1.Text = "تاريخ البداية";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.White;
            lblTitle.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(117, 241);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(273, 39);
            lblTitle.TabIndex = 227;
            lblTitle.Tag = "MainTitle";
            lblTitle.Text = "إجراءات عقد الإيجار";
            // 
            // pbAction
            // 
            pbAction.Image = Properties.Resources.editRent;
            pbAction.Location = new Point(121, 8);
            pbAction.Margin = new Padding(4, 3, 4, 3);
            pbAction.Name = "pbAction";
            pbAction.Size = new Size(265, 226);
            pbAction.SizeMode = PictureBoxSizeMode.Zoom;
            pbAction.TabIndex = 226;
            pbAction.TabStop = false;
            // 
            // txtDepositRefundedAmount
            // 
            txtDepositRefundedAmount.Location = new Point(48, 594);
            txtDepositRefundedAmount.Name = "txtDepositRefundedAmount";
            txtDepositRefundedAmount.Size = new Size(234, 23);
            txtDepositRefundedAmount.TabIndex = 224;
            txtDepositRefundedAmount.Visible = false;
            txtDepositRefundedAmount.Validating += txtDepositRefundedAmount_Validating;
            // 
            // lblDepositRefundedAmount
            // 
            lblDepositRefundedAmount.AllowDrop = true;
            lblDepositRefundedAmount.AutoSize = true;
            lblDepositRefundedAmount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDepositRefundedAmount.Location = new Point(317, 595);
            lblDepositRefundedAmount.Margin = new Padding(4, 0, 4, 0);
            lblDepositRefundedAmount.Name = "lblDepositRefundedAmount";
            lblDepositRefundedAmount.Size = new Size(139, 20);
            lblDepositRefundedAmount.TabIndex = 225;
            lblDepositRefundedAmount.Text = "القيمة المستردة للعميل";
            lblDepositRefundedAmount.Visible = false;
            // 
            // lblAction
            // 
            lblAction.AllowDrop = true;
            lblAction.AutoSize = true;
            lblAction.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAction.Location = new Point(359, 558);
            lblAction.Margin = new Padding(4, 0, 4, 0);
            lblAction.Name = "lblAction";
            lblAction.Size = new Size(55, 20);
            lblAction.TabIndex = 222;
            lblAction.Text = "الإجراء";
            // 
            // dtpActionDate
            // 
            dtpActionDate.Location = new Point(48, 557);
            dtpActionDate.Name = "dtpActionDate";
            dtpActionDate.Size = new Size(234, 23);
            dtpActionDate.TabIndex = 223;
            // 
            // ctrlRentalContractActions
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(btnClose);
            Controls.Add(btnSave);
            Controls.Add(panel1);
            Controls.Add(lblTitle);
            Controls.Add(pbAction);
            Controls.Add(txtDepositRefundedAmount);
            Controls.Add(lblDepositRefundedAmount);
            Controls.Add(lblAction);
            Controls.Add(dtpActionDate);
            Name = "ctrlRentalContractActions";
            Size = new Size(485, 692);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbAction).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label10;
        private Label label12;
        private Label label13;
        private ErrorProvider errorProvider1;
        private Button btnClose;
        private Button btnSave;
        private Panel panel1;
        private Label lblApartmentNumber;
        private Label label11;
        private Label lblBuildingName;
        private Label label9;
        private Label lblContractDate;
        private Label label7;
        private Label lblEndDate;
        private Label label5;
        private Label lblStartDate;
        private Label label1;
        private Label lblTitle;
        private PictureBox pbAction;
        private TextBox txtDepositRefundedAmount;
        private Label lblDepositRefundedAmount;
        private Label lblAction;
        private DateTimePicker dtpActionDate;
    }
}
