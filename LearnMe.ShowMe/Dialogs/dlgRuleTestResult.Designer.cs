namespace LearnMe.Dialogs
{
    partial class dlgRuleTestResult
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
            tbcMain = new TabControl();
            tbpActivityRuleScope = new TabPage();
            lblActivityScope_ScopeResult = new Label();
            lsvActivityScope_Identifiers = new ListView();
            label2 = new Label();
            lblScopeResult = new Label();
            tbpActivityRuleElements = new TabPage();
            cmdActivityElements_OverwriteActivity = new Button();
            cmdActivityElements_AddToActivity = new Button();
            dgvActivityElements_Data = new DataGridView();
            tbpElementRule = new TabPage();
            dgvElementRule_Data = new DataGridView();
            lblTotal = new Label();
            label1 = new Label();
            cmdActivityRuleElements_SelectAll = new Button();
            tbcMain.SuspendLayout();
            tbpActivityRuleScope.SuspendLayout();
            tbpActivityRuleElements.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvActivityElements_Data).BeginInit();
            tbpElementRule.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvElementRule_Data).BeginInit();
            SuspendLayout();
            // 
            // tbcMain
            // 
            tbcMain.Controls.Add(tbpActivityRuleScope);
            tbcMain.Controls.Add(tbpActivityRuleElements);
            tbcMain.Controls.Add(tbpElementRule);
            tbcMain.Location = new Point(0, 13);
            tbcMain.Margin = new Padding(5, 6, 5, 6);
            tbcMain.Name = "tbcMain";
            tbcMain.SelectedIndex = 0;
            tbcMain.Size = new Size(1330, 1283);
            tbcMain.TabIndex = 0;
            // 
            // tbpActivityRuleScope
            // 
            tbpActivityRuleScope.Controls.Add(lblActivityScope_ScopeResult);
            tbpActivityRuleScope.Controls.Add(lsvActivityScope_Identifiers);
            tbpActivityRuleScope.Controls.Add(label2);
            tbpActivityRuleScope.Controls.Add(lblScopeResult);
            tbpActivityRuleScope.Location = new Point(4, 34);
            tbpActivityRuleScope.Margin = new Padding(5, 6, 5, 6);
            tbpActivityRuleScope.Name = "tbpActivityRuleScope";
            tbpActivityRuleScope.Padding = new Padding(5, 6, 5, 6);
            tbpActivityRuleScope.Size = new Size(1322, 1245);
            tbpActivityRuleScope.TabIndex = 0;
            tbpActivityRuleScope.Text = "Activity Rule Scope";
            tbpActivityRuleScope.UseVisualStyleBackColor = true;
            // 
            // lblActivityScope_ScopeResult
            // 
            lblActivityScope_ScopeResult.AutoSize = true;
            lblActivityScope_ScopeResult.Location = new Point(152, 33);
            lblActivityScope_ScopeResult.Margin = new Padding(5, 0, 5, 0);
            lblActivityScope_ScopeResult.Name = "lblActivityScope_ScopeResult";
            lblActivityScope_ScopeResult.Size = new Size(55, 25);
            lblActivityScope_ScopeResult.TabIndex = 4;
            lblActivityScope_ScopeResult.Text = "result";
            // 
            // lsvActivityScope_Identifiers
            // 
            lsvActivityScope_Identifiers.AutoArrange = false;
            lsvActivityScope_Identifiers.Location = new Point(157, 125);
            lsvActivityScope_Identifiers.Margin = new Padding(5, 6, 5, 6);
            lsvActivityScope_Identifiers.Name = "lsvActivityScope_Identifiers";
            lsvActivityScope_Identifiers.Size = new Size(1029, 496);
            lsvActivityScope_Identifiers.TabIndex = 3;
            lsvActivityScope_Identifiers.TabStop = false;
            lsvActivityScope_Identifiers.UseCompatibleStateImageBehavior = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 125);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(93, 25);
            label2.TabIndex = 2;
            label2.Text = "Idenifiers :";
            // 
            // lblScopeResult
            // 
            lblScopeResult.AutoSize = true;
            lblScopeResult.Location = new Point(13, 31);
            lblScopeResult.Margin = new Padding(5, 0, 5, 0);
            lblScopeResult.Name = "lblScopeResult";
            lblScopeResult.Size = new Size(122, 25);
            lblScopeResult.TabIndex = 0;
            lblScopeResult.Text = "Scope Result :";
            // 
            // tbpActivityRuleElements
            // 
            tbpActivityRuleElements.Controls.Add(cmdActivityRuleElements_SelectAll);
            tbpActivityRuleElements.Controls.Add(cmdActivityElements_OverwriteActivity);
            tbpActivityRuleElements.Controls.Add(cmdActivityElements_AddToActivity);
            tbpActivityRuleElements.Controls.Add(dgvActivityElements_Data);
            tbpActivityRuleElements.Location = new Point(4, 34);
            tbpActivityRuleElements.Margin = new Padding(5, 6, 5, 6);
            tbpActivityRuleElements.Name = "tbpActivityRuleElements";
            tbpActivityRuleElements.Padding = new Padding(5, 6, 5, 6);
            tbpActivityRuleElements.Size = new Size(1322, 1245);
            tbpActivityRuleElements.TabIndex = 1;
            tbpActivityRuleElements.Text = "Activity Rule Elements";
            tbpActivityRuleElements.UseVisualStyleBackColor = true;
            // 
            // cmdActivityElements_OverwriteActivity
            // 
            cmdActivityElements_OverwriteActivity.Location = new Point(1195, 1140);
            cmdActivityElements_OverwriteActivity.Margin = new Padding(5, 6, 5, 6);
            cmdActivityElements_OverwriteActivity.Name = "cmdActivityElements_OverwriteActivity";
            cmdActivityElements_OverwriteActivity.Size = new Size(112, 81);
            cmdActivityElements_OverwriteActivity.TabIndex = 17;
            cmdActivityElements_OverwriteActivity.Text = "Overwrite Activity";
            cmdActivityElements_OverwriteActivity.UseVisualStyleBackColor = true;
            // 
            // cmdActivityElements_AddToActivity
            // 
            cmdActivityElements_AddToActivity.Location = new Point(1070, 1140);
            cmdActivityElements_AddToActivity.Margin = new Padding(5, 6, 5, 6);
            cmdActivityElements_AddToActivity.Name = "cmdActivityElements_AddToActivity";
            cmdActivityElements_AddToActivity.Size = new Size(115, 81);
            cmdActivityElements_AddToActivity.TabIndex = 16;
            cmdActivityElements_AddToActivity.Text = "Add To Activity";
            cmdActivityElements_AddToActivity.UseVisualStyleBackColor = true;
            cmdActivityElements_AddToActivity.Click += cmdActivityElements_AddToActivity_Click;
            // 
            // dgvActivityElements_Data
            // 
            dgvActivityElements_Data.AllowDrop = true;
            dgvActivityElements_Data.AllowUserToAddRows = false;
            dgvActivityElements_Data.AllowUserToDeleteRows = false;
            dgvActivityElements_Data.BackgroundColor = SystemColors.Window;
            dgvActivityElements_Data.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActivityElements_Data.Location = new Point(5, 6);
            dgvActivityElements_Data.Margin = new Padding(5, 6, 5, 6);
            dgvActivityElements_Data.Name = "dgvActivityElements_Data";
            dgvActivityElements_Data.RowHeadersVisible = false;
            dgvActivityElements_Data.RowHeadersWidth = 62;
            dgvActivityElements_Data.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActivityElements_Data.ShowEditingIcon = false;
            dgvActivityElements_Data.Size = new Size(1303, 1123);
            dgvActivityElements_Data.TabIndex = 15;
            // 
            // tbpElementRule
            // 
            tbpElementRule.Controls.Add(dgvElementRule_Data);
            tbpElementRule.Controls.Add(lblTotal);
            tbpElementRule.Controls.Add(label1);
            tbpElementRule.Location = new Point(4, 34);
            tbpElementRule.Margin = new Padding(5, 6, 5, 6);
            tbpElementRule.Name = "tbpElementRule";
            tbpElementRule.Padding = new Padding(5, 6, 5, 6);
            tbpElementRule.Size = new Size(1322, 1245);
            tbpElementRule.TabIndex = 2;
            tbpElementRule.Text = "Element Rule";
            tbpElementRule.UseVisualStyleBackColor = true;
            // 
            // dgvElementRule_Data
            // 
            dgvElementRule_Data.AllowDrop = true;
            dgvElementRule_Data.AllowUserToAddRows = false;
            dgvElementRule_Data.AllowUserToDeleteRows = false;
            dgvElementRule_Data.BackgroundColor = SystemColors.Window;
            dgvElementRule_Data.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvElementRule_Data.Location = new Point(13, 83);
            dgvElementRule_Data.Margin = new Padding(5, 6, 5, 6);
            dgvElementRule_Data.Name = "dgvElementRule_Data";
            dgvElementRule_Data.RowHeadersVisible = false;
            dgvElementRule_Data.RowHeadersWidth = 62;
            dgvElementRule_Data.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvElementRule_Data.ShowEditingIcon = false;
            dgvElementRule_Data.Size = new Size(1293, 1138);
            dgvElementRule_Data.TabIndex = 28;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(195, 17);
            lblTotal.Margin = new Padding(5, 0, 5, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(68, 25);
            lblTotal.TabIndex = 16;
            lblTotal.Text = "lblTotal";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 15);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(185, 25);
            label1.TabIndex = 15;
            label1.Text = "Total Elements Found:";
            // 
            // cmdActivityRuleElements_SelectAll
            // 
            cmdActivityRuleElements_SelectAll.Location = new Point(0, 1140);
            cmdActivityRuleElements_SelectAll.Margin = new Padding(5, 6, 5, 6);
            cmdActivityRuleElements_SelectAll.Name = "cmdActivityRuleElements_SelectAll";
            cmdActivityRuleElements_SelectAll.Size = new Size(175, 81);
            cmdActivityRuleElements_SelectAll.TabIndex = 18;
            cmdActivityRuleElements_SelectAll.Text = "Select All";
            cmdActivityRuleElements_SelectAll.UseVisualStyleBackColor = true;
            cmdActivityRuleElements_SelectAll.Click += cmdActivityRuleElements_SelectAll_Click;
            // 
            // dlgRuleTestResult
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1333, 1304);
            Controls.Add(tbcMain);
            Margin = new Padding(5, 6, 5, 6);
            Name = "dlgRuleTestResult";
            Text = "dlgRuleTestResult";
            tbcMain.ResumeLayout(false);
            tbpActivityRuleScope.ResumeLayout(false);
            tbpActivityRuleScope.PerformLayout();
            tbpActivityRuleElements.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvActivityElements_Data).EndInit();
            tbpElementRule.ResumeLayout(false);
            tbpElementRule.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvElementRule_Data).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tbcMain;
        private System.Windows.Forms.TabPage tbpActivityRuleScope;
        private System.Windows.Forms.TabPage tbpActivityRuleElements;
        private System.Windows.Forms.TabPage tbpElementRule;
        private System.Windows.Forms.Button cmdActivityElements_OverwriteActivity;
        private System.Windows.Forms.Button cmdActivityElements_AddToActivity;
        private System.Windows.Forms.DataGridView dgvActivityElements_Data;
        private System.Windows.Forms.Label lblActivityScope_ScopeResult;
        private System.Windows.Forms.ListView lsvActivityScope_Identifiers;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblScopeResult;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvElementRule_Data;
        private Button cmdActivityRuleElements_SelectAll;
    }
}