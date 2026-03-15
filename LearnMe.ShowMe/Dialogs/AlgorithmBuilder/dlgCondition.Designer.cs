namespace LearnMe.Dialogs.AlgorithmBuilder
{
    partial class dlgCondition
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
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbLogicalOperator = new System.Windows.Forms.ComboBox();
            this.ccopLeftOperand = new LearnMe.Custom_Controls.AlgorithmBuilder.ccOperand();
            this.ccopRightOperand = new LearnMe.Custom_Controls.AlgorithmBuilder.ccOperand();
            this.SuspendLayout();
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(79, 12);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(709, 20);
            this.txtDescription.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Description:";
            // 
            // cmbLogicalOperator
            // 
            this.cmbLogicalOperator.FormattingEnabled = true;
            this.cmbLogicalOperator.Location = new System.Drawing.Point(318, 94);
            this.cmbLogicalOperator.Name = "cmbLogicalOperator";
            this.cmbLogicalOperator.Size = new System.Drawing.Size(121, 21);
            this.cmbLogicalOperator.TabIndex = 9;
            // 
            // ccopLeftOperand
            // 
            this.ccopLeftOperand.Location = new System.Drawing.Point(61, 49);
            this.ccopLeftOperand.Name = "ccopLeftOperand";
            this.ccopLeftOperand.Size = new System.Drawing.Size(709, 39);
            this.ccopLeftOperand.TabIndex = 10;
            // 
            // ccopRightOperand
            // 
            this.ccopRightOperand.Location = new System.Drawing.Point(61, 121);
            this.ccopRightOperand.Name = "ccopRightOperand";
            this.ccopRightOperand.Size = new System.Drawing.Size(709, 39);
            this.ccopRightOperand.TabIndex = 11;
            // 
            // dlgCondition
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(803, 184);
            this.Controls.Add(this.ccopRightOperand);
            this.Controls.Add(this.ccopLeftOperand);
            this.Controls.Add(this.cmbLogicalOperator);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.label1);
            this.Name = "dlgCondition";
            this.Text = "Condition";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbLogicalOperator;
        private Custom_Controls.AlgorithmBuilder.ccOperand ccopLeftOperand;
        private Custom_Controls.AlgorithmBuilder.ccOperand ccopRightOperand;
    }
}