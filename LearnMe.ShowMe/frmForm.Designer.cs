namespace LearnMe
{
    partial class frmForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmForm));
            this.mnsTopMenu = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newActivityPlanToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.executionTraceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblErrorMessage = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.pnlDebugToolbar = new System.Windows.Forms.Panel();
            this.chkDebug_StrategicPause = new System.Windows.Forms.CheckBox();
            this.cmdDebug_ResetLatency = new System.Windows.Forms.Button();
            this.cmdDebug_DecreaseLatency = new System.Windows.Forms.Button();
            this.cmdDebug_IncreaseLatency = new System.Windows.Forms.Button();
            this.lblDebug_Latency = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmdDebug_Stop = new System.Windows.Forms.Button();
            this.cmdDebug_Resume = new System.Windows.Forms.Button();
            this.cmdDebug_Pause = new System.Windows.Forms.Button();
            this.lblNormalMessage = new System.Windows.Forms.Label();
            this.tbpAdmin = new System.Windows.Forms.TabPage();
            this.ucAdmin1 = new LearnMe.User_Controls.ucAdmin();
            this.tbpActivityPlan = new System.Windows.Forms.TabPage();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbProject = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbcOptions = new System.Windows.Forms.TabControl();
            this.tbpOptions_Config = new System.Windows.Forms.TabPage();
            this.ucacActivity = new LearnMe.User_Controls.ucActivity();
            this.tbpOptions_Execution = new System.Windows.Forms.TabPage();
            this.tbcExecution = new System.Windows.Forms.TabControl();
            this.tbpExecution_Mission = new System.Windows.Forms.TabPage();
            this.ucMission_ExecutionStepListView = new LearnMe.User_Controls.ucExecutionStepListView();
            this.tbpExecution_Activity = new System.Windows.Forms.TabPage();
            this.pnlResults = new System.Windows.Forms.Panel();
            this.cmdActivityPlan_Refresh = new System.Windows.Forms.Button();
            this.pnlActivityList = new System.Windows.Forms.Panel();
            this.cctvActivityList = new LearnMe.Custom_Controls.ccCustomTreeView();
            this.pnlActivityPlanConfig = new System.Windows.Forms.Panel();
            this.ucecExecutionConfig = new LearnMe.User_Controls.ucExecutionConfig();
            this.cmdLaunch = new System.Windows.Forms.Button();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.cmbActivityPlan = new System.Windows.Forms.ComboBox();
            this.tbcMain = new System.Windows.Forms.TabControl();
            this.tbpCapture = new System.Windows.Forms.TabPage();
            this.ucCapture1 = new LearnMe.User_Controls.ucCapture();
            this.mnsTopMenu.SuspendLayout();
            this.pnlDebugToolbar.SuspendLayout();
            this.tbpAdmin.SuspendLayout();
            this.tbpActivityPlan.SuspendLayout();
            this.tbcOptions.SuspendLayout();
            this.tbpOptions_Config.SuspendLayout();
            this.tbpOptions_Execution.SuspendLayout();
            this.tbcExecution.SuspendLayout();
            this.tbpExecution_Mission.SuspendLayout();
            this.tbpExecution_Activity.SuspendLayout();
            this.pnlActivityList.SuspendLayout();
            this.pnlActivityPlanConfig.SuspendLayout();
            this.tbcMain.SuspendLayout();
            this.tbpCapture.SuspendLayout();
            this.SuspendLayout();
            // 
            // mnsTopMenu
            // 
            this.mnsTopMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.viewToolStripMenuItem});
            this.mnsTopMenu.Location = new System.Drawing.Point(0, 0);
            this.mnsTopMenu.Name = "mnsTopMenu";
            this.mnsTopMenu.Size = new System.Drawing.Size(2174, 24);
            this.mnsTopMenu.TabIndex = 0;
            this.mnsTopMenu.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newActivityPlanToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.toolStripSeparator1,
            this.deleteToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // newActivityPlanToolStripMenuItem
            // 
            this.newActivityPlanToolStripMenuItem.Name = "newActivityPlanToolStripMenuItem";
            this.newActivityPlanToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
            this.newActivityPlanToolStripMenuItem.Text = "New Mission";
            this.newActivityPlanToolStripMenuItem.Click += new System.EventHandler(this.NewActivityPlanToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.SaveToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(139, 6);
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
            this.deleteToolStripMenuItem.Text = "Delete";
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.executionTraceToolStripMenuItem});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.viewToolStripMenuItem.Text = "View";
            // 
            // executionTraceToolStripMenuItem
            // 
            this.executionTraceToolStripMenuItem.Name = "executionTraceToolStripMenuItem";
            this.executionTraceToolStripMenuItem.Size = new System.Drawing.Size(156, 22);
            this.executionTraceToolStripMenuItem.Text = "Execution Trace";
            // 
            // lblErrorMessage
            // 
            this.lblErrorMessage.AutoSize = true;
            this.lblErrorMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblErrorMessage.ForeColor = System.Drawing.Color.DarkRed;
            this.lblErrorMessage.Location = new System.Drawing.Point(1, 1107);
            this.lblErrorMessage.Name = "lblErrorMessage";
            this.lblErrorMessage.Size = new System.Drawing.Size(132, 18);
            this.lblErrorMessage.TabIndex = 2;
            this.lblErrorMessage.Text = "lblErrorMessage";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(97, 15);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(1673, 21);
            this.comboBox1.TabIndex = 5;
            // 
            // pnlDebugToolbar
            // 
            this.pnlDebugToolbar.Controls.Add(this.chkDebug_StrategicPause);
            this.pnlDebugToolbar.Controls.Add(this.cmdDebug_ResetLatency);
            this.pnlDebugToolbar.Controls.Add(this.cmdDebug_DecreaseLatency);
            this.pnlDebugToolbar.Controls.Add(this.cmdDebug_IncreaseLatency);
            this.pnlDebugToolbar.Controls.Add(this.lblDebug_Latency);
            this.pnlDebugToolbar.Controls.Add(this.label4);
            this.pnlDebugToolbar.Controls.Add(this.cmdDebug_Stop);
            this.pnlDebugToolbar.Controls.Add(this.cmdDebug_Resume);
            this.pnlDebugToolbar.Controls.Add(this.cmdDebug_Pause);
            this.pnlDebugToolbar.Location = new System.Drawing.Point(1679, 12);
            this.pnlDebugToolbar.Name = "pnlDebugToolbar";
            this.pnlDebugToolbar.Size = new System.Drawing.Size(491, 35);
            this.pnlDebugToolbar.TabIndex = 4;
            // 
            // chkDebug_StrategicPause
            // 
            this.chkDebug_StrategicPause.AutoSize = true;
            this.chkDebug_StrategicPause.Location = new System.Drawing.Point(57, 13);
            this.chkDebug_StrategicPause.Name = "chkDebug_StrategicPause";
            this.chkDebug_StrategicPause.Size = new System.Drawing.Size(101, 17);
            this.chkDebug_StrategicPause.TabIndex = 8;
            this.chkDebug_StrategicPause.Text = "Strategic Pause";
            this.chkDebug_StrategicPause.UseVisualStyleBackColor = true;
            this.chkDebug_StrategicPause.CheckedChanged += new System.EventHandler(this.chkStrategicPause_CheckedChanged);
            // 
            // cmdDebug_ResetLatency
            // 
            this.cmdDebug_ResetLatency.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.cancel_icon;
            this.cmdDebug_ResetLatency.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdDebug_ResetLatency.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.cmdDebug_ResetLatency.Location = new System.Drawing.Point(455, 7);
            this.cmdDebug_ResetLatency.Name = "cmdDebug_ResetLatency";
            this.cmdDebug_ResetLatency.Size = new System.Drawing.Size(28, 24);
            this.cmdDebug_ResetLatency.TabIndex = 7;
            this.cmdDebug_ResetLatency.UseVisualStyleBackColor = true;
            this.cmdDebug_ResetLatency.Click += new System.EventHandler(this.cmdDebug_ResetLatency_Click);
            // 
            // cmdDebug_DecreaseLatency
            // 
            this.cmdDebug_DecreaseLatency.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.arrow_down1;
            this.cmdDebug_DecreaseLatency.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdDebug_DecreaseLatency.Location = new System.Drawing.Point(422, 7);
            this.cmdDebug_DecreaseLatency.Name = "cmdDebug_DecreaseLatency";
            this.cmdDebug_DecreaseLatency.Size = new System.Drawing.Size(28, 24);
            this.cmdDebug_DecreaseLatency.TabIndex = 6;
            this.cmdDebug_DecreaseLatency.UseVisualStyleBackColor = true;
            this.cmdDebug_DecreaseLatency.Click += new System.EventHandler(this.cmdDecreaseLatency_Click);
            // 
            // cmdDebug_IncreaseLatency
            // 
            this.cmdDebug_IncreaseLatency.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.arrow_up1;
            this.cmdDebug_IncreaseLatency.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdDebug_IncreaseLatency.Location = new System.Drawing.Point(389, 7);
            this.cmdDebug_IncreaseLatency.Name = "cmdDebug_IncreaseLatency";
            this.cmdDebug_IncreaseLatency.Size = new System.Drawing.Size(28, 24);
            this.cmdDebug_IncreaseLatency.TabIndex = 5;
            this.cmdDebug_IncreaseLatency.UseVisualStyleBackColor = true;
            this.cmdDebug_IncreaseLatency.Click += new System.EventHandler(this.cmdIncreaseLatency_Click);
            // 
            // lblDebug_Latency
            // 
            this.lblDebug_Latency.AutoSize = true;
            this.lblDebug_Latency.Location = new System.Drawing.Point(328, 12);
            this.lblDebug_Latency.Name = "lblDebug_Latency";
            this.lblDebug_Latency.Size = new System.Drawing.Size(55, 13);
            this.lblDebug_Latency.TabIndex = 4;
            this.lblDebug_Latency.Text = "lblLatency";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(281, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Latency: ";
            // 
            // cmdDebug_Stop
            // 
            this.cmdDebug_Stop.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.debug_stop;
            this.cmdDebug_Stop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdDebug_Stop.Location = new System.Drawing.Point(247, 3);
            this.cmdDebug_Stop.Name = "cmdDebug_Stop";
            this.cmdDebug_Stop.Size = new System.Drawing.Size(30, 30);
            this.cmdDebug_Stop.TabIndex = 2;
            this.cmdDebug_Stop.UseVisualStyleBackColor = true;
            this.cmdDebug_Stop.Click += new System.EventHandler(this.cmdDebug_Stop_Click);
            // 
            // cmdDebug_Resume
            // 
            this.cmdDebug_Resume.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.debug_resume;
            this.cmdDebug_Resume.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdDebug_Resume.Location = new System.Drawing.Point(207, 3);
            this.cmdDebug_Resume.Name = "cmdDebug_Resume";
            this.cmdDebug_Resume.Size = new System.Drawing.Size(30, 30);
            this.cmdDebug_Resume.TabIndex = 1;
            this.cmdDebug_Resume.UseVisualStyleBackColor = true;
            this.cmdDebug_Resume.Click += new System.EventHandler(this.CmdDebug_Resume_Click);
            // 
            // cmdDebug_Pause
            // 
            this.cmdDebug_Pause.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.debug_pause;
            this.cmdDebug_Pause.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdDebug_Pause.Location = new System.Drawing.Point(168, 3);
            this.cmdDebug_Pause.Name = "cmdDebug_Pause";
            this.cmdDebug_Pause.Size = new System.Drawing.Size(30, 30);
            this.cmdDebug_Pause.TabIndex = 0;
            this.cmdDebug_Pause.UseVisualStyleBackColor = true;
            this.cmdDebug_Pause.Click += new System.EventHandler(this.CmdDebug_Pause_Click);
            // 
            // lblNormalMessage
            // 
            this.lblNormalMessage.AutoSize = true;
            this.lblNormalMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNormalMessage.Location = new System.Drawing.Point(-3, 1107);
            this.lblNormalMessage.Name = "lblNormalMessage";
            this.lblNormalMessage.Size = new System.Drawing.Size(148, 18);
            this.lblNormalMessage.TabIndex = 5;
            this.lblNormalMessage.Text = "lblNormalMessage";
            // 
            // tbpAdmin
            // 
            this.tbpAdmin.Controls.Add(this.ucAdmin1);
            this.tbpAdmin.Location = new System.Drawing.Point(4, 22);
            this.tbpAdmin.Name = "tbpAdmin";
            this.tbpAdmin.Padding = new System.Windows.Forms.Padding(3);
            this.tbpAdmin.Size = new System.Drawing.Size(2166, 1049);
            this.tbpAdmin.TabIndex = 1;
            this.tbpAdmin.Text = "Admin";
            this.tbpAdmin.UseVisualStyleBackColor = true;
            // 
            // ucAdmin1
            // 
            this.ucAdmin1.Location = new System.Drawing.Point(5, 4);
            this.ucAdmin1.Name = "ucAdmin1";
            this.ucAdmin1.Size = new System.Drawing.Size(2149, 988);
            this.ucAdmin1.TabIndex = 0;
            // 
            // tbpActivityPlan
            // 
            this.tbpActivityPlan.Controls.Add(this.label2);
            this.tbpActivityPlan.Controls.Add(this.cmbProject);
            this.tbpActivityPlan.Controls.Add(this.label1);
            this.tbpActivityPlan.Controls.Add(this.tbcOptions);
            this.tbpActivityPlan.Controls.Add(this.cmdActivityPlan_Refresh);
            this.tbpActivityPlan.Controls.Add(this.pnlActivityList);
            this.tbpActivityPlan.Controls.Add(this.pnlActivityPlanConfig);
            this.tbpActivityPlan.Controls.Add(this.cmbActivityPlan);
            this.tbpActivityPlan.Location = new System.Drawing.Point(4, 22);
            this.tbpActivityPlan.Name = "tbpActivityPlan";
            this.tbpActivityPlan.Padding = new System.Windows.Forms.Padding(3);
            this.tbpActivityPlan.Size = new System.Drawing.Size(2166, 1049);
            this.tbpActivityPlan.TabIndex = 0;
            this.tbpActivityPlan.Text = "Activity Execution";
            this.tbpActivityPlan.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Project :";
            // 
            // cmbProject
            // 
            this.cmbProject.FormattingEnabled = true;
            this.cmbProject.Location = new System.Drawing.Point(56, 24);
            this.cmbProject.Name = "cmbProject";
            this.cmbProject.Size = new System.Drawing.Size(663, 21);
            this.cmbProject.TabIndex = 10;
            this.cmbProject.SelectionChangeCommitted += new System.EventHandler(this.cmbProject_SelectionChangeCommitted);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(802, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Plan :";
            // 
            // tbcOptions
            // 
            this.tbcOptions.Controls.Add(this.tbpOptions_Config);
            this.tbcOptions.Controls.Add(this.tbpOptions_Execution);
            this.tbcOptions.Location = new System.Drawing.Point(524, 201);
            this.tbcOptions.Name = "tbcOptions";
            this.tbcOptions.SelectedIndex = 0;
            this.tbcOptions.Size = new System.Drawing.Size(1639, 842);
            this.tbcOptions.TabIndex = 8;
            // 
            // tbpOptions_Config
            // 
            this.tbpOptions_Config.BackColor = System.Drawing.SystemColors.Control;
            this.tbpOptions_Config.Controls.Add(this.ucacActivity);
            this.tbpOptions_Config.Location = new System.Drawing.Point(4, 22);
            this.tbpOptions_Config.Name = "tbpOptions_Config";
            this.tbpOptions_Config.Padding = new System.Windows.Forms.Padding(3);
            this.tbpOptions_Config.Size = new System.Drawing.Size(1631, 816);
            this.tbpOptions_Config.TabIndex = 0;
            this.tbpOptions_Config.Text = "Config";
            // 
            // ucacActivity
            // 
            this.ucacActivity.BackColor = System.Drawing.SystemColors.Control;
            this.ucacActivity.Location = new System.Drawing.Point(5, 3);
            this.ucacActivity.Name = "ucacActivity";
            this.ucacActivity.Size = new System.Drawing.Size(1628, 800);
            this.ucacActivity.TabIndex = 0;
            this.ucacActivity.Load += new System.EventHandler(this.ucacActivity_Load);
            // 
            // tbpOptions_Execution
            // 
            this.tbpOptions_Execution.Controls.Add(this.tbcExecution);
            this.tbpOptions_Execution.Location = new System.Drawing.Point(4, 22);
            this.tbpOptions_Execution.Name = "tbpOptions_Execution";
            this.tbpOptions_Execution.Padding = new System.Windows.Forms.Padding(3);
            this.tbpOptions_Execution.Size = new System.Drawing.Size(1631, 816);
            this.tbpOptions_Execution.TabIndex = 1;
            this.tbpOptions_Execution.Text = "Execution";
            this.tbpOptions_Execution.UseVisualStyleBackColor = true;
            // 
            // tbcExecution
            // 
            this.tbcExecution.Controls.Add(this.tbpExecution_Mission);
            this.tbcExecution.Controls.Add(this.tbpExecution_Activity);
            this.tbcExecution.Location = new System.Drawing.Point(5, 5);
            this.tbcExecution.Name = "tbcExecution";
            this.tbcExecution.SelectedIndex = 0;
            this.tbcExecution.Size = new System.Drawing.Size(1398, 758);
            this.tbcExecution.TabIndex = 26;
            // 
            // tbpExecution_Mission
            // 
            this.tbpExecution_Mission.Controls.Add(this.ucMission_ExecutionStepListView);
            this.tbpExecution_Mission.Location = new System.Drawing.Point(4, 22);
            this.tbpExecution_Mission.Name = "tbpExecution_Mission";
            this.tbpExecution_Mission.Padding = new System.Windows.Forms.Padding(3);
            this.tbpExecution_Mission.Size = new System.Drawing.Size(1390, 732);
            this.tbpExecution_Mission.TabIndex = 0;
            this.tbpExecution_Mission.Text = "Whole Mission";
            this.tbpExecution_Mission.UseVisualStyleBackColor = true;
            // 
            // ucMission_ExecutionStepListView
            // 
            this.ucMission_ExecutionStepListView.Location = new System.Drawing.Point(1, 1);
            this.ucMission_ExecutionStepListView.Name = "ucMission_ExecutionStepListView";
            this.ucMission_ExecutionStepListView.Size = new System.Drawing.Size(1378, 720);
            this.ucMission_ExecutionStepListView.TabIndex = 0;
            // 
            // tbpExecution_Activity
            // 
            this.tbpExecution_Activity.Controls.Add(this.pnlResults);
            this.tbpExecution_Activity.Location = new System.Drawing.Point(4, 22);
            this.tbpExecution_Activity.Name = "tbpExecution_Activity";
            this.tbpExecution_Activity.Padding = new System.Windows.Forms.Padding(3);
            this.tbpExecution_Activity.Size = new System.Drawing.Size(1390, 732);
            this.tbpExecution_Activity.TabIndex = 1;
            this.tbpExecution_Activity.Text = "Activity";
            this.tbpExecution_Activity.UseVisualStyleBackColor = true;
            // 
            // pnlResults
            // 
            this.pnlResults.Location = new System.Drawing.Point(8, 6);
            this.pnlResults.Name = "pnlResults";
            this.pnlResults.Size = new System.Drawing.Size(1376, 720);
            this.pnlResults.TabIndex = 25;
            // 
            // cmdActivityPlan_Refresh
            // 
            this.cmdActivityPlan_Refresh.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.reload;
            this.cmdActivityPlan_Refresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdActivityPlan_Refresh.Location = new System.Drawing.Point(1984, 22);
            this.cmdActivityPlan_Refresh.Name = "cmdActivityPlan_Refresh";
            this.cmdActivityPlan_Refresh.Size = new System.Drawing.Size(24, 23);
            this.cmdActivityPlan_Refresh.TabIndex = 7;
            this.cmdActivityPlan_Refresh.UseVisualStyleBackColor = true;
            this.cmdActivityPlan_Refresh.Click += new System.EventHandler(this.CmdActivityPlan_Refresh_Click);
            // 
            // pnlActivityList
            // 
            this.pnlActivityList.Controls.Add(this.cctvActivityList);
            this.pnlActivityList.Location = new System.Drawing.Point(8, 201);
            this.pnlActivityList.Name = "pnlActivityList";
            this.pnlActivityList.Size = new System.Drawing.Size(510, 842);
            this.pnlActivityList.TabIndex = 5;
            // 
            // cctvActivityList
            // 
            this.cctvActivityList.Location = new System.Drawing.Point(4, 5);
            this.cctvActivityList.Name = "cctvActivityList";
            this.cctvActivityList.Size = new System.Drawing.Size(498, 529);
            this.cctvActivityList.TabIndex = 0;
            // 
            // pnlActivityPlanConfig
            // 
            this.pnlActivityPlanConfig.Controls.Add(this.ucecExecutionConfig);
            this.pnlActivityPlanConfig.Controls.Add(this.cmdLaunch);
            this.pnlActivityPlanConfig.Controls.Add(this.treeView1);
            this.pnlActivityPlanConfig.Location = new System.Drawing.Point(7, 48);
            this.pnlActivityPlanConfig.Name = "pnlActivityPlanConfig";
            this.pnlActivityPlanConfig.Size = new System.Drawing.Size(2000, 147);
            this.pnlActivityPlanConfig.TabIndex = 4;
            // 
            // ucecExecutionConfig
            // 
            this.ucecExecutionConfig.Location = new System.Drawing.Point(7, 12);
            this.ucecExecutionConfig.Name = "ucecExecutionConfig";
            this.ucecExecutionConfig.Size = new System.Drawing.Size(1851, 110);
            this.ucecExecutionConfig.TabIndex = 2;
            // 
            // cmdLaunch
            // 
            this.cmdLaunch.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("cmdLaunch.BackgroundImage")));
            this.cmdLaunch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdLaunch.FlatAppearance.BorderSize = 0;
            this.cmdLaunch.Location = new System.Drawing.Point(1875, 12);
            this.cmdLaunch.Name = "cmdLaunch";
            this.cmdLaunch.Size = new System.Drawing.Size(82, 113);
            this.cmdLaunch.TabIndex = 1;
            this.cmdLaunch.UseVisualStyleBackColor = true;
            this.cmdLaunch.Click += new System.EventHandler(this.CmdLaunch_Click);
            // 
            // treeView1
            // 
            this.treeView1.Location = new System.Drawing.Point(7, 147);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(967, 704);
            this.treeView1.TabIndex = 0;
            // 
            // cmbActivityPlan
            // 
            this.cmbActivityPlan.FormattingEnabled = true;
            this.cmbActivityPlan.Location = new System.Drawing.Point(840, 24);
            this.cmbActivityPlan.Name = "cmbActivityPlan";
            this.cmbActivityPlan.Size = new System.Drawing.Size(1138, 21);
            this.cmbActivityPlan.TabIndex = 3;
            this.cmbActivityPlan.SelectionChangeCommitted += new System.EventHandler(this.CmbActivityPlan_SelectedIndexChanged);
            // 
            // tbcMain
            // 
            this.tbcMain.Controls.Add(this.tbpActivityPlan);
            this.tbcMain.Controls.Add(this.tbpCapture);
            this.tbcMain.Controls.Add(this.tbpAdmin);
            this.tbcMain.Location = new System.Drawing.Point(0, 29);
            this.tbcMain.Name = "tbcMain";
            this.tbcMain.SelectedIndex = 0;
            this.tbcMain.Size = new System.Drawing.Size(2174, 1075);
            this.tbcMain.TabIndex = 3;
            this.tbcMain.SelectedIndexChanged += new System.EventHandler(this.TbcMain_SelectedIndexChanged);
            // 
            // tbpCapture
            // 
            this.tbpCapture.Controls.Add(this.ucCapture1);
            this.tbpCapture.Location = new System.Drawing.Point(4, 22);
            this.tbpCapture.Name = "tbpCapture";
            this.tbpCapture.Padding = new System.Windows.Forms.Padding(3);
            this.tbpCapture.Size = new System.Drawing.Size(2166, 1049);
            this.tbpCapture.TabIndex = 2;
            this.tbpCapture.Text = "Capture";
            this.tbpCapture.UseVisualStyleBackColor = true;
            // 
            // ucCapture1
            // 
            this.ucCapture1.Location = new System.Drawing.Point(8, 6);
            this.ucCapture1.Name = "ucCapture1";
            this.ucCapture1.Size = new System.Drawing.Size(1433, 967);
            this.ucCapture1.TabIndex = 0;
            // 
            // frmForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2174, 1172);
            this.Controls.Add(this.lblNormalMessage);
            this.Controls.Add(this.pnlDebugToolbar);
            this.Controls.Add(this.tbcMain);
            this.Controls.Add(this.lblErrorMessage);
            this.Controls.Add(this.mnsTopMenu);
            this.DoubleBuffered = true;
            this.MainMenuStrip = this.mnsTopMenu;
            this.Name = "frmForm";
            this.Text = "LearnMe";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmForm_FormClosing);
            this.mnsTopMenu.ResumeLayout(false);
            this.mnsTopMenu.PerformLayout();
            this.pnlDebugToolbar.ResumeLayout(false);
            this.pnlDebugToolbar.PerformLayout();
            this.tbpAdmin.ResumeLayout(false);
            this.tbpActivityPlan.ResumeLayout(false);
            this.tbpActivityPlan.PerformLayout();
            this.tbcOptions.ResumeLayout(false);
            this.tbpOptions_Config.ResumeLayout(false);
            this.tbpOptions_Execution.ResumeLayout(false);
            this.tbcExecution.ResumeLayout(false);
            this.tbpExecution_Mission.ResumeLayout(false);
            this.tbpExecution_Activity.ResumeLayout(false);
            this.pnlActivityList.ResumeLayout(false);
            this.pnlActivityPlanConfig.ResumeLayout(false);
            this.tbcMain.ResumeLayout(false);
            this.tbpCapture.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnsTopMenu;
        private System.Windows.Forms.Label lblErrorMessage;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newActivityPlanToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem executionTraceToolStripMenuItem;
        private System.Windows.Forms.Panel pnlDebugToolbar;
        private System.Windows.Forms.Button cmdDebug_Pause;
        private System.Windows.Forms.Button cmdDebug_Stop;
        private System.Windows.Forms.Button cmdDebug_Resume;
        private System.Windows.Forms.Label lblNormalMessage;
        private System.Windows.Forms.Button cmdDebug_ResetLatency;
        private System.Windows.Forms.Button cmdDebug_DecreaseLatency;
        private System.Windows.Forms.Button cmdDebug_IncreaseLatency;
        private System.Windows.Forms.Label lblDebug_Latency;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox chkDebug_StrategicPause;
        private System.Windows.Forms.TabPage tbpAdmin;
        private System.Windows.Forms.TabPage tbpActivityPlan;
        private System.Windows.Forms.TabControl tbcOptions;
        private System.Windows.Forms.TabPage tbpOptions_Config;
        private User_Controls.ucActivity ucacActivity;
        private System.Windows.Forms.TabPage tbpOptions_Execution;
        private System.Windows.Forms.TabControl tbcExecution;
        private System.Windows.Forms.TabPage tbpExecution_Mission;
        private User_Controls.ucExecutionStepListView ucMission_ExecutionStepListView;
        private System.Windows.Forms.TabPage tbpExecution_Activity;
        private System.Windows.Forms.Panel pnlResults;
        private System.Windows.Forms.Button cmdActivityPlan_Refresh;
        private System.Windows.Forms.Panel pnlActivityList;
        private Custom_Controls.ccCustomTreeView cctvActivityList;
        private System.Windows.Forms.Panel pnlActivityPlanConfig;
        private User_Controls.ucExecutionConfig ucecExecutionConfig;
        private System.Windows.Forms.Button cmdLaunch;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.ComboBox cmbActivityPlan;
        private System.Windows.Forms.TabControl tbcMain;
        private User_Controls.ucAdmin ucAdmin1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbProject;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tbpCapture;
        private User_Controls.ucCapture ucCapture1;
    }
}

