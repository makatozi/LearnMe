namespace LearnMe.Dialogs
{
    partial class dlgActivityRuleDefinition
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dlgActivityRuleDefinition));
            this.ttbcMain = new System.Windows.Forms.TabControl();
            this.tbpScope = new System.Windows.Forms.TabPage();
            this.uceiActivityScope = new LearnMe.User_Controls.ucElementInteraction();
            this.tbpIdentify = new System.Windows.Forms.TabPage();
            this.uceiActivityIdentify = new LearnMe.User_Controls.ucElementInteraction();
            this.tbpImpement = new System.Windows.Forms.TabPage();
            this.tbcImplementRule_Main = new System.Windows.Forms.TabControl();
            this.tbpImplementRule_Commecement = new System.Windows.Forms.TabPage();
            this.uceiActivityImplement_Commence = new LearnMe.User_Controls.ucElementInteraction();
            this.tbpImplementRule_ElementRules = new System.Windows.Forms.TabPage();
            this.tbcImplement_Complete_ElementRules = new System.Windows.Forms.TabControl();
            this.tbpImplement_Complete_LinkedElementRules = new System.Windows.Forms.TabPage();
            this.dgvImplement_Complete_CurrentRules = new System.Windows.Forms.DataGridView();
            this.tbpImplement_Complete_AvailableElementRules = new System.Windows.Forms.TabPage();
            this.cmdNewElementRule = new System.Windows.Forms.Button();
            this.dgvImplement_Complete_AvailableElementRules = new System.Windows.Forms.DataGridView();
            this.tbpImplementRule_Complete = new System.Windows.Forms.TabPage();
            this.uceiActivityImplement_Complete = new LearnMe.User_Controls.ucElementInteraction();
            this.label21 = new System.Windows.Forms.Label();
            this.tbpImplementRule_Cancel = new System.Windows.Forms.TabPage();
            this.cmdClose = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.executionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.testActivityRuleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.testUsageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lblErrorMessage = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbActivityRule = new System.Windows.Forms.ComboBox();
            this.ttbcMain.SuspendLayout();
            this.tbpScope.SuspendLayout();
            this.tbpIdentify.SuspendLayout();
            this.tbpImpement.SuspendLayout();
            this.tbcImplementRule_Main.SuspendLayout();
            this.tbpImplementRule_Commecement.SuspendLayout();
            this.tbpImplementRule_ElementRules.SuspendLayout();
            this.tbcImplement_Complete_ElementRules.SuspendLayout();
            this.tbpImplement_Complete_LinkedElementRules.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvImplement_Complete_CurrentRules)).BeginInit();
            this.tbpImplement_Complete_AvailableElementRules.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvImplement_Complete_AvailableElementRules)).BeginInit();
            this.tbpImplementRule_Complete.SuspendLayout();
            this.menuStrip2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ttbcMain
            // 
            this.ttbcMain.Controls.Add(this.tbpScope);
            this.ttbcMain.Controls.Add(this.tbpIdentify);
            this.ttbcMain.Controls.Add(this.tbpImpement);
            this.ttbcMain.Location = new System.Drawing.Point(12, 55);
            this.ttbcMain.Name = "ttbcMain";
            this.ttbcMain.SelectedIndex = 0;
            this.ttbcMain.Size = new System.Drawing.Size(832, 950);
            this.ttbcMain.TabIndex = 22;
            // 
            // tbpScope
            // 
            this.tbpScope.Controls.Add(this.uceiActivityScope);
            this.tbpScope.Location = new System.Drawing.Point(4, 22);
            this.tbpScope.Name = "tbpScope";
            this.tbpScope.Padding = new System.Windows.Forms.Padding(3);
            this.tbpScope.Size = new System.Drawing.Size(824, 924);
            this.tbpScope.TabIndex = 0;
            this.tbpScope.Text = "Scope";
            this.tbpScope.UseVisualStyleBackColor = true;
            // 
            // uceiActivityScope
            // 
            this.uceiActivityScope.Location = new System.Drawing.Point(0, 7);
            this.uceiActivityScope.Name = "uceiActivityScope";
            this.uceiActivityScope.Size = new System.Drawing.Size(711, 910);
            this.uceiActivityScope.TabIndex = 0;
            // 
            // tbpIdentify
            // 
            this.tbpIdentify.Controls.Add(this.uceiActivityIdentify);
            this.tbpIdentify.Location = new System.Drawing.Point(4, 22);
            this.tbpIdentify.Name = "tbpIdentify";
            this.tbpIdentify.Padding = new System.Windows.Forms.Padding(3);
            this.tbpIdentify.Size = new System.Drawing.Size(824, 924);
            this.tbpIdentify.TabIndex = 1;
            this.tbpIdentify.Text = "Identify";
            this.tbpIdentify.UseVisualStyleBackColor = true;
            // 
            // uceiActivityIdentify
            // 
            this.uceiActivityIdentify.Location = new System.Drawing.Point(0, 7);
            this.uceiActivityIdentify.Name = "uceiActivityIdentify";
            this.uceiActivityIdentify.Size = new System.Drawing.Size(720, 834);
            this.uceiActivityIdentify.TabIndex = 1;
            // 
            // tbpImpement
            // 
            this.tbpImpement.Controls.Add(this.tbcImplementRule_Main);
            this.tbpImpement.Location = new System.Drawing.Point(4, 22);
            this.tbpImpement.Name = "tbpImpement";
            this.tbpImpement.Padding = new System.Windows.Forms.Padding(3);
            this.tbpImpement.Size = new System.Drawing.Size(824, 924);
            this.tbpImpement.TabIndex = 2;
            this.tbpImpement.Text = "Implement";
            this.tbpImpement.UseVisualStyleBackColor = true;
            // 
            // tbcImplementRule_Main
            // 
            this.tbcImplementRule_Main.Controls.Add(this.tbpImplementRule_Commecement);
            this.tbcImplementRule_Main.Controls.Add(this.tbpImplementRule_ElementRules);
            this.tbcImplementRule_Main.Controls.Add(this.tbpImplementRule_Complete);
            this.tbcImplementRule_Main.Controls.Add(this.tbpImplementRule_Cancel);
            this.tbcImplementRule_Main.Location = new System.Drawing.Point(0, 7);
            this.tbcImplementRule_Main.Name = "tbcImplementRule_Main";
            this.tbcImplementRule_Main.SelectedIndex = 0;
            this.tbcImplementRule_Main.Size = new System.Drawing.Size(816, 914);
            this.tbcImplementRule_Main.TabIndex = 0;
            // 
            // tbpImplementRule_Commecement
            // 
            this.tbpImplementRule_Commecement.Controls.Add(this.uceiActivityImplement_Commence);
            this.tbpImplementRule_Commecement.Location = new System.Drawing.Point(4, 22);
            this.tbpImplementRule_Commecement.Name = "tbpImplementRule_Commecement";
            this.tbpImplementRule_Commecement.Padding = new System.Windows.Forms.Padding(3);
            this.tbpImplementRule_Commecement.Size = new System.Drawing.Size(808, 888);
            this.tbpImplementRule_Commecement.TabIndex = 2;
            this.tbpImplementRule_Commecement.Text = "Commence";
            this.tbpImplementRule_Commecement.UseVisualStyleBackColor = true;
            // 
            // uceiActivityImplement_Commence
            // 
            this.uceiActivityImplement_Commence.Location = new System.Drawing.Point(0, 7);
            this.uceiActivityImplement_Commence.Name = "uceiActivityImplement_Commence";
            this.uceiActivityImplement_Commence.Size = new System.Drawing.Size(725, 831);
            this.uceiActivityImplement_Commence.TabIndex = 1;
            // 
            // tbpImplementRule_ElementRules
            // 
            this.tbpImplementRule_ElementRules.Controls.Add(this.tbcImplement_Complete_ElementRules);
            this.tbpImplementRule_ElementRules.Location = new System.Drawing.Point(4, 22);
            this.tbpImplementRule_ElementRules.Name = "tbpImplementRule_ElementRules";
            this.tbpImplementRule_ElementRules.Padding = new System.Windows.Forms.Padding(3);
            this.tbpImplementRule_ElementRules.Size = new System.Drawing.Size(808, 888);
            this.tbpImplementRule_ElementRules.TabIndex = 3;
            this.tbpImplementRule_ElementRules.Text = "Element Rules";
            this.tbpImplementRule_ElementRules.UseVisualStyleBackColor = true;
            // 
            // tbcImplement_Complete_ElementRules
            // 
            this.tbcImplement_Complete_ElementRules.Controls.Add(this.tbpImplement_Complete_LinkedElementRules);
            this.tbcImplement_Complete_ElementRules.Controls.Add(this.tbpImplement_Complete_AvailableElementRules);
            this.tbcImplement_Complete_ElementRules.Location = new System.Drawing.Point(0, 7);
            this.tbcImplement_Complete_ElementRules.Name = "tbcImplement_Complete_ElementRules";
            this.tbcImplement_Complete_ElementRules.SelectedIndex = 0;
            this.tbcImplement_Complete_ElementRules.Size = new System.Drawing.Size(805, 878);
            this.tbcImplement_Complete_ElementRules.TabIndex = 36;
            // 
            // tbpImplement_Complete_LinkedElementRules
            // 
            this.tbpImplement_Complete_LinkedElementRules.Controls.Add(this.dgvImplement_Complete_CurrentRules);
            this.tbpImplement_Complete_LinkedElementRules.Location = new System.Drawing.Point(4, 22);
            this.tbpImplement_Complete_LinkedElementRules.Name = "tbpImplement_Complete_LinkedElementRules";
            this.tbpImplement_Complete_LinkedElementRules.Padding = new System.Windows.Forms.Padding(3);
            this.tbpImplement_Complete_LinkedElementRules.Size = new System.Drawing.Size(797, 852);
            this.tbpImplement_Complete_LinkedElementRules.TabIndex = 0;
            this.tbpImplement_Complete_LinkedElementRules.Text = "Current";
            this.tbpImplement_Complete_LinkedElementRules.UseVisualStyleBackColor = true;
            // 
            // dgvImplement_Complete_CurrentRules
            // 
            this.dgvImplement_Complete_CurrentRules.AllowUserToAddRows = false;
            this.dgvImplement_Complete_CurrentRules.AllowUserToDeleteRows = false;
            this.dgvImplement_Complete_CurrentRules.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvImplement_Complete_CurrentRules.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvImplement_Complete_CurrentRules.Location = new System.Drawing.Point(0, 5);
            this.dgvImplement_Complete_CurrentRules.Name = "dgvImplement_Complete_CurrentRules";
            this.dgvImplement_Complete_CurrentRules.RowHeadersVisible = false;
            this.dgvImplement_Complete_CurrentRules.ShowEditingIcon = false;
            this.dgvImplement_Complete_CurrentRules.Size = new System.Drawing.Size(791, 841);
            this.dgvImplement_Complete_CurrentRules.TabIndex = 35;
            this.dgvImplement_Complete_CurrentRules.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvImplement_Complete_CurrentRules_CellClick);
            // 
            // tbpImplement_Complete_AvailableElementRules
            // 
            this.tbpImplement_Complete_AvailableElementRules.Controls.Add(this.cmdNewElementRule);
            this.tbpImplement_Complete_AvailableElementRules.Controls.Add(this.dgvImplement_Complete_AvailableElementRules);
            this.tbpImplement_Complete_AvailableElementRules.Location = new System.Drawing.Point(4, 22);
            this.tbpImplement_Complete_AvailableElementRules.Name = "tbpImplement_Complete_AvailableElementRules";
            this.tbpImplement_Complete_AvailableElementRules.Padding = new System.Windows.Forms.Padding(3);
            this.tbpImplement_Complete_AvailableElementRules.Size = new System.Drawing.Size(797, 852);
            this.tbpImplement_Complete_AvailableElementRules.TabIndex = 1;
            this.tbpImplement_Complete_AvailableElementRules.Text = "Available";
            this.tbpImplement_Complete_AvailableElementRules.UseVisualStyleBackColor = true;
            // 
            // cmdNewElementRule
            // 
            this.cmdNewElementRule.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("cmdNewElementRule.BackgroundImage")));
            this.cmdNewElementRule.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdNewElementRule.Location = new System.Drawing.Point(6, 8);
            this.cmdNewElementRule.Name = "cmdNewElementRule";
            this.cmdNewElementRule.Size = new System.Drawing.Size(30, 28);
            this.cmdNewElementRule.TabIndex = 37;
            this.cmdNewElementRule.UseVisualStyleBackColor = true;
            this.cmdNewElementRule.Click += new System.EventHandler(this.CmdNewElementRule_Click);
            // 
            // dgvImplement_Complete_AvailableElementRules
            // 
            this.dgvImplement_Complete_AvailableElementRules.AllowUserToAddRows = false;
            this.dgvImplement_Complete_AvailableElementRules.AllowUserToDeleteRows = false;
            this.dgvImplement_Complete_AvailableElementRules.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvImplement_Complete_AvailableElementRules.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvImplement_Complete_AvailableElementRules.Location = new System.Drawing.Point(3, 45);
            this.dgvImplement_Complete_AvailableElementRules.Name = "dgvImplement_Complete_AvailableElementRules";
            this.dgvImplement_Complete_AvailableElementRules.RowHeadersVisible = false;
            this.dgvImplement_Complete_AvailableElementRules.ShowEditingIcon = false;
            this.dgvImplement_Complete_AvailableElementRules.Size = new System.Drawing.Size(788, 792);
            this.dgvImplement_Complete_AvailableElementRules.TabIndex = 36;
            this.dgvImplement_Complete_AvailableElementRules.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvImplement_Complete_AvailableRules_CellClick);
            // 
            // tbpImplementRule_Complete
            // 
            this.tbpImplementRule_Complete.Controls.Add(this.uceiActivityImplement_Complete);
            this.tbpImplementRule_Complete.Controls.Add(this.label21);
            this.tbpImplementRule_Complete.Location = new System.Drawing.Point(4, 22);
            this.tbpImplementRule_Complete.Name = "tbpImplementRule_Complete";
            this.tbpImplementRule_Complete.Padding = new System.Windows.Forms.Padding(3);
            this.tbpImplementRule_Complete.Size = new System.Drawing.Size(808, 888);
            this.tbpImplementRule_Complete.TabIndex = 0;
            this.tbpImplementRule_Complete.Text = "Complete";
            this.tbpImplementRule_Complete.UseVisualStyleBackColor = true;
            // 
            // uceiActivityImplement_Complete
            // 
            this.uceiActivityImplement_Complete.Location = new System.Drawing.Point(0, 7);
            this.uceiActivityImplement_Complete.Name = "uceiActivityImplement_Complete";
            this.uceiActivityImplement_Complete.Size = new System.Drawing.Size(753, 862);
            this.uceiActivityImplement_Complete.TabIndex = 0;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(-155, 47);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(46, 13);
            this.label21.TabIndex = 33;
            this.label21.Text = "Locator:";
            // 
            // tbpImplementRule_Cancel
            // 
            this.tbpImplementRule_Cancel.Location = new System.Drawing.Point(4, 22);
            this.tbpImplementRule_Cancel.Name = "tbpImplementRule_Cancel";
            this.tbpImplementRule_Cancel.Padding = new System.Windows.Forms.Padding(3);
            this.tbpImplementRule_Cancel.Size = new System.Drawing.Size(808, 888);
            this.tbpImplementRule_Cancel.TabIndex = 1;
            this.tbpImplementRule_Cancel.Text = "Cancel";
            this.tbpImplementRule_Cancel.UseVisualStyleBackColor = true;
            // 
            // cmdClose
            // 
            this.cmdClose.Location = new System.Drawing.Point(760, 1007);
            this.cmdClose.Name = "cmdClose";
            this.cmdClose.Size = new System.Drawing.Size(80, 59);
            this.cmdClose.TabIndex = 23;
            this.cmdClose.Text = "Close";
            this.cmdClose.UseVisualStyleBackColor = true;
            this.cmdClose.Click += new System.EventHandler(this.CmdClose_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 24);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(844, 24);
            this.menuStrip1.TabIndex = 24;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuStrip2
            // 
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.executionToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(844, 24);
            this.menuStrip2.TabIndex = 25;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.saveToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.Size = new System.Drawing.Size(98, 22);
            this.newToolStripMenuItem.Text = "New";
            this.newToolStripMenuItem.Click += new System.EventHandler(this.NewToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(98, 22);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.SaveToolStripMenuItem_Click);
            // 
            // executionToolStripMenuItem
            // 
            this.executionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.testActivityRuleToolStripMenuItem,
            this.testUsageToolStripMenuItem});
            this.executionToolStripMenuItem.Name = "executionToolStripMenuItem";
            this.executionToolStripMenuItem.Size = new System.Drawing.Size(71, 20);
            this.executionToolStripMenuItem.Text = "Execution";
            // 
            // testActivityRuleToolStripMenuItem
            // 
            this.testActivityRuleToolStripMenuItem.Name = "testActivityRuleToolStripMenuItem";
            this.testActivityRuleToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.testActivityRuleToolStripMenuItem.Text = "Test Scope";
            this.testActivityRuleToolStripMenuItem.Click += new System.EventHandler(this.TestActivityRuleToolStripMenuItem_Click);
            // 
            // testUsageToolStripMenuItem
            // 
            this.testUsageToolStripMenuItem.Name = "testUsageToolStripMenuItem";
            this.testUsageToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.testUsageToolStripMenuItem.Text = "Test Implementation";
            this.testUsageToolStripMenuItem.Click += new System.EventHandler(this.testUsageToolStripMenuItem_Click);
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
            // lblErrorMessage
            // 
            this.lblErrorMessage.AutoSize = true;
            this.lblErrorMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblErrorMessage.ForeColor = System.Drawing.Color.Red;
            this.lblErrorMessage.Location = new System.Drawing.Point(10, 1);
            this.lblErrorMessage.Name = "lblErrorMessage";
            this.lblErrorMessage.Size = new System.Drawing.Size(139, 20);
            this.lblErrorMessage.TabIndex = 28;
            this.lblErrorMessage.Text = "lblErrorMessage";
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.lblErrorMessage);
            this.panel1.Controls.Add(this.lblMessage);
            this.panel1.Location = new System.Drawing.Point(16, 1008);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(738, 59);
            this.panel1.TabIndex = 27;
            // 
            // cmbActivityRule
            // 
            this.cmbActivityRule.FormattingEnabled = true;
            this.cmbActivityRule.Location = new System.Drawing.Point(16, 28);
            this.cmbActivityRule.Name = "cmbActivityRule";
            this.cmbActivityRule.Size = new System.Drawing.Size(816, 21);
            this.cmbActivityRule.TabIndex = 26;
            this.cmbActivityRule.SelectionChangeCommitted += new System.EventHandler(this.CmbActivityRule_SelectedIndexChanged);
            // 
            // dlgActivityRuleDefinition
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(844, 1073);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cmbActivityRule);
            this.Controls.Add(this.cmdClose);
            this.Controls.Add(this.ttbcMain);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.menuStrip2);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "dlgActivityRuleDefinition";
            this.Text = "Activity Rule Definition";
            this.ttbcMain.ResumeLayout(false);
            this.tbpScope.ResumeLayout(false);
            this.tbpIdentify.ResumeLayout(false);
            this.tbpImpement.ResumeLayout(false);
            this.tbcImplementRule_Main.ResumeLayout(false);
            this.tbpImplementRule_Commecement.ResumeLayout(false);
            this.tbpImplementRule_ElementRules.ResumeLayout(false);
            this.tbcImplement_Complete_ElementRules.ResumeLayout(false);
            this.tbpImplement_Complete_LinkedElementRules.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvImplement_Complete_CurrentRules)).EndInit();
            this.tbpImplement_Complete_AvailableElementRules.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvImplement_Complete_AvailableElementRules)).EndInit();
            this.tbpImplementRule_Complete.ResumeLayout(false);
            this.tbpImplementRule_Complete.PerformLayout();
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TabControl ttbcMain;
        private System.Windows.Forms.TabPage tbpScope;
        private System.Windows.Forms.TabPage tbpIdentify;
        private System.Windows.Forms.Button cmdClose;
        private System.Windows.Forms.TabPage tbpImpement;
        private System.Windows.Forms.TabControl tbcImplementRule_Main;
        private System.Windows.Forms.TabPage tbpImplementRule_Complete;
        private System.Windows.Forms.TabPage tbpImplementRule_Cancel;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblErrorMessage;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TabPage tbpImplementRule_Commecement;
        private User_Controls.ucElementInteraction uceiActivityScope;
        private User_Controls.ucElementInteraction uceiActivityIdentify;
        private User_Controls.ucElementInteraction uceiActivityImplement_Commence;
        private System.Windows.Forms.TabPage tbpImplementRule_ElementRules;
        private System.Windows.Forms.TabControl tbcImplement_Complete_ElementRules;
        private System.Windows.Forms.TabPage tbpImplement_Complete_LinkedElementRules;
        private System.Windows.Forms.DataGridView dgvImplement_Complete_CurrentRules;
        private System.Windows.Forms.TabPage tbpImplement_Complete_AvailableElementRules;
        private System.Windows.Forms.Button cmdNewElementRule;
        private System.Windows.Forms.DataGridView dgvImplement_Complete_AvailableElementRules;
        private User_Controls.ucElementInteraction uceiActivityImplement_Complete;
        private System.Windows.Forms.ComboBox cmbActivityRule;
        private System.Windows.Forms.ToolStripMenuItem executionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem testActivityRuleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem testUsageToolStripMenuItem;
    }
}