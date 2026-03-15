namespace LearnMe.User_Controls
{
    partial class ucExecutionStepListView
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
            this.pnlStepList = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // pnlStepList
            // 
            this.pnlStepList.AutoScroll = true;
            this.pnlStepList.Location = new System.Drawing.Point(0, 0);
            this.pnlStepList.Name = "pnlStepList";
            this.pnlStepList.Size = new System.Drawing.Size(1165, 668);
            this.pnlStepList.TabIndex = 0;
            // 
            // ucExecutionStepListView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlStepList);
            this.Name = "ucExecutionStepListView";
            this.Size = new System.Drawing.Size(1168, 681);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlStepList;
    }
}
