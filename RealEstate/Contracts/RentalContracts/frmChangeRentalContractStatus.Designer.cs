namespace RealEstate.Contracts.RentalContracts
{
    partial class frmChangeRentalContractStatus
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
            ctrlRentalContractActions1 = new ctrlRentalContractActions();
            SuspendLayout();
            // 
            // ctrlRentalContractActions1
            // 
            ctrlRentalContractActions1.Action = ctrlRentalContractActions.enAction.Deliver;
            ctrlRentalContractActions1.BackColor = Color.White;
            ctrlRentalContractActions1.Location = new Point(3, 3);
            ctrlRentalContractActions1.Name = "ctrlRentalContractActions1";
            ctrlRentalContractActions1.Size = new Size(481, 724);
            ctrlRentalContractActions1.TabIndex = 0;
            ctrlRentalContractActions1.OnClose += ctrlRentalContractActions1_OnClose;
            // 
            // frmChangeRentalContractStatus
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(487, 720);
            Controls.Add(ctrlRentalContractActions1);
            Name = "frmChangeRentalContractStatus";
            Text = "frmRentalContractActions";
            Load += frmChangeRentalContractStatus_Load;
            ResumeLayout(false);
        }

        #endregion

        private ctrlRentalContractActions ctrlRentalContractActions1;
    }
}