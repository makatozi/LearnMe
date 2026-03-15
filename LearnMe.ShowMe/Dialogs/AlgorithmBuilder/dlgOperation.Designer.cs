namespace LearnMe.Dialogs
{
    partial class dlgOperation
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
            this.ccopRightOperand = new LearnMe.Custom_Controls.AlgorithmBuilder.ccOperand();
            this.ccopLeftOperand = new LearnMe.Custom_Controls.AlgorithmBuilder.ccOperand();
            this.cmbFunctionalOperator = new System.Windows.Forms.ComboBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlStandardOperation = new System.Windows.Forms.Panel();
            this.pnlAlgorithm = new System.Windows.Forms.Panel();
            this.ccalAlgorithm = new LearnMe.Custom_Controls.AlgorithmBuilder.ccAlgorithm();
            this.rdbStandard = new System.Windows.Forms.RadioButton();
            this.rdbAlgorithm = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pnlStandardOperation.SuspendLayout();
            this.pnlAlgorithm.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ccopRightOperand
            // 
            this.ccopRightOperand.Location = new System.Drawing.Point(12, 75);
            this.ccopRightOperand.Name = "ccopRightOperand";
            this.ccopRightOperand.Size = new System.Drawing.Size(709, 39);
            this.ccopRightOperand.TabIndex = 15;
            // 
            // ccopLeftOperand
            // 
            this.ccopLeftOperand.Location = new System.Drawing.Point(12, 3);
            this.ccopLeftOperand.Name = "ccopLeftOperand";
            this.ccopLeftOperand.Size = new System.Drawing.Size(709, 39);
            this.ccopLeftOperand.TabIndex = 14;
            // 
            // cmbFunctionalOperator
            // 
            this.cmbFunctionalOperator.FormattingEnabled = true;
            this.cmbFunctionalOperator.Location = new System.Drawing.Point(269, 48);
            this.cmbFunctionalOperator.Name = "cmbFunctionalOperator";
            this.cmbFunctionalOperator.Size = new System.Drawing.Size(121, 21);
            this.cmbFunctionalOperator.TabIndex = 13;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(79, 6);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(709, 20);
            this.txtDescription.TabIndex = 12;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 13);
            this.label1.TabIndex = 16;
            this.label1.Text = "Description:";
            // 
            // pnlStandardOperation
            // 
            this.pnlStandardOperation.Controls.Add(this.ccopLeftOperand);
            this.pnlStandardOperation.Controls.Add(this.cmbFunctionalOperator);
            this.pnlStandardOperation.Controls.Add(this.ccopRightOperand);
            this.pnlStandardOperation.Location = new System.Drawing.Point(16, 90);
            this.pnlStandardOperation.Name = "pnlStandardOperation";
            this.pnlStandardOperation.Size = new System.Drawing.Size(772, 122);
            this.pnlStandardOperation.TabIndex = 17;
            // 
            // pnlAlgorithm
            // 
            this.pnlAlgorithm.Controls.Add(this.ccalAlgorithm);
            this.pnlAlgorithm.Location = new System.Drawing.Point(16, 218);
            this.pnlAlgorithm.Name = "pnlAlgorithm";
            this.pnlAlgorithm.Size = new System.Drawing.Size(772, 232);
            this.pnlAlgorithm.TabIndex = 18;
            // 
            // ccalAlgorithm
            // 
            this.ccalAlgorithm.Location = new System.Drawing.Point(4, 3);
            this.ccalAlgorithm.Name = "ccalAlgorithm";
            this.ccalAlgorithm.Size = new System.Drawing.Size(765, 216);
            this.ccalAlgorithm.TabIndex = 0;
            // 
            // rdbStandard
            // 
            this.rdbStandard.AutoSize = true;
            this.rdbStandard.Location = new System.Drawing.Point(17, 19);
            this.rdbStandard.Name = "rdbStandard";
            this.rdbStandard.Size = new System.Drawing.Size(68, 17);
            this.rdbStandard.TabIndex = 19;
            this.rdbStandard.TabStop = true;
            this.rdbStandard.Text = "Standard";
            this.rdbStandard.UseVisualStyleBackColor = true;
            this.rdbStandard.CheckedChanged += new System.EventHandler(this.RdbStandard_CheckedChanged);
            // 
            // rdbAlgorithm
            // 
            this.rdbAlgorithm.AutoSize = true;
            this.rdbAlgorithm.Location = new System.Drawing.Point(111, 19);
            this.rdbAlgorithm.Name = "rdbAlgorithm";
            this.rdbAlgorithm.Size = new System.Drawing.Size(68, 17);
            this.rdbAlgorithm.TabIndex = 20;
            this.rdbAlgorithm.TabStop = true;
            this.rdbAlgorithm.Text = "Algorithm";
            this.rdbAlgorithm.UseVisualStyleBackColor = true;
            this.rdbAlgorithm.CheckedChanged += new System.EventHandler(this.RdbAlgorithm_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdbStandard);
            this.groupBox1.Controls.Add(this.rdbAlgorithm);
            this.groupBox1.Location = new System.Drawing.Point(16, 40);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(611, 44);
            this.groupBox1.TabIndex = 21;
            this.groupBox1.TabStop = false;
            // 
            // dlgOperation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pnlAlgorithm);
            this.Controls.Add(this.pnlStandardOperation);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtDescription);
            this.Name = "dlgOperation";
            this.Text = "Operation";
            this.pnlStandardOperation.ResumeLayout(false);
            this.pnlAlgorithm.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Custom_Controls.AlgorithmBuilder.ccOperand ccopRightOperand;
        private Custom_Controls.AlgorithmBuilder.ccOperand ccopLeftOperand;
        private System.Windows.Forms.ComboBox cmbFunctionalOperator;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlStandardOperation;
        private System.Windows.Forms.Panel pnlAlgorithm;
        private Custom_Controls.AlgorithmBuilder.ccAlgorithm ccalAlgorithm;
        private System.Windows.Forms.RadioButton rdbStandard;
        private System.Windows.Forms.RadioButton rdbAlgorithm;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}