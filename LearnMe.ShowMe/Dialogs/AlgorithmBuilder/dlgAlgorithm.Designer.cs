namespace LearnMe.Dialogs.AlgorithmBuilder
{
    partial class dlgAlgorithm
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlTruePath = new System.Windows.Forms.Panel();
            this.ccolTruePathList = new LearnMe.Custom_Controls.AlgorithmBuilder.ccOperationList();
            this.pnlFalsePath = new System.Windows.Forms.Panel();
            this.ccolFalsePathList = new LearnMe.Custom_Controls.AlgorithmBuilder.ccOperationList();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlConditionBlock = new System.Windows.Forms.Panel();
            this.cccoCondition = new LearnMe.Custom_Controls.AlgorithmBuilder.ccCondition();
            this.ccolUnconditionalPathList = new LearnMe.Custom_Controls.AlgorithmBuilder.ccOperationList();
            this.pnlUnconditionalPath = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.pnlCondition = new System.Windows.Forms.Panel();
            this.pnlTruePath.SuspendLayout();
            this.pnlFalsePath.SuspendLayout();
            this.pnlConditionBlock.SuspendLayout();
            this.pnlUnconditionalPath.SuspendLayout();
            this.pnlCondition.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(0, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 13);
            this.label1.TabIndex = 28;
            this.label1.Text = "Description:";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(66, 6);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(709, 20);
            this.txtDescription.TabIndex = 27;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 1);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(11, 9);
            this.label3.TabIndex = 21;
            this.label3.Text = "If:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(24, 9);
            this.label2.TabIndex = 20;
            this.label2.Text = "Then:";
            // 
            // pnlTruePath
            // 
            this.pnlTruePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTruePath.Controls.Add(this.ccolTruePathList);
            this.pnlTruePath.Location = new System.Drawing.Point(6, 64);
            this.pnlTruePath.Name = "pnlTruePath";
            this.pnlTruePath.Size = new System.Drawing.Size(787, 78);
            this.pnlTruePath.TabIndex = 22;
            // 
            // ccolTruePathList
            // 
            this.ccolTruePathList.Location = new System.Drawing.Point(1, 1);
            this.ccolTruePathList.Name = "ccolTruePathList";
            this.ccolTruePathList.Size = new System.Drawing.Size(754, 43);
            this.ccolTruePathList.TabIndex = 0;
            // 
            // pnlFalsePath
            // 
            this.pnlFalsePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFalsePath.Controls.Add(this.ccolFalsePathList);
            this.pnlFalsePath.Location = new System.Drawing.Point(6, 154);
            this.pnlFalsePath.Name = "pnlFalsePath";
            this.pnlFalsePath.Size = new System.Drawing.Size(787, 69);
            this.pnlFalsePath.TabIndex = 24;
            // 
            // ccolFalsePathList
            // 
            this.ccolFalsePathList.Location = new System.Drawing.Point(1, 2);
            this.ccolFalsePathList.Name = "ccolFalsePathList";
            this.ccolFalsePathList.Size = new System.Drawing.Size(699, 50);
            this.ccolFalsePathList.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(4, 145);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(22, 9);
            this.label4.TabIndex = 23;
            this.label4.Text = "Else:";
            // 
            // pnlConditionBlock
            // 
            this.pnlConditionBlock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlConditionBlock.Controls.Add(this.pnlCondition);
            this.pnlConditionBlock.Controls.Add(this.label3);
            this.pnlConditionBlock.Controls.Add(this.pnlFalsePath);
            this.pnlConditionBlock.Controls.Add(this.label2);
            this.pnlConditionBlock.Controls.Add(this.label4);
            this.pnlConditionBlock.Controls.Add(this.pnlTruePath);
            this.pnlConditionBlock.Location = new System.Drawing.Point(12, 32);
            this.pnlConditionBlock.Name = "pnlConditionBlock";
            this.pnlConditionBlock.Size = new System.Drawing.Size(796, 227);
            this.pnlConditionBlock.TabIndex = 29;
            // 
            // cccoCondition
            // 
            this.cccoCondition.Location = new System.Drawing.Point(1, 1);
            this.cccoCondition.Name = "cccoCondition";
            this.cccoCondition.Size = new System.Drawing.Size(755, 28);
            this.cccoCondition.TabIndex = 25;
            // 
            // ccolUnconditionalPathList
            // 
            this.ccolUnconditionalPathList.Location = new System.Drawing.Point(1, 1);
            this.ccolUnconditionalPathList.Name = "ccolUnconditionalPathList";
            this.ccolUnconditionalPathList.Size = new System.Drawing.Size(682, 37);
            this.ccolUnconditionalPathList.TabIndex = 30;
            // 
            // pnlUnconditionalPath
            // 
            this.pnlUnconditionalPath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUnconditionalPath.Controls.Add(this.ccolUnconditionalPathList);
            this.pnlUnconditionalPath.Location = new System.Drawing.Point(12, 284);
            this.pnlUnconditionalPath.Name = "pnlUnconditionalPath";
            this.pnlUnconditionalPath.Size = new System.Drawing.Size(796, 120);
            this.pnlUnconditionalPath.TabIndex = 31;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(9, 273);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 9);
            this.label5.TabIndex = 32;
            this.label5.Text = "Unconditional:";
            // 
            // pnlCondition
            // 
            this.pnlCondition.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCondition.Controls.Add(this.cccoCondition);
            this.pnlCondition.Location = new System.Drawing.Point(6, 10);
            this.pnlCondition.Name = "pnlCondition";
            this.pnlCondition.Size = new System.Drawing.Size(787, 41);
            this.pnlCondition.TabIndex = 25;
            // 
            // dlgAlgorithm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 406);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.pnlUnconditionalPath);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.pnlConditionBlock);
            this.Name = "dlgAlgorithm";
            this.Text = "Algorithm";
            this.pnlTruePath.ResumeLayout(false);
            this.pnlFalsePath.ResumeLayout(false);
            this.pnlConditionBlock.ResumeLayout(false);
            this.pnlConditionBlock.PerformLayout();
            this.pnlUnconditionalPath.ResumeLayout(false);
            this.pnlCondition.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnlTruePath;
        private System.Windows.Forms.Panel pnlFalsePath;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel pnlConditionBlock;
        private Custom_Controls.AlgorithmBuilder.ccOperationList ccolTruePathList;
        private Custom_Controls.AlgorithmBuilder.ccOperationList ccolFalsePathList;
        private Custom_Controls.AlgorithmBuilder.ccOperationList ccolUnconditionalPathList;
        private Custom_Controls.AlgorithmBuilder.ccCondition cccoCondition;
        private System.Windows.Forms.Panel pnlUnconditionalPath;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel pnlCondition;
    }
}