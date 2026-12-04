namespace RealEstate.People.Controls
{
    partial class ctrlSearchPerson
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
            ctrlPersonDetails1 = new ctrlPersonDetails();
            pnlSearch = new Panel();
            btnSearch = new Button();
            pbSearch = new PictureBox();
            cbSearchFilter = new ComboBox();
            txtSearchText = new TextBox();
            pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbSearch).BeginInit();
            SuspendLayout();
            // 
            // ctrlPersonDetails1
            // 
            ctrlPersonDetails1.Location = new Point(0, 63);
            ctrlPersonDetails1.Name = "ctrlPersonDetails1";
            ctrlPersonDetails1.Size = new Size(921, 341);
            ctrlPersonDetails1.TabIndex = 0;
            // 
            // pnlSearch
            // 
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Controls.Add(pbSearch);
            pnlSearch.Controls.Add(cbSearchFilter);
            pnlSearch.Controls.Add(txtSearchText);
            pnlSearch.ForeColor = SystemColors.ActiveBorder;
            pnlSearch.Location = new Point(0, 0);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(751, 63);
            pnlSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Image = Properties.Resources.search;
            btnSearch.Location = new Point(419, 10);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(43, 43);
            btnSearch.TabIndex = 3;
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // pbSearch
            // 
            pbSearch.Location = new Point(431, 13);
            pbSearch.Name = "pbSearch";
            pbSearch.Size = new Size(0, 0);
            pbSearch.TabIndex = 2;
            pbSearch.TabStop = false;
            // 
            // cbSearchFilter
            // 
            cbSearchFilter.FormattingEnabled = true;
            cbSearchFilter.Location = new Point(487, 20);
            cbSearchFilter.Name = "cbSearchFilter";
            cbSearchFilter.Size = new Size(209, 23);
            cbSearchFilter.TabIndex = 1;
            // 
            // txtSearchText
            // 
            txtSearchText.Location = new Point(91, 20);
            txtSearchText.Name = "txtSearchText";
            txtSearchText.Size = new Size(303, 23);
            txtSearchText.TabIndex = 0;
            txtSearchText.KeyPress += txtSearchText_KeyPress;
            // 
            // ctrlSearchPerson
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(pnlSearch);
            Controls.Add(ctrlPersonDetails1);
            Name = "ctrlSearchPerson";
            Size = new Size(924, 409);
            Load += ctrlSearchPerson_Load;
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbSearch).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ctrlPersonDetails ctrlPersonDetails1;
        private Panel pnlSearch;
        private PictureBox pbSearch;
        private ComboBox cbSearchFilter;
        private TextBox txtSearchText;
        private Button btnSearch;
    }
}
