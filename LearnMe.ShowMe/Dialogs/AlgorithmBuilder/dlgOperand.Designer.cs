namespace LearnMe.Dialogs.AlgorithmBuilder
{
    partial class dlgOperand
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
            this.grpDataItem = new System.Windows.Forms.GroupBox();
            this.pnlLiteral = new System.Windows.Forms.Panel();
            this.txtLiteral = new System.Windows.Forms.TextBox();
            this.rdbLiteral = new System.Windows.Forms.RadioButton();
            this.pnlPageElement = new System.Windows.Forms.Panel();
            this.txtPageElementTagName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.rdbReferencedItem = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdbFunction = new System.Windows.Forms.RadioButton();
            this.rdbOperation = new System.Windows.Forms.RadioButton();
            this.rdbCondition = new System.Windows.Forms.RadioButton();
            this.rdbDataItem = new System.Windows.Forms.RadioButton();
            this.pnlCondition = new System.Windows.Forms.Panel();
            this.pnlFunction = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvFunctionParameterMapping = new System.Windows.Forms.DataGridView();
            this.lblFunctionReturnTypeDesc = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbFunction = new System.Windows.Forms.ComboBox();
            this.pnlOperation = new System.Windows.Forms.Panel();
            this.ccopOperation = new LearnMe.Custom_Controls.AlgorithmBuilder.ccOperation();
            this.cccoCondition = new LearnMe.Custom_Controls.AlgorithmBuilder.ccCondition();
            this.grpDataItem.SuspendLayout();
            this.pnlLiteral.SuspendLayout();
            this.pnlPageElement.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.pnlCondition.SuspendLayout();
            this.pnlFunction.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFunctionParameterMapping)).BeginInit();
            this.pnlOperation.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpDataItem
            // 
            this.grpDataItem.Controls.Add(this.pnlLiteral);
            this.grpDataItem.Controls.Add(this.rdbLiteral);
            this.grpDataItem.Controls.Add(this.pnlPageElement);
            this.grpDataItem.Controls.Add(this.rdbReferencedItem);
            this.grpDataItem.Location = new System.Drawing.Point(13, 93);
            this.grpDataItem.Name = "grpDataItem";
            this.grpDataItem.Size = new System.Drawing.Size(915, 158);
            this.grpDataItem.TabIndex = 4;
            this.grpDataItem.TabStop = false;
            // 
            // pnlLiteral
            // 
            this.pnlLiteral.Controls.Add(this.txtLiteral);
            this.pnlLiteral.Location = new System.Drawing.Point(118, 81);
            this.pnlLiteral.Name = "pnlLiteral";
            this.pnlLiteral.Size = new System.Drawing.Size(636, 50);
            this.pnlLiteral.TabIndex = 3;
            // 
            // txtLiteral
            // 
            this.txtLiteral.Location = new System.Drawing.Point(6, 3);
            this.txtLiteral.Name = "txtLiteral";
            this.txtLiteral.Size = new System.Drawing.Size(407, 20);
            this.txtLiteral.TabIndex = 0;
            // 
            // rdbLiteral
            // 
            this.rdbLiteral.AutoSize = true;
            this.rdbLiteral.Location = new System.Drawing.Point(8, 84);
            this.rdbLiteral.Name = "rdbLiteral";
            this.rdbLiteral.Size = new System.Drawing.Size(53, 17);
            this.rdbLiteral.TabIndex = 2;
            this.rdbLiteral.TabStop = true;
            this.rdbLiteral.Text = "Literal";
            this.rdbLiteral.UseVisualStyleBackColor = true;
            this.rdbLiteral.CheckedChanged += new System.EventHandler(this.RdbLiteral_CheckedChanged);
            // 
            // pnlPageElement
            // 
            this.pnlPageElement.Controls.Add(this.txtPageElementTagName);
            this.pnlPageElement.Controls.Add(this.label2);
            this.pnlPageElement.Location = new System.Drawing.Point(118, 19);
            this.pnlPageElement.Name = "pnlPageElement";
            this.pnlPageElement.Size = new System.Drawing.Size(636, 56);
            this.pnlPageElement.TabIndex = 1;
            // 
            // txtPageElementTagName
            // 
            this.txtPageElementTagName.Location = new System.Drawing.Point(7, 22);
            this.txtPageElementTagName.Name = "txtPageElementTagName";
            this.txtPageElementTagName.Size = new System.Drawing.Size(406, 20);
            this.txtPageElementTagName.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(307, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "(Tag: Tag[xxx]; Parameter: Param[xxx]; Operand: Operand[xxx] )";
            // 
            // rdbReferencedItem
            // 
            this.rdbReferencedItem.AutoSize = true;
            this.rdbReferencedItem.Location = new System.Drawing.Point(8, 41);
            this.rdbReferencedItem.Name = "rdbReferencedItem";
            this.rdbReferencedItem.Size = new System.Drawing.Size(104, 17);
            this.rdbReferencedItem.TabIndex = 0;
            this.rdbReferencedItem.TabStop = true;
            this.rdbReferencedItem.Text = "Referenced Item";
            this.rdbReferencedItem.UseVisualStyleBackColor = true;
            this.rdbReferencedItem.CheckedChanged += new System.EventHandler(this.RdbPageElement_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Description:";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(79, 11);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(847, 20);
            this.txtDescription.TabIndex = 6;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdbFunction);
            this.groupBox1.Controls.Add(this.rdbOperation);
            this.groupBox1.Controls.Add(this.rdbCondition);
            this.groupBox1.Controls.Add(this.rdbDataItem);
            this.groupBox1.Location = new System.Drawing.Point(12, 39);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(923, 48);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            // 
            // rdbFunction
            // 
            this.rdbFunction.AutoSize = true;
            this.rdbFunction.Location = new System.Drawing.Point(647, 18);
            this.rdbFunction.Name = "rdbFunction";
            this.rdbFunction.Size = new System.Drawing.Size(66, 17);
            this.rdbFunction.TabIndex = 3;
            this.rdbFunction.TabStop = true;
            this.rdbFunction.Text = "Function";
            this.rdbFunction.UseVisualStyleBackColor = true;
            this.rdbFunction.CheckedChanged += new System.EventHandler(this.RdbFunction_CheckedChanged);
            // 
            // rdbOperation
            // 
            this.rdbOperation.AutoSize = true;
            this.rdbOperation.Location = new System.Drawing.Point(528, 18);
            this.rdbOperation.Name = "rdbOperation";
            this.rdbOperation.Size = new System.Drawing.Size(71, 17);
            this.rdbOperation.TabIndex = 2;
            this.rdbOperation.TabStop = true;
            this.rdbOperation.Text = "Operation";
            this.rdbOperation.UseVisualStyleBackColor = true;
            this.rdbOperation.CheckedChanged += new System.EventHandler(this.RdbOperation_CheckedChanged);
            // 
            // rdbCondition
            // 
            this.rdbCondition.AutoSize = true;
            this.rdbCondition.Location = new System.Drawing.Point(389, 18);
            this.rdbCondition.Name = "rdbCondition";
            this.rdbCondition.Size = new System.Drawing.Size(69, 17);
            this.rdbCondition.TabIndex = 1;
            this.rdbCondition.TabStop = true;
            this.rdbCondition.Text = "Condition";
            this.rdbCondition.UseVisualStyleBackColor = true;
            this.rdbCondition.CheckedChanged += new System.EventHandler(this.RdbCondition_CheckedChanged);
            // 
            // rdbDataItem
            // 
            this.rdbDataItem.AutoSize = true;
            this.rdbDataItem.Location = new System.Drawing.Point(223, 18);
            this.rdbDataItem.Name = "rdbDataItem";
            this.rdbDataItem.Size = new System.Drawing.Size(71, 17);
            this.rdbDataItem.TabIndex = 0;
            this.rdbDataItem.TabStop = true;
            this.rdbDataItem.Text = "Data Item";
            this.rdbDataItem.UseVisualStyleBackColor = true;
            this.rdbDataItem.CheckedChanged += new System.EventHandler(this.RdbDataItem_CheckedChanged);
            // 
            // pnlCondition
            // 
            this.pnlCondition.Controls.Add(this.cccoCondition);
            this.pnlCondition.Location = new System.Drawing.Point(13, 93);
            this.pnlCondition.Name = "pnlCondition";
            this.pnlCondition.Size = new System.Drawing.Size(919, 115);
            this.pnlCondition.TabIndex = 8;
            // 
            // pnlFunction
            // 
            this.pnlFunction.Controls.Add(this.groupBox2);
            this.pnlFunction.Controls.Add(this.lblFunctionReturnTypeDesc);
            this.pnlFunction.Controls.Add(this.label4);
            this.pnlFunction.Controls.Add(this.label3);
            this.pnlFunction.Controls.Add(this.cmbFunction);
            this.pnlFunction.Location = new System.Drawing.Point(0, 0);
            this.pnlFunction.Name = "pnlFunction";
            this.pnlFunction.Size = new System.Drawing.Size(919, 282);
            this.pnlFunction.TabIndex = 10;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvFunctionParameterMapping);
            this.groupBox2.Location = new System.Drawing.Point(8, 70);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(902, 199);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Parameters";
            // 
            // dgvFunctionParameterMapping
            // 
            this.dgvFunctionParameterMapping.AllowDrop = true;
            this.dgvFunctionParameterMapping.AllowUserToAddRows = false;
            this.dgvFunctionParameterMapping.AllowUserToDeleteRows = false;
            this.dgvFunctionParameterMapping.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvFunctionParameterMapping.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFunctionParameterMapping.Location = new System.Drawing.Point(0, 19);
            this.dgvFunctionParameterMapping.Name = "dgvFunctionParameterMapping";
            this.dgvFunctionParameterMapping.RowHeadersVisible = false;
            this.dgvFunctionParameterMapping.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFunctionParameterMapping.ShowEditingIcon = false;
            this.dgvFunctionParameterMapping.Size = new System.Drawing.Size(902, 180);
            this.dgvFunctionParameterMapping.TabIndex = 28;
            // 
            // lblFunctionReturnTypeDesc
            // 
            this.lblFunctionReturnTypeDesc.AutoSize = true;
            this.lblFunctionReturnTypeDesc.Location = new System.Drawing.Point(74, 45);
            this.lblFunctionReturnTypeDesc.Name = "lblFunctionReturnTypeDesc";
            this.lblFunctionReturnTypeDesc.Size = new System.Drawing.Size(98, 13);
            this.lblFunctionReturnTypeDesc.TabIndex = 3;
            this.lblFunctionReturnTypeDesc.Text = "lblReturnTypeDesc";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(5, 44);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Return Type:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(23, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "Function:";
            // 
            // cmbFunction
            // 
            this.cmbFunction.FormattingEnabled = true;
            this.cmbFunction.Location = new System.Drawing.Point(76, 14);
            this.cmbFunction.Name = "cmbFunction";
            this.cmbFunction.Size = new System.Drawing.Size(771, 21);
            this.cmbFunction.TabIndex = 0;
            this.cmbFunction.SelectionChangeCommitted += CmbFunction_SelectedIndexChanged;
            // 
            // pnlOperation
            // 
            this.pnlOperation.Controls.Add(this.ccopOperation);
            this.pnlOperation.Location = new System.Drawing.Point(12, 93);
            this.pnlOperation.Name = "pnlOperation";
            this.pnlOperation.Size = new System.Drawing.Size(919, 115);
            this.pnlOperation.TabIndex = 9;
            // 
            // ccopOperation
            // 
            this.ccopOperation.Location = new System.Drawing.Point(4, 5);
            this.ccopOperation.Name = "ccopOperation";
            this.ccopOperation.Size = new System.Drawing.Size(912, 95);
            this.ccopOperation.TabIndex = 0;
            // 
            // cccoCondition
            // 
            this.cccoCondition.Location = new System.Drawing.Point(3, 3);
            this.cccoCondition.Name = "cccoCondition";
            this.cccoCondition.Size = new System.Drawing.Size(913, 90);
            this.cccoCondition.TabIndex = 0;
            // 
            // dlgOperand
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(978, 401);
            this.Controls.Add(this.pnlCondition);
            this.Controls.Add(this.pnlOperation);
            this.Controls.Add(this.pnlFunction);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grpDataItem);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.label1);
            this.Name = "dlgOperand";
            this.Text = "Operand";
            this.grpDataItem.ResumeLayout(false);
            this.grpDataItem.PerformLayout();
            this.pnlLiteral.ResumeLayout(false);
            this.pnlLiteral.PerformLayout();
            this.pnlPageElement.ResumeLayout(false);
            this.pnlPageElement.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.pnlCondition.ResumeLayout(false);
            this.pnlFunction.ResumeLayout(false);
            this.pnlFunction.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFunctionParameterMapping)).EndInit();
            this.pnlOperation.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

   
        #endregion
        private System.Windows.Forms.GroupBox grpDataItem;
        private System.Windows.Forms.Panel pnlLiteral;
        private System.Windows.Forms.TextBox txtLiteral;
        private System.Windows.Forms.RadioButton rdbLiteral;
        private System.Windows.Forms.Panel pnlPageElement;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton rdbReferencedItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtPageElementTagName;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdbDataItem;
        private System.Windows.Forms.RadioButton rdbOperation;
        private System.Windows.Forms.RadioButton rdbCondition;
        private System.Windows.Forms.Panel pnlCondition;
        private Custom_Controls.AlgorithmBuilder.ccCondition cccoCondition;
        private System.Windows.Forms.Panel pnlOperation;
        private Custom_Controls.AlgorithmBuilder.ccOperation ccopOperation;
        private System.Windows.Forms.RadioButton rdbFunction;
        private System.Windows.Forms.Panel pnlFunction;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblFunctionReturnTypeDesc;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbFunction;
        private System.Windows.Forms.DataGridView dgvFunctionParameterMapping;
    }
}