namespace LearnMe.Dialogs
{
    partial class dlgDiscovery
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
            this.cmdClose = new System.Windows.Forms.Button();
            this.ctvMain = new LearnMe.Custom_Controls.ccCustomTreeView();
            this.pnlTVContainer = new System.Windows.Forms.Panel();
            this.pnlTVContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmdClose
            // 
            this.cmdClose.Location = new System.Drawing.Point(1929, 1124);
            this.cmdClose.Name = "cmdClose";
            this.cmdClose.Size = new System.Drawing.Size(75, 43);
            this.cmdClose.TabIndex = 1;
            this.cmdClose.Text = "Close";
            this.cmdClose.UseVisualStyleBackColor = true;
            this.cmdClose.Click += new System.EventHandler(this.CmdClose_Click);
            // 
            // ctvMain
            // 
            this.ctvMain.Location = new System.Drawing.Point(3, 3);
            this.ctvMain.Name = "ctvMain";
            this.ctvMain.Size = new System.Drawing.Size(463, 318);
            this.ctvMain.TabIndex = 2;
            // 
            // pnlTVContainer
            // 
            this.pnlTVContainer.Controls.Add(this.ctvMain);
            this.pnlTVContainer.Location = new System.Drawing.Point(3, 2);
            this.pnlTVContainer.Name = "pnlTVContainer";
            this.pnlTVContainer.Size = new System.Drawing.Size(2001, 1116);
            this.pnlTVContainer.TabIndex = 3;
            // 
            // dlgDiscovery
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2007, 1169);
            this.Controls.Add(this.pnlTVContainer);
            this.Controls.Add(this.cmdClose);
            this.Name = "dlgDiscovery";
            this.Text = "Element Discovery";
            this.pnlTVContainer.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button cmdClose;
        private Custom_Controls.ccCustomTreeView ctvMain;
        private System.Windows.Forms.Panel pnlTVContainer;
    }
}