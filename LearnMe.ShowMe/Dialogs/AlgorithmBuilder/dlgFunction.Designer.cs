namespace LearnMe.Dialogs.AlgorithmBuilder
{
    partial class dlgFunction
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
            this.ucfuFunction = new LearnMe.User_Controls.ucFunction();
            this.cmdOK = new System.Windows.Forms.Button();
            this.cmdCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ucfuFunction
            // 
            this.ucfuFunction.Location = new System.Drawing.Point(12, 12);
            this.ucfuFunction.Name = "ucfuFunction";
            this.ucfuFunction.Size = new System.Drawing.Size(689, 436);
            this.ucfuFunction.TabIndex = 0;
            // 
            // cmdOK
            // 
            this.cmdOK.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.icnYes;
            this.cmdOK.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdOK.Location = new System.Drawing.Point(587, 454);
            this.cmdOK.Name = "cmdOK";
            this.cmdOK.Size = new System.Drawing.Size(36, 34);
            this.cmdOK.TabIndex = 1;
            this.cmdOK.UseVisualStyleBackColor = true;
            this.cmdOK.Click += new System.EventHandler(this.CmdOK_Click);
            // 
            // cmdCancel
            // 
            this.cmdCancel.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.icnNo;
            this.cmdCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdCancel.Location = new System.Drawing.Point(629, 454);
            this.cmdCancel.Name = "cmdCancel";
            this.cmdCancel.Size = new System.Drawing.Size(36, 34);
            this.cmdCancel.TabIndex = 2;
            this.cmdCancel.UseVisualStyleBackColor = true;
            this.cmdCancel.Click += new System.EventHandler(this.CmdCancel_Click);
            // 
            // dlgFunction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(715, 496);
            this.Controls.Add(this.cmdCancel);
            this.Controls.Add(this.cmdOK);
            this.Controls.Add(this.ucfuFunction);
            this.Name = "dlgFunction";
            this.Text = "Function";
            this.ResumeLayout(false);

        }

        #endregion

        private User_Controls.ucFunction ucfuFunction;
        private System.Windows.Forms.Button cmdOK;
        private System.Windows.Forms.Button cmdCancel;
    }
}