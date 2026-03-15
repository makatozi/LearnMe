namespace LearnMe.User_Controls
{
    partial class ucFunction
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
            this.pnlAlgorithm = new System.Windows.Forms.Panel();
            this.ccalAlgorithm = new LearnMe.Custom_Controls.AlgorithmBuilder.ccAlgorithm();
            this.cmbFunction = new System.Windows.Forms.ComboBox();
            this.cmdSave = new System.Windows.Forms.Button();
            this.cmdNew = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblErrorMessage = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbReturnType = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtReturnOperand = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmdAddParameter = new System.Windows.Forms.Button();
            this.txtParamterName = new System.Windows.Forms.TextBox();
            this.cmdRemoveParameter = new System.Windows.Forms.Button();
            this.cmbParameters = new System.Windows.Forms.ComboBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTestResults = new System.Windows.Forms.Label();
            this.cmdTestAlgorithm = new System.Windows.Forms.Button();
            this.pnlAlgorithm.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlAlgorithm
            // 
            this.pnlAlgorithm.Controls.Add(this.ccalAlgorithm);
            this.pnlAlgorithm.Location = new System.Drawing.Point(3, 211);
            this.pnlAlgorithm.Name = "pnlAlgorithm";
            this.pnlAlgorithm.Size = new System.Drawing.Size(364, 112);
            this.pnlAlgorithm.TabIndex = 6;
            // 
            // ccalAlgorithm
            // 
            this.ccalAlgorithm.BackColor = System.Drawing.SystemColors.Control;
            this.ccalAlgorithm.Location = new System.Drawing.Point(3, 3);
            this.ccalAlgorithm.Name = "ccalAlgorithm";
            this.ccalAlgorithm.Size = new System.Drawing.Size(187, 33);
            this.ccalAlgorithm.TabIndex = 0;
            // 
            // cmbFunction
            // 
            this.cmbFunction.FormattingEnabled = true;
            this.cmbFunction.Location = new System.Drawing.Point(3, 8);
            this.cmbFunction.Name = "cmbFunction";
            this.cmbFunction.Size = new System.Drawing.Size(651, 21);
            this.cmbFunction.TabIndex = 4;
            this.cmbFunction.SelectionChangeCommitted += new System.EventHandler(this.CmbFunction_SelectionChangeCommitted);
            // 
            // cmdSave
            // 
            this.cmdSave.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.save_icon;
            this.cmdSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdSave.Location = new System.Drawing.Point(596, 369);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(58, 60);
            this.cmdSave.TabIndex = 7;
            this.cmdSave.UseVisualStyleBackColor = true;
            this.cmdSave.Click += new System.EventHandler(this.CmdSave_Click);
            // 
            // cmdNew
            // 
            this.cmdNew.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.new_icon;
            this.cmdNew.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdNew.Location = new System.Drawing.Point(660, 4);
            this.cmdNew.Name = "cmdNew";
            this.cmdNew.Size = new System.Drawing.Size(29, 29);
            this.cmdNew.TabIndex = 5;
            this.cmdNew.UseVisualStyleBackColor = true;
            this.cmdNew.Click += new System.EventHandler(this.CmdNew_Click);
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.lblErrorMessage);
            this.panel1.Controls.Add(this.lblMessage);
            this.panel1.Location = new System.Drawing.Point(3, 369);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(587, 60);
            this.panel1.TabIndex = 30;
            // 
            // lblErrorMessage
            // 
            this.lblErrorMessage.AutoSize = true;
            this.lblErrorMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblErrorMessage.ForeColor = System.Drawing.Color.Red;
            this.lblErrorMessage.Location = new System.Drawing.Point(9, 1);
            this.lblErrorMessage.Name = "lblErrorMessage";
            this.lblErrorMessage.Size = new System.Drawing.Size(139, 20);
            this.lblErrorMessage.TabIndex = 28;
            this.lblErrorMessage.Text = "lblErrorMessage";
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.ForeColor = System.Drawing.Color.Blue;
            this.lblMessage.Location = new System.Drawing.Point(6, 1);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(99, 20);
            this.lblMessage.TabIndex = 27;
            this.lblMessage.Text = "lblMessage";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(87, 36);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(567, 20);
            this.txtName.TabIndex = 31;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 13);
            this.label1.TabIndex = 32;
            this.label1.Text = "Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 13);
            this.label2.TabIndex = 33;
            this.label2.Text = "Return Type:";
            // 
            // cmbReturnType
            // 
            this.cmbReturnType.FormattingEnabled = true;
            this.cmbReturnType.Location = new System.Drawing.Point(87, 69);
            this.cmbReturnType.Name = "cmbReturnType";
            this.cmbReturnType.Size = new System.Drawing.Size(567, 21);
            this.cmbReturnType.TabIndex = 34;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 336);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(125, 13);
            this.label3.TabIndex = 35;
            this.label3.Text = "Return Value (Operand) :";
            // 
            // txtReturnOperand
            // 
            this.txtReturnOperand.Location = new System.Drawing.Point(134, 333);
            this.txtReturnOperand.Name = "txtReturnOperand";
            this.txtReturnOperand.Size = new System.Drawing.Size(520, 20);
            this.txtReturnOperand.TabIndex = 36;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmdAddParameter);
            this.groupBox1.Controls.Add(this.txtParamterName);
            this.groupBox1.Controls.Add(this.cmdRemoveParameter);
            this.groupBox1.Controls.Add(this.cmbParameters);
            this.groupBox1.Location = new System.Drawing.Point(3, 108);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(651, 97);
            this.groupBox1.TabIndex = 37;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Paramters";
            // 
            // cmdAddParameter
            // 
            this.cmdAddParameter.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.new_icon;
            this.cmdAddParameter.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdAddParameter.Location = new System.Drawing.Point(585, 56);
            this.cmdAddParameter.Name = "cmdAddParameter";
            this.cmdAddParameter.Size = new System.Drawing.Size(30, 30);
            this.cmdAddParameter.TabIndex = 40;
            this.cmdAddParameter.UseVisualStyleBackColor = true;
            this.cmdAddParameter.Click += new System.EventHandler(this.CmdAddParameter_Click);
            // 
            // txtParamterName
            // 
            this.txtParamterName.Location = new System.Drawing.Point(7, 61);
            this.txtParamterName.Name = "txtParamterName";
            this.txtParamterName.Size = new System.Drawing.Size(572, 20);
            this.txtParamterName.TabIndex = 39;
            // 
            // cmdRemoveParameter
            // 
            this.cmdRemoveParameter.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.delete_icon2;
            this.cmdRemoveParameter.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdRemoveParameter.Location = new System.Drawing.Point(585, 13);
            this.cmdRemoveParameter.Name = "cmdRemoveParameter";
            this.cmdRemoveParameter.Size = new System.Drawing.Size(30, 30);
            this.cmdRemoveParameter.TabIndex = 38;
            this.cmdRemoveParameter.UseVisualStyleBackColor = true;
            this.cmdRemoveParameter.Click += new System.EventHandler(this.CmdRemoveParameter_Click);
            // 
            // cmbParameters
            // 
            this.cmbParameters.FormattingEnabled = true;
            this.cmbParameters.Location = new System.Drawing.Point(6, 19);
            this.cmbParameters.Name = "cmbParameters";
            this.cmbParameters.Size = new System.Drawing.Size(573, 21);
            this.cmbParameters.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblTestResults);
            this.panel2.Controls.Add(this.cmdTestAlgorithm);
            this.panel2.Location = new System.Drawing.Point(374, 211);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(280, 112);
            this.panel2.TabIndex = 38;
            // 
            // lblTestResults
            // 
            this.lblTestResults.AutoSize = true;
            this.lblTestResults.Location = new System.Drawing.Point(3, 27);
            this.lblTestResults.Name = "lblTestResults";
            this.lblTestResults.Size = new System.Drawing.Size(73, 13);
            this.lblTestResults.TabIndex = 11;
            this.lblTestResults.Text = "lblTestResults";
            // 
            // cmdTestAlgorithm
            // 
            this.cmdTestAlgorithm.Location = new System.Drawing.Point(1, 1);
            this.cmdTestAlgorithm.Name = "cmdTestAlgorithm";
            this.cmdTestAlgorithm.Size = new System.Drawing.Size(21, 23);
            this.cmdTestAlgorithm.TabIndex = 10;
            this.cmdTestAlgorithm.Text = "T";
            this.cmdTestAlgorithm.UseVisualStyleBackColor = true;
            this.cmdTestAlgorithm.Click += new System.EventHandler(this.CmdTestAlgorithm_Click);
            // 
            // ucFunction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtReturnOperand);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbReturnType);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.pnlAlgorithm);
            this.Controls.Add(this.cmdNew);
            this.Controls.Add(this.cmbFunction);
            this.Name = "ucFunction";
            this.Size = new System.Drawing.Size(689, 436);
            this.pnlAlgorithm.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button cmdSave;
        private System.Windows.Forms.Panel pnlAlgorithm;
        private System.Windows.Forms.Button cmdNew;
        private System.Windows.Forms.ComboBox cmbFunction;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblErrorMessage;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbReturnType;
        private Custom_Controls.AlgorithmBuilder.ccAlgorithm ccalAlgorithm;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtReturnOperand;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbParameters;
        private System.Windows.Forms.Button cmdAddParameter;
        private System.Windows.Forms.TextBox txtParamterName;
        private System.Windows.Forms.Button cmdRemoveParameter;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblTestResults;
        private System.Windows.Forms.Button cmdTestAlgorithm;
    }
}
