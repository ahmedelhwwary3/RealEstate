using RealEstate.People;
using RealEstate.People.Controls;

namespace RealEstate.People
{
    partial class frmPersonDetails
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
            ctrlPersonDetails = new ctrlPersonDetails();
            lblTitle = new Label();
            btnClose = new Button();
            SuspendLayout();
            // 
            // ctrlPersonDetails
            // 
            ctrlPersonDetails.Location = new Point(12, 72);
            ctrlPersonDetails.Name = "ctrlPersonDetails";
            ctrlPersonDetails.Size = new Size(882, 332);
            ctrlPersonDetails.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.White;
            lblTitle.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(359, 14);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(200, 39);
            lblTitle.TabIndex = 162;
            lblTitle.Tag = "MainTitle";
            lblTitle.Text = "بيانات الشخص";
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(674, 410);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 163;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // frmPersonDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(906, 464);
            Controls.Add(btnClose);
            Controls.Add(lblTitle);
            Controls.Add(ctrlPersonDetails);
            Name = "frmPersonDetails";
            Text = "frmPersonDetails";
            Load += frmPersonDetails_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ctrlPersonDetails ctrlPersonDetails;
        private Label lblTitle;
        private Button btnClose;
    }
}