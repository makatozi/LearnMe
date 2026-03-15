namespace LearnMe.Dialogs
{
    partial class dlgElementRuleDefinition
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dlgElementRuleDefinition));
            tbcMain = new TabControl();
            tbpFindRule = new TabPage();
            uceiFindRule = new User_Controls.ucElementInteraction();
            tbpIdentifyRule = new TabPage();
            pnlIdentifyRule_Options = new Panel();
            cmdIdentifyRule_New = new Button();
            cmdIdentifyRule_Cancel = new Button();
            cmdIdentifyRule_Save = new Button();
            txtIdentifyRule_DefinitionName = new TextBox();
            cmdIdentifyRule_Delete = new Button();
            cmdIdentifyRule_Edit = new Button();
            cmbIdentifyRule_RuleList = new ComboBox();
            pnlIdentifyRule_Detail = new Panel();
            tbpUsageRule = new TabPage();
            pnlUsageRule_Options = new Panel();
            cmdUsageRule_New = new Button();
            cmdUsageRule_Cancel = new Button();
            cmdUsageRule_Save = new Button();
            txtUsageRule_DefinitionName = new TextBox();
            cmdUsageRule_Delete = new Button();
            cmdUsageRule_Edit = new Button();
            cmbUsageRule_RuleList = new ComboBox();
            pnlUsageRule_Detail = new Panel();
            tbpTestRule = new TabPage();
            cmdTestRule_TransferDiscoveredItems = new Button();
            cmdTestRule_Refresh = new Button();
            txtTestRule_ActivityRuleIdentifier = new TextBox();
            label26 = new Label();
            dgvTestRule_TestResultData = new DataGridView();
            txtTestRule_ExecutionSequence = new TextBox();
            label25 = new Label();
            txtTestRule_ActivityPlan = new TextBox();
            label24 = new Label();
            txtTestRule_ParentActivity = new TextBox();
            label23 = new Label();
            txtTestRule_Activity = new TextBox();
            label22 = new Label();
            cmdClose = new Button();
            cmbElementRule = new ComboBox();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            executionToolStripMenuItem = new ToolStripMenuItem();
            testRuleToolStripMenuItem = new ToolStripMenuItem();
            panel1 = new Panel();
            lblErrorMessage = new Label();
            lblMessage = new Label();
            panel2 = new Panel();
            tbcMain.SuspendLayout();
            tbpFindRule.SuspendLayout();
            tbpIdentifyRule.SuspendLayout();
            pnlIdentifyRule_Options.SuspendLayout();
            tbpUsageRule.SuspendLayout();
            pnlUsageRule_Options.SuspendLayout();
            tbpTestRule.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTestRule_TestResultData).BeginInit();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tbcMain
            // 
            tbcMain.Controls.Add(tbpFindRule);
            tbcMain.Controls.Add(tbpIdentifyRule);
            tbcMain.Controls.Add(tbpUsageRule);
            tbcMain.Controls.Add(tbpTestRule);
            tbcMain.Location = new Point(2, 102);
            tbcMain.Margin = new Padding(5, 6, 5, 6);
            tbcMain.Name = "tbcMain";
            tbcMain.SelectedIndex = 0;
            tbcMain.Size = new Size(1409, 1395);
            tbcMain.TabIndex = 0;
            // 
            // tbpFindRule
            // 
            tbpFindRule.Controls.Add(uceiFindRule);
            tbpFindRule.Location = new Point(4, 34);
            tbpFindRule.Margin = new Padding(5, 6, 5, 6);
            tbpFindRule.Name = "tbpFindRule";
            tbpFindRule.Padding = new Padding(5, 6, 5, 6);
            tbpFindRule.Size = new Size(1401, 1357);
            tbpFindRule.TabIndex = 0;
            tbpFindRule.Text = "Find Rule";
            tbpFindRule.UseVisualStyleBackColor = true;
            // 
            // uceiFindRule
            // 
            uceiFindRule.Location = new Point(10, 0);
            uceiFindRule.Margin = new Padding(8, 12, 8, 12);
            uceiFindRule.Name = "uceiFindRule";
            uceiFindRule.Size = new Size(1378, 1351);
            uceiFindRule.TabIndex = 0;
            // 
            // tbpIdentifyRule
            // 
            tbpIdentifyRule.Controls.Add(pnlIdentifyRule_Options);
            tbpIdentifyRule.Controls.Add(pnlIdentifyRule_Detail);
            tbpIdentifyRule.Location = new Point(4, 34);
            tbpIdentifyRule.Margin = new Padding(5, 6, 5, 6);
            tbpIdentifyRule.Name = "tbpIdentifyRule";
            tbpIdentifyRule.Padding = new Padding(5, 6, 5, 6);
            tbpIdentifyRule.Size = new Size(1401, 1357);
            tbpIdentifyRule.TabIndex = 1;
            tbpIdentifyRule.Text = "Identify Rule";
            tbpIdentifyRule.UseVisualStyleBackColor = true;
            // 
            // pnlIdentifyRule_Options
            // 
            pnlIdentifyRule_Options.Controls.Add(cmdIdentifyRule_New);
            pnlIdentifyRule_Options.Controls.Add(cmdIdentifyRule_Cancel);
            pnlIdentifyRule_Options.Controls.Add(cmdIdentifyRule_Save);
            pnlIdentifyRule_Options.Controls.Add(txtIdentifyRule_DefinitionName);
            pnlIdentifyRule_Options.Controls.Add(cmdIdentifyRule_Delete);
            pnlIdentifyRule_Options.Controls.Add(cmdIdentifyRule_Edit);
            pnlIdentifyRule_Options.Controls.Add(cmbIdentifyRule_RuleList);
            pnlIdentifyRule_Options.Location = new Point(7, 12);
            pnlIdentifyRule_Options.Margin = new Padding(5, 6, 5, 6);
            pnlIdentifyRule_Options.Name = "pnlIdentifyRule_Options";
            pnlIdentifyRule_Options.Size = new Size(1390, 140);
            pnlIdentifyRule_Options.TabIndex = 5;
            // 
            // cmdIdentifyRule_New
            // 
            cmdIdentifyRule_New.BackgroundImage = ShowMe.Properties.Resources.new_icon;
            cmdIdentifyRule_New.BackgroundImageLayout = ImageLayout.Stretch;
            cmdIdentifyRule_New.Location = new Point(637, 50);
            cmdIdentifyRule_New.Margin = new Padding(5, 6, 5, 6);
            cmdIdentifyRule_New.Name = "cmdIdentifyRule_New";
            cmdIdentifyRule_New.Size = new Size(50, 58);
            cmdIdentifyRule_New.TabIndex = 6;
            cmdIdentifyRule_New.UseVisualStyleBackColor = true;
            cmdIdentifyRule_New.Click += CmdIdentificationRule_New_Click;
            // 
            // cmdIdentifyRule_Cancel
            // 
            cmdIdentifyRule_Cancel.BackgroundImage = ShowMe.Properties.Resources.cancel_icon;
            cmdIdentifyRule_Cancel.BackgroundImageLayout = ImageLayout.Stretch;
            cmdIdentifyRule_Cancel.Location = new Point(1338, 50);
            cmdIdentifyRule_Cancel.Margin = new Padding(5, 6, 5, 6);
            cmdIdentifyRule_Cancel.Name = "cmdIdentifyRule_Cancel";
            cmdIdentifyRule_Cancel.Size = new Size(48, 58);
            cmdIdentifyRule_Cancel.TabIndex = 5;
            cmdIdentifyRule_Cancel.UseVisualStyleBackColor = true;
            cmdIdentifyRule_Cancel.Click += CmdIdentificationRule_Cancel_Click;
            // 
            // cmdIdentifyRule_Save
            // 
            cmdIdentifyRule_Save.BackgroundImage = ShowMe.Properties.Resources.save_icon;
            cmdIdentifyRule_Save.BackgroundImageLayout = ImageLayout.Stretch;
            cmdIdentifyRule_Save.Location = new Point(1282, 50);
            cmdIdentifyRule_Save.Margin = new Padding(5, 6, 5, 6);
            cmdIdentifyRule_Save.Name = "cmdIdentifyRule_Save";
            cmdIdentifyRule_Save.Size = new Size(47, 58);
            cmdIdentifyRule_Save.TabIndex = 4;
            cmdIdentifyRule_Save.UseVisualStyleBackColor = true;
            cmdIdentifyRule_Save.Click += CmdIdentificationRule_Save_Click;
            // 
            // txtIdentifyRule_DefinitionName
            // 
            txtIdentifyRule_DefinitionName.Location = new Point(697, 8);
            txtIdentifyRule_DefinitionName.Margin = new Padding(5, 6, 5, 6);
            txtIdentifyRule_DefinitionName.Name = "txtIdentifyRule_DefinitionName";
            txtIdentifyRule_DefinitionName.Size = new Size(686, 31);
            txtIdentifyRule_DefinitionName.TabIndex = 3;
            // 
            // cmdIdentifyRule_Delete
            // 
            cmdIdentifyRule_Delete.BackgroundImage = ShowMe.Properties.Resources.delete_icon2;
            cmdIdentifyRule_Delete.BackgroundImageLayout = ImageLayout.Zoom;
            cmdIdentifyRule_Delete.Location = new Point(578, 50);
            cmdIdentifyRule_Delete.Margin = new Padding(5, 6, 5, 6);
            cmdIdentifyRule_Delete.Name = "cmdIdentifyRule_Delete";
            cmdIdentifyRule_Delete.Size = new Size(50, 58);
            cmdIdentifyRule_Delete.TabIndex = 2;
            cmdIdentifyRule_Delete.UseVisualStyleBackColor = true;
            cmdIdentifyRule_Delete.Click += CmdIdentificationRule_Delete_Click;
            // 
            // cmdIdentifyRule_Edit
            // 
            cmdIdentifyRule_Edit.BackgroundImage = ShowMe.Properties.Resources.edit_icon2;
            cmdIdentifyRule_Edit.BackgroundImageLayout = ImageLayout.Zoom;
            cmdIdentifyRule_Edit.Location = new Point(520, 50);
            cmdIdentifyRule_Edit.Margin = new Padding(5, 6, 5, 6);
            cmdIdentifyRule_Edit.Name = "cmdIdentifyRule_Edit";
            cmdIdentifyRule_Edit.Size = new Size(50, 58);
            cmdIdentifyRule_Edit.TabIndex = 1;
            cmdIdentifyRule_Edit.UseVisualStyleBackColor = true;
            cmdIdentifyRule_Edit.Click += CmdIdentificationRule_Edit_Click;
            // 
            // cmbIdentifyRule_RuleList
            // 
            cmbIdentifyRule_RuleList.FormattingEnabled = true;
            cmbIdentifyRule_RuleList.Location = new Point(5, 6);
            cmbIdentifyRule_RuleList.Margin = new Padding(5, 6, 5, 6);
            cmbIdentifyRule_RuleList.Name = "cmbIdentifyRule_RuleList";
            cmbIdentifyRule_RuleList.Size = new Size(679, 33);
            cmbIdentifyRule_RuleList.TabIndex = 0;
            cmbIdentifyRule_RuleList.SelectionChangeCommitted += CmbIdentificationRule_RuleList_SelectedIndexChanged;
            // 
            // pnlIdentifyRule_Detail
            // 
            pnlIdentifyRule_Detail.Location = new Point(7, 154);
            pnlIdentifyRule_Detail.Margin = new Padding(5, 6, 5, 6);
            pnlIdentifyRule_Detail.Name = "pnlIdentifyRule_Detail";
            pnlIdentifyRule_Detail.Size = new Size(1390, 1198);
            pnlIdentifyRule_Detail.TabIndex = 6;
            // 
            // tbpUsageRule
            // 
            tbpUsageRule.Controls.Add(pnlUsageRule_Options);
            tbpUsageRule.Controls.Add(pnlUsageRule_Detail);
            tbpUsageRule.Location = new Point(4, 34);
            tbpUsageRule.Margin = new Padding(5, 6, 5, 6);
            tbpUsageRule.Name = "tbpUsageRule";
            tbpUsageRule.Padding = new Padding(5, 6, 5, 6);
            tbpUsageRule.Size = new Size(1401, 1357);
            tbpUsageRule.TabIndex = 2;
            tbpUsageRule.Text = "Usage Rule";
            tbpUsageRule.UseVisualStyleBackColor = true;
            // 
            // pnlUsageRule_Options
            // 
            pnlUsageRule_Options.Controls.Add(cmdUsageRule_New);
            pnlUsageRule_Options.Controls.Add(cmdUsageRule_Cancel);
            pnlUsageRule_Options.Controls.Add(cmdUsageRule_Save);
            pnlUsageRule_Options.Controls.Add(txtUsageRule_DefinitionName);
            pnlUsageRule_Options.Controls.Add(cmdUsageRule_Delete);
            pnlUsageRule_Options.Controls.Add(cmdUsageRule_Edit);
            pnlUsageRule_Options.Controls.Add(cmbUsageRule_RuleList);
            pnlUsageRule_Options.Location = new Point(5, 6);
            pnlUsageRule_Options.Margin = new Padding(5, 6, 5, 6);
            pnlUsageRule_Options.Name = "pnlUsageRule_Options";
            pnlUsageRule_Options.Size = new Size(1390, 140);
            pnlUsageRule_Options.TabIndex = 3;
            // 
            // cmdUsageRule_New
            // 
            cmdUsageRule_New.BackgroundImage = ShowMe.Properties.Resources.new_icon;
            cmdUsageRule_New.BackgroundImageLayout = ImageLayout.Stretch;
            cmdUsageRule_New.Location = new Point(637, 50);
            cmdUsageRule_New.Margin = new Padding(5, 6, 5, 6);
            cmdUsageRule_New.Name = "cmdUsageRule_New";
            cmdUsageRule_New.Size = new Size(50, 58);
            cmdUsageRule_New.TabIndex = 6;
            cmdUsageRule_New.UseVisualStyleBackColor = true;
            cmdUsageRule_New.Click += CmdUsageRule_New_Click;
            // 
            // cmdUsageRule_Cancel
            // 
            cmdUsageRule_Cancel.BackgroundImage = ShowMe.Properties.Resources.cancel_icon;
            cmdUsageRule_Cancel.BackgroundImageLayout = ImageLayout.Stretch;
            cmdUsageRule_Cancel.Location = new Point(1338, 50);
            cmdUsageRule_Cancel.Margin = new Padding(5, 6, 5, 6);
            cmdUsageRule_Cancel.Name = "cmdUsageRule_Cancel";
            cmdUsageRule_Cancel.Size = new Size(48, 58);
            cmdUsageRule_Cancel.TabIndex = 5;
            cmdUsageRule_Cancel.UseVisualStyleBackColor = true;
            cmdUsageRule_Cancel.Click += CmdUsageRule_Cancel_Click;
            // 
            // cmdUsageRule_Save
            // 
            cmdUsageRule_Save.BackgroundImage = ShowMe.Properties.Resources.save_icon;
            cmdUsageRule_Save.BackgroundImageLayout = ImageLayout.Stretch;
            cmdUsageRule_Save.Location = new Point(1282, 50);
            cmdUsageRule_Save.Margin = new Padding(5, 6, 5, 6);
            cmdUsageRule_Save.Name = "cmdUsageRule_Save";
            cmdUsageRule_Save.Size = new Size(47, 58);
            cmdUsageRule_Save.TabIndex = 4;
            cmdUsageRule_Save.UseVisualStyleBackColor = true;
            cmdUsageRule_Save.Click += CmdUsageRule_Save_Click;
            // 
            // txtUsageRule_DefinitionName
            // 
            txtUsageRule_DefinitionName.Location = new Point(697, 8);
            txtUsageRule_DefinitionName.Margin = new Padding(5, 6, 5, 6);
            txtUsageRule_DefinitionName.Name = "txtUsageRule_DefinitionName";
            txtUsageRule_DefinitionName.Size = new Size(686, 31);
            txtUsageRule_DefinitionName.TabIndex = 3;
            // 
            // cmdUsageRule_Delete
            // 
            cmdUsageRule_Delete.BackgroundImage = ShowMe.Properties.Resources.delete_icon2;
            cmdUsageRule_Delete.BackgroundImageLayout = ImageLayout.Zoom;
            cmdUsageRule_Delete.Location = new Point(578, 50);
            cmdUsageRule_Delete.Margin = new Padding(5, 6, 5, 6);
            cmdUsageRule_Delete.Name = "cmdUsageRule_Delete";
            cmdUsageRule_Delete.Size = new Size(50, 58);
            cmdUsageRule_Delete.TabIndex = 2;
            cmdUsageRule_Delete.UseVisualStyleBackColor = true;
            cmdUsageRule_Delete.Click += CmdUsageRule_Delete_Click;
            // 
            // cmdUsageRule_Edit
            // 
            cmdUsageRule_Edit.BackgroundImage = ShowMe.Properties.Resources.edit_icon2;
            cmdUsageRule_Edit.BackgroundImageLayout = ImageLayout.Zoom;
            cmdUsageRule_Edit.Location = new Point(520, 50);
            cmdUsageRule_Edit.Margin = new Padding(5, 6, 5, 6);
            cmdUsageRule_Edit.Name = "cmdUsageRule_Edit";
            cmdUsageRule_Edit.Size = new Size(50, 58);
            cmdUsageRule_Edit.TabIndex = 1;
            cmdUsageRule_Edit.UseVisualStyleBackColor = true;
            cmdUsageRule_Edit.Click += CmdUsageRule_Edit_Click;
            // 
            // cmbUsageRule_RuleList
            // 
            cmbUsageRule_RuleList.FormattingEnabled = true;
            cmbUsageRule_RuleList.Location = new Point(5, 6);
            cmbUsageRule_RuleList.Margin = new Padding(5, 6, 5, 6);
            cmbUsageRule_RuleList.Name = "cmbUsageRule_RuleList";
            cmbUsageRule_RuleList.Size = new Size(679, 33);
            cmbUsageRule_RuleList.TabIndex = 0;
            cmbUsageRule_RuleList.SelectionChangeCommitted += CmbUsageRule_RuleList_SelectedIndexChanged;
            // 
            // pnlUsageRule_Detail
            // 
            pnlUsageRule_Detail.Location = new Point(5, 148);
            pnlUsageRule_Detail.Margin = new Padding(5, 6, 5, 6);
            pnlUsageRule_Detail.Name = "pnlUsageRule_Detail";
            pnlUsageRule_Detail.Size = new Size(1390, 1203);
            pnlUsageRule_Detail.TabIndex = 4;
            // 
            // tbpTestRule
            // 
            tbpTestRule.Controls.Add(cmdTestRule_TransferDiscoveredItems);
            tbpTestRule.Controls.Add(cmdTestRule_Refresh);
            tbpTestRule.Controls.Add(txtTestRule_ActivityRuleIdentifier);
            tbpTestRule.Controls.Add(label26);
            tbpTestRule.Controls.Add(dgvTestRule_TestResultData);
            tbpTestRule.Controls.Add(txtTestRule_ExecutionSequence);
            tbpTestRule.Controls.Add(label25);
            tbpTestRule.Controls.Add(txtTestRule_ActivityPlan);
            tbpTestRule.Controls.Add(label24);
            tbpTestRule.Controls.Add(txtTestRule_ParentActivity);
            tbpTestRule.Controls.Add(label23);
            tbpTestRule.Controls.Add(txtTestRule_Activity);
            tbpTestRule.Controls.Add(label22);
            tbpTestRule.Location = new Point(4, 34);
            tbpTestRule.Margin = new Padding(5, 6, 5, 6);
            tbpTestRule.Name = "tbpTestRule";
            tbpTestRule.Padding = new Padding(5, 6, 5, 6);
            tbpTestRule.Size = new Size(192, 62);
            tbpTestRule.TabIndex = 3;
            tbpTestRule.Text = "Test";
            tbpTestRule.UseVisualStyleBackColor = true;
            // 
            // cmdTestRule_TransferDiscoveredItems
            // 
            cmdTestRule_TransferDiscoveredItems.BackgroundImage = (Image)resources.GetObject("cmdTestRule_TransferDiscoveredItems.BackgroundImage");
            cmdTestRule_TransferDiscoveredItems.BackgroundImageLayout = ImageLayout.Stretch;
            cmdTestRule_TransferDiscoveredItems.Location = new Point(1162, 325);
            cmdTestRule_TransferDiscoveredItems.Margin = new Padding(5, 6, 5, 6);
            cmdTestRule_TransferDiscoveredItems.Name = "cmdTestRule_TransferDiscoveredItems";
            cmdTestRule_TransferDiscoveredItems.Size = new Size(110, 108);
            cmdTestRule_TransferDiscoveredItems.TabIndex = 18;
            cmdTestRule_TransferDiscoveredItems.UseVisualStyleBackColor = true;
            cmdTestRule_TransferDiscoveredItems.Click += CmdTestRule_TransferDiscoveredItems_Click;
            // 
            // cmdTestRule_Refresh
            // 
            cmdTestRule_Refresh.BackgroundImage = (Image)resources.GetObject("cmdTestRule_Refresh.BackgroundImage");
            cmdTestRule_Refresh.BackgroundImageLayout = ImageLayout.Stretch;
            cmdTestRule_Refresh.Location = new Point(1048, 325);
            cmdTestRule_Refresh.Margin = new Padding(5, 6, 5, 6);
            cmdTestRule_Refresh.Name = "cmdTestRule_Refresh";
            cmdTestRule_Refresh.Size = new Size(110, 108);
            cmdTestRule_Refresh.TabIndex = 17;
            cmdTestRule_Refresh.UseVisualStyleBackColor = true;
            cmdTestRule_Refresh.Click += CmdTestRule_Refresh_Click;
            // 
            // txtTestRule_ActivityRuleIdentifier
            // 
            txtTestRule_ActivityRuleIdentifier.Enabled = false;
            txtTestRule_ActivityRuleIdentifier.Location = new Point(218, 248);
            txtTestRule_ActivityRuleIdentifier.Margin = new Padding(5, 6, 5, 6);
            txtTestRule_ActivityRuleIdentifier.Name = "txtTestRule_ActivityRuleIdentifier";
            txtTestRule_ActivityRuleIdentifier.Size = new Size(229, 31);
            txtTestRule_ActivityRuleIdentifier.TabIndex = 16;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(25, 254);
            label26.Margin = new Padding(5, 0, 5, 0);
            label26.Name = "label26";
            label26.Size = new Size(193, 25);
            label26.TabIndex = 15;
            label26.Text = "Activity Rule Identifier: ";
            // 
            // dgvTestRule_TestResultData
            // 
            dgvTestRule_TestResultData.AllowUserToAddRows = false;
            dgvTestRule_TestResultData.AllowUserToDeleteRows = false;
            dgvTestRule_TestResultData.BackgroundColor = SystemColors.Window;
            dgvTestRule_TestResultData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTestRule_TestResultData.Location = new Point(23, 433);
            dgvTestRule_TestResultData.Margin = new Padding(5, 6, 5, 6);
            dgvTestRule_TestResultData.Name = "dgvTestRule_TestResultData";
            dgvTestRule_TestResultData.RowHeadersVisible = false;
            dgvTestRule_TestResultData.RowHeadersWidth = 62;
            dgvTestRule_TestResultData.ShowEditingIcon = false;
            dgvTestRule_TestResultData.Size = new Size(1248, 1396);
            dgvTestRule_TestResultData.TabIndex = 14;
            // 
            // txtTestRule_ExecutionSequence
            // 
            txtTestRule_ExecutionSequence.Enabled = false;
            txtTestRule_ExecutionSequence.Location = new Point(218, 319);
            txtTestRule_ExecutionSequence.Margin = new Padding(5, 6, 5, 6);
            txtTestRule_ExecutionSequence.Name = "txtTestRule_ExecutionSequence";
            txtTestRule_ExecutionSequence.Size = new Size(229, 31);
            txtTestRule_ExecutionSequence.TabIndex = 7;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(25, 325);
            label25.Margin = new Padding(5, 0, 5, 0);
            label25.Name = "label25";
            label25.Size = new Size(177, 25);
            label25.TabIndex = 6;
            label25.Text = "Execution Sequence: ";
            // 
            // txtTestRule_ActivityPlan
            // 
            txtTestRule_ActivityPlan.Enabled = false;
            txtTestRule_ActivityPlan.Location = new Point(218, 38);
            txtTestRule_ActivityPlan.Margin = new Padding(5, 6, 5, 6);
            txtTestRule_ActivityPlan.Name = "txtTestRule_ActivityPlan";
            txtTestRule_ActivityPlan.Size = new Size(229, 31);
            txtTestRule_ActivityPlan.TabIndex = 5;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new Point(25, 44);
            label24.Margin = new Padding(5, 0, 5, 0);
            label24.Name = "label24";
            label24.Size = new Size(159, 25);
            label24.TabIndex = 4;
            label24.Text = "Activity Execution: ";
            // 
            // txtTestRule_ParentActivity
            // 
            txtTestRule_ParentActivity.Enabled = false;
            txtTestRule_ParentActivity.Location = new Point(218, 175);
            txtTestRule_ParentActivity.Margin = new Padding(5, 6, 5, 6);
            txtTestRule_ParentActivity.Name = "txtTestRule_ParentActivity";
            txtTestRule_ParentActivity.Size = new Size(229, 31);
            txtTestRule_ParentActivity.TabIndex = 3;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(25, 181);
            label23.Margin = new Padding(5, 0, 5, 0);
            label23.Name = "label23";
            label23.Size = new Size(133, 25);
            label23.TabIndex = 2;
            label23.Text = "Parent Activity: ";
            // 
            // txtTestRule_Activity
            // 
            txtTestRule_Activity.Enabled = false;
            txtTestRule_Activity.Location = new Point(218, 108);
            txtTestRule_Activity.Margin = new Padding(5, 6, 5, 6);
            txtTestRule_Activity.Name = "txtTestRule_Activity";
            txtTestRule_Activity.Size = new Size(229, 31);
            txtTestRule_Activity.TabIndex = 1;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(25, 113);
            label22.Margin = new Padding(5, 0, 5, 0);
            label22.Name = "label22";
            label22.Size = new Size(79, 25);
            label22.TabIndex = 0;
            label22.Text = "Activity: ";
            // 
            // cmdClose
            // 
            cmdClose.Location = new Point(1274, 1500);
            cmdClose.Margin = new Padding(5, 6, 5, 6);
            cmdClose.Name = "cmdClose";
            cmdClose.Size = new Size(133, 113);
            cmdClose.TabIndex = 1;
            cmdClose.Text = "Close";
            cmdClose.UseVisualStyleBackColor = true;
            cmdClose.Click += CmdClose_Click;
            // 
            // cmbElementRule
            // 
            cmbElementRule.FormattingEnabled = true;
            cmbElementRule.Location = new Point(20, 50);
            cmbElementRule.Margin = new Padding(5, 6, 5, 6);
            cmbElementRule.Name = "cmbElementRule";
            cmbElementRule.Size = new Size(1391, 33);
            cmbElementRule.TabIndex = 2;
            cmbElementRule.SelectionChangeCommitted += cmbElementRule_SelectionChangeCommitted;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, executionToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(10, 4, 0, 4);
            menuStrip1.Size = new Size(1430, 37);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newToolStripMenuItem, saveToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(54, 29);
            fileToolStripMenuItem.Text = "File";
            // 
            // newToolStripMenuItem
            // 
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.Size = new Size(151, 34);
            newToolStripMenuItem.Text = "New";
            newToolStripMenuItem.Click += NewToolStripMenuItem_Click;
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(151, 34);
            saveToolStripMenuItem.Text = "Save";
            saveToolStripMenuItem.Click += SaveToolStripMenuItem_Click;
            // 
            // executionToolStripMenuItem
            // 
            executionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { testRuleToolStripMenuItem });
            executionToolStripMenuItem.Name = "executionToolStripMenuItem";
            executionToolStripMenuItem.Size = new Size(103, 29);
            executionToolStripMenuItem.Text = "Execution";
            // 
            // testRuleToolStripMenuItem
            // 
            testRuleToolStripMenuItem.Name = "testRuleToolStripMenuItem";
            testRuleToolStripMenuItem.Size = new Size(183, 34);
            testRuleToolStripMenuItem.Text = "Test Rule";
            testRuleToolStripMenuItem.Click += TestRuleToolStripMenuItem_Click;
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.Controls.Add(lblErrorMessage);
            panel1.Controls.Add(lblMessage);
            panel1.Location = new Point(6, 1505);
            panel1.Margin = new Padding(5, 6, 5, 6);
            panel1.Name = "panel1";
            panel1.Size = new Size(1262, 108);
            panel1.TabIndex = 28;
            // 
            // lblErrorMessage
            // 
            lblErrorMessage.AutoSize = true;
            lblErrorMessage.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblErrorMessage.ForeColor = Color.Red;
            lblErrorMessage.Location = new Point(17, 2);
            lblErrorMessage.Margin = new Padding(5, 0, 5, 0);
            lblErrorMessage.Name = "lblErrorMessage";
            lblErrorMessage.Size = new Size(207, 29);
            lblErrorMessage.TabIndex = 28;
            lblErrorMessage.Text = "lblErrorMessage";
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMessage.ForeColor = Color.Blue;
            lblMessage.Location = new Point(10, 2);
            lblMessage.Margin = new Padding(5, 0, 5, 0);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(148, 29);
            lblMessage.TabIndex = 27;
            lblMessage.Text = "lblMessage";
            // 
            // panel2
            // 
            panel2.Location = new Point(14, 30);
            panel2.Name = "panel2";
            panel2.Size = new Size(793, 877);
            panel2.TabIndex = 16;
            // 
            // dlgElementRuleDefinition
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1430, 1611);
            Controls.Add(panel1);
            Controls.Add(cmbElementRule);
            Controls.Add(cmdClose);
            Controls.Add(tbcMain);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(5, 6, 5, 6);
            Name = "dlgElementRuleDefinition";
            Text = "Element Rule Definition";
            tbcMain.ResumeLayout(false);
            tbpFindRule.ResumeLayout(false);
            tbpIdentifyRule.ResumeLayout(false);
            pnlIdentifyRule_Options.ResumeLayout(false);
            pnlIdentifyRule_Options.PerformLayout();
            tbpUsageRule.ResumeLayout(false);
            pnlUsageRule_Options.ResumeLayout(false);
            pnlUsageRule_Options.PerformLayout();
            tbpTestRule.ResumeLayout(false);
            tbpTestRule.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTestRule_TestResultData).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TabControl tbcMain;
        private System.Windows.Forms.TabPage tbpIdentifyRule;
        private System.Windows.Forms.TabPage tbpUsageRule;
        private System.Windows.Forms.Button cmdClose;
        private System.Windows.Forms.ComboBox cmbElementRule;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblErrorMessage;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.TabPage tbpTestRule;
        private System.Windows.Forms.TextBox txtTestRule_ExecutionSequence;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtTestRule_ActivityPlan;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox txtTestRule_ParentActivity;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtTestRule_Activity;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox txtTestRule_ActivityRuleIdentifier;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.DataGridView dgvTestRule_TestResultData;
        private System.Windows.Forms.Button cmdTestRule_Refresh;
        private System.Windows.Forms.Button cmdTestRule_TransferDiscoveredItems;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TabPage tbpFindRule;
        private User_Controls.ucElementInteraction uceiFindRule;
        private System.Windows.Forms.ToolStripMenuItem executionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem testRuleToolStripMenuItem;
        private System.Windows.Forms.Panel pnlUsageRule_Options;
        private System.Windows.Forms.Button cmdUsageRule_New;
        private System.Windows.Forms.Button cmdUsageRule_Cancel;
        private System.Windows.Forms.Button cmdUsageRule_Save;
        private System.Windows.Forms.TextBox txtUsageRule_DefinitionName;
        private System.Windows.Forms.Button cmdUsageRule_Delete;
        private System.Windows.Forms.Button cmdUsageRule_Edit;
        private System.Windows.Forms.ComboBox cmbUsageRule_RuleList;
        private System.Windows.Forms.Panel pnlUsageRule_Detail;
        private System.Windows.Forms.Panel pnlIdentifyRule_Options;
        private System.Windows.Forms.Button cmdIdentifyRule_New;
        private System.Windows.Forms.Button cmdIdentifyRule_Cancel;
        private System.Windows.Forms.Button cmdIdentifyRule_Save;
        private System.Windows.Forms.TextBox txtIdentifyRule_DefinitionName;
        private System.Windows.Forms.Button cmdIdentifyRule_Delete;
        private System.Windows.Forms.Button cmdIdentifyRule_Edit;
        private System.Windows.Forms.ComboBox cmbIdentifyRule_RuleList;
        private System.Windows.Forms.Panel pnlIdentifyRule_Detail;
    }
}
