
namespace LearnMe.User_Controls
{
    partial class ucActivity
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucActivity));
            cmbParentActivity = new ComboBox();
            lnkFunction = new LinkLabel();
            lblFunctionName = new Label();
            label15 = new Label();
            cmdTestActivityRuleIdentifier = new Button();
            cmbActivityRuleIdentifier = new ComboBox();
            label8 = new Label();
            cmdTestActivityRule = new Button();
            cmdDiscoverActivityRule = new Button();
            cmbActivityRule = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            cmbActivityVersion = new ComboBox();
            label5 = new Label();
            txtActivityId = new TextBox();
            label4 = new Label();
            cmdSaveActivity = new Button();
            cmdNewActivity = new Button();
            tbcActivityData = new TabControl();
            tbpActivityData_ActionList = new TabPage();
            ccaaActionList = new LearnMe.Custom_Controls.ccActivityActionList();
            tbpActivityData_FunctionParameterMapping = new TabPage();
            dgvParameterMapping = new DataGridView();
            dyn_ParameterElementIdentifier = new ComboBox();
            cmbActivityPlan = new ComboBox();
            label1 = new Label();
            txtPlanSequenceNumber = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label9 = new Label();
            cmbActivitySwitch = new ComboBox();
            pnlActivityDetail = new Panel();
            cmbActivity = new ComboBox();
            pnlSwitchOptions = new Panel();
            label12 = new Label();
            chkValidatingActivity = new CheckBox();
            label11 = new Label();
            cmbSwitchConditional = new ComboBox();
            txtNestingSequenceNumber = new TextBox();
            label10 = new Label();
            txtParentNestingSequenceNumber = new TextBox();
            label13 = new Label();
            txtBranchLevel = new TextBox();
            label14 = new Label();
            pnlHeader = new Panel();
            tbcActivityData.SuspendLayout();
            tbpActivityData_ActionList.SuspendLayout();
            tbpActivityData_FunctionParameterMapping.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParameterMapping).BeginInit();
            pnlActivityDetail.SuspendLayout();
            pnlSwitchOptions.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // cmbParentActivity
            // 
            cmbParentActivity.Font = new Font("Microsoft Sans Serif", 7F);
            cmbParentActivity.FormattingEnabled = true;
            cmbParentActivity.Location = new Point(1213, 56);
            cmbParentActivity.Margin = new Padding(5, 6, 5, 6);
            cmbParentActivity.Name = "cmbParentActivity";
            cmbParentActivity.Size = new Size(814, 25);
            cmbParentActivity.TabIndex = 0;
            // 
            // lnkFunction
            // 
            lnkFunction.AutoSize = true;
            lnkFunction.Location = new Point(307, 90);
            lnkFunction.Margin = new Padding(5, 0, 5, 0);
            lnkFunction.Name = "lnkFunction";
            lnkFunction.Size = new Size(24, 25);
            lnkFunction.TabIndex = 53;
            lnkFunction.TabStop = true;
            lnkFunction.Text = "...";
            // 
            // lblFunctionName
            // 
            lblFunctionName.AutoSize = true;
            lblFunctionName.Font = new Font("Microsoft Sans Serif", 7F);
            lblFunctionName.Location = new Point(97, 90);
            lblFunctionName.Margin = new Padding(5, 0, 5, 0);
            lblFunctionName.Name = "lblFunctionName";
            lblFunctionName.Size = new Size(113, 17);
            lblFunctionName.TabIndex = 52;
            lblFunctionName.Text = "lblFunctionName";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Microsoft Sans Serif", 7F);
            label15.Location = new Point(7, 90);
            label15.Margin = new Padding(5, 0, 5, 0);
            label15.Name = "label15";
            label15.Size = new Size(70, 17);
            label15.TabIndex = 51;
            label15.Text = "Function :";
            // 
            // cmdTestActivityRuleIdentifier
            // 
            cmdTestActivityRuleIdentifier.Location = new Point(2502, 50);
            cmdTestActivityRuleIdentifier.Margin = new Padding(5, 6, 5, 6);
            cmdTestActivityRuleIdentifier.Name = "cmdTestActivityRuleIdentifier";
            cmdTestActivityRuleIdentifier.Size = new Size(35, 44);
            cmdTestActivityRuleIdentifier.TabIndex = 45;
            cmdTestActivityRuleIdentifier.Text = "T";
            cmdTestActivityRuleIdentifier.UseVisualStyleBackColor = true;
            cmdTestActivityRuleIdentifier.Click += CmdActivityRuleIdentifierTest_Click;
            // 
            // cmbActivityRuleIdentifier
            // 
            cmbActivityRuleIdentifier.Font = new Font("Microsoft Sans Serif", 7F);
            cmbActivityRuleIdentifier.FormattingEnabled = true;
            cmbActivityRuleIdentifier.Location = new Point(1825, 52);
            cmbActivityRuleIdentifier.Margin = new Padding(5, 6, 5, 6);
            cmbActivityRuleIdentifier.Name = "cmbActivityRuleIdentifier";
            cmbActivityRuleIdentifier.Size = new Size(664, 25);
            cmbActivityRuleIdentifier.TabIndex = 44;
            cmbActivityRuleIdentifier.SelectionChangeCommitted += CmbActivityRuleIdentifier_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 7F);
            label8.Location = new Point(1733, 63);
            label8.Margin = new Padding(5, 0, 5, 0);
            label8.Name = "label8";
            label8.Size = new Size(70, 17);
            label8.TabIndex = 43;
            label8.Text = "Identifier :";
            // 
            // cmdTestActivityRule
            // 
            cmdTestActivityRule.Font = new Font("Microsoft Sans Serif", 7F);
            cmdTestActivityRule.Location = new Point(1675, 48);
            cmdTestActivityRule.Margin = new Padding(5, 6, 5, 6);
            cmdTestActivityRule.Name = "cmdTestActivityRule";
            cmdTestActivityRule.Size = new Size(35, 44);
            cmdTestActivityRule.TabIndex = 42;
            cmdTestActivityRule.Text = "T";
            cmdTestActivityRule.UseVisualStyleBackColor = true;
            cmdTestActivityRule.Click += CmdTestActivityRule_Click;
            // 
            // cmdDiscoverActivityRule
            // 
            cmdDiscoverActivityRule.Font = new Font("Microsoft Sans Serif", 7F);
            cmdDiscoverActivityRule.Location = new Point(1630, 48);
            cmdDiscoverActivityRule.Margin = new Padding(5, 6, 5, 6);
            cmdDiscoverActivityRule.Name = "cmdDiscoverActivityRule";
            cmdDiscoverActivityRule.Size = new Size(35, 44);
            cmdDiscoverActivityRule.TabIndex = 41;
            cmdDiscoverActivityRule.Text = "....";
            cmdDiscoverActivityRule.UseVisualStyleBackColor = true;
            cmdDiscoverActivityRule.Click += CmdDiscoverActivityRule_Click;
            // 
            // cmbActivityRule
            // 
            cmbActivityRule.Font = new Font("Microsoft Sans Serif", 7F);
            cmbActivityRule.FormattingEnabled = true;
            cmbActivityRule.Location = new Point(98, 50);
            cmbActivityRule.Margin = new Padding(5, 6, 5, 6);
            cmbActivityRule.Name = "cmbActivityRule";
            cmbActivityRule.Size = new Size(1516, 25);
            cmbActivityRule.TabIndex = 40;
            cmbActivityRule.SelectionChangeCommitted += CmbActivityRule_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 7F);
            label7.Location = new Point(38, 63);
            label7.Margin = new Padding(5, 0, 5, 0);
            label7.Name = "label7";
            label7.Size = new Size(45, 17);
            label7.TabIndex = 39;
            label7.Text = "Rule :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 7F);
            label6.Location = new Point(22, 10);
            label6.Margin = new Padding(5, 0, 5, 0);
            label6.Name = "label6";
            label6.Size = new Size(60, 17);
            label6.TabIndex = 37;
            label6.Text = "Activity :";
            // 
            // cmbActivityVersion
            // 
            cmbActivityVersion.Font = new Font("Microsoft Sans Serif", 7F);
            cmbActivityVersion.FormattingEnabled = true;
            cmbActivityVersion.Location = new Point(2317, 4);
            cmbActivityVersion.Margin = new Padding(5, 6, 5, 6);
            cmbActivityVersion.Name = "cmbActivityVersion";
            cmbActivityVersion.Size = new Size(174, 25);
            cmbActivityVersion.TabIndex = 36;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 7F);
            label5.Location = new Point(2233, 15);
            label5.Margin = new Padding(5, 0, 5, 0);
            label5.Name = "label5";
            label5.Size = new Size(64, 17);
            label5.TabIndex = 35;
            label5.Text = "Version :";
            // 
            // txtActivityId
            // 
            txtActivityId.Enabled = false;
            txtActivityId.Font = new Font("Microsoft Sans Serif", 7F);
            txtActivityId.Location = new Point(2113, 8);
            txtActivityId.Margin = new Padding(5, 6, 5, 6);
            txtActivityId.Name = "txtActivityId";
            txtActivityId.Size = new Size(116, 23);
            txtActivityId.TabIndex = 34;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 7F);
            label4.Location = new Point(2077, 17);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(25, 17);
            label4.TabIndex = 33;
            label4.Text = "ID:";
            // 
            // cmdSaveActivity
            // 
            cmdSaveActivity.BackgroundImage = (Image)resources.GetObject("cmdSaveActivity.BackgroundImage");
            cmdSaveActivity.BackgroundImageLayout = ImageLayout.Stretch;
            cmdSaveActivity.Location = new Point(2503, 1400);
            cmdSaveActivity.Margin = new Padding(5, 6, 5, 6);
            cmdSaveActivity.Name = "cmdSaveActivity";
            cmdSaveActivity.Size = new Size(58, 54);
            cmdSaveActivity.TabIndex = 50;
            cmdSaveActivity.UseVisualStyleBackColor = true;
            cmdSaveActivity.Click += CmdSaveActivity_Click;
            // 
            // cmdNewActivity
            // 
            cmdNewActivity.BackgroundImage = (Image)resources.GetObject("cmdNewActivity.BackgroundImage");
            cmdNewActivity.BackgroundImageLayout = ImageLayout.Stretch;
            cmdNewActivity.Location = new Point(2442, 1400);
            cmdNewActivity.Margin = new Padding(5, 6, 5, 6);
            cmdNewActivity.Name = "cmdNewActivity";
            cmdNewActivity.Size = new Size(58, 54);
            cmdNewActivity.TabIndex = 49;
            cmdNewActivity.UseVisualStyleBackColor = true;
            cmdNewActivity.Click += CmdNewActivity_Click;
            // 
            // tbcActivityData
            // 
            tbcActivityData.Controls.Add(tbpActivityData_ActionList);
            tbcActivityData.Controls.Add(tbpActivityData_FunctionParameterMapping);
            tbcActivityData.Location = new Point(12, 308);
            tbcActivityData.Margin = new Padding(5, 6, 5, 6);
            tbcActivityData.Name = "tbcActivityData";
            tbcActivityData.SelectedIndex = 0;
            tbcActivityData.Size = new Size(2557, 1090);
            tbcActivityData.TabIndex = 34;
            // 
            // tbpActivityData_ActionList
            // 
            tbpActivityData_ActionList.BackColor = SystemColors.Control;
            tbpActivityData_ActionList.Controls.Add(ccaaActionList);
            tbpActivityData_ActionList.Location = new Point(4, 34);
            tbpActivityData_ActionList.Margin = new Padding(5, 6, 5, 6);
            tbpActivityData_ActionList.Name = "tbpActivityData_ActionList";
            tbpActivityData_ActionList.Padding = new Padding(5, 6, 5, 6);
            tbpActivityData_ActionList.Size = new Size(2549, 1052);
            tbpActivityData_ActionList.TabIndex = 0;
            tbpActivityData_ActionList.Text = "Action List";
            // 
            // ccaaActionList
            // 
            ccaaActionList.BackColor = SystemColors.Control;
            ccaaActionList.Location = new Point(23, 6);
            ccaaActionList.Margin = new Padding(8, 12, 8, 12);
            ccaaActionList.Name = "ccaaActionList";
            ccaaActionList.Size = new Size(2518, 1027);
            ccaaActionList.TabIndex = 0;
            // 
            // tbpActivityData_FunctionParameterMapping
            // 
            tbpActivityData_FunctionParameterMapping.Controls.Add(dgvParameterMapping);
            tbpActivityData_FunctionParameterMapping.Controls.Add(dyn_ParameterElementIdentifier);
            tbpActivityData_FunctionParameterMapping.Location = new Point(4, 34);
            tbpActivityData_FunctionParameterMapping.Margin = new Padding(5, 6, 5, 6);
            tbpActivityData_FunctionParameterMapping.Name = "tbpActivityData_FunctionParameterMapping";
            tbpActivityData_FunctionParameterMapping.Padding = new Padding(5, 6, 5, 6);
            tbpActivityData_FunctionParameterMapping.Size = new Size(2549, 1052);
            tbpActivityData_FunctionParameterMapping.TabIndex = 2;
            tbpActivityData_FunctionParameterMapping.Text = "Function Parameter Mapping";
            tbpActivityData_FunctionParameterMapping.UseVisualStyleBackColor = true;
            // 
            // dgvParameterMapping
            // 
            dgvParameterMapping.AllowDrop = true;
            dgvParameterMapping.AllowUserToAddRows = false;
            dgvParameterMapping.AllowUserToDeleteRows = false;
            dgvParameterMapping.BackgroundColor = SystemColors.Window;
            dgvParameterMapping.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvParameterMapping.Location = new Point(15, 12);
            dgvParameterMapping.Margin = new Padding(5, 6, 5, 6);
            dgvParameterMapping.Name = "dgvParameterMapping";
            dgvParameterMapping.RowHeadersVisible = false;
            dgvParameterMapping.RowHeadersWidth = 62;
            dgvParameterMapping.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvParameterMapping.ShowEditingIcon = false;
            dgvParameterMapping.Size = new Size(332, 383);
            dgvParameterMapping.TabIndex = 27;
            // 
            // dyn_ParameterElementIdentifier
            // 
            dyn_ParameterElementIdentifier.FormattingEnabled = true;
            dyn_ParameterElementIdentifier.Location = new Point(357, 31);
            dyn_ParameterElementIdentifier.Margin = new Padding(5, 6, 5, 6);
            dyn_ParameterElementIdentifier.Name = "dyn_ParameterElementIdentifier";
            dyn_ParameterElementIdentifier.Size = new Size(171, 33);
            dyn_ParameterElementIdentifier.TabIndex = 28;
            // 
            // cmbActivityPlan
            // 
            cmbActivityPlan.Font = new Font("Microsoft Sans Serif", 7F);
            cmbActivityPlan.FormattingEnabled = true;
            cmbActivityPlan.Location = new Point(103, 6);
            cmbActivityPlan.Margin = new Padding(5, 6, 5, 6);
            cmbActivityPlan.Name = "cmbActivityPlan";
            cmbActivityPlan.Size = new Size(1516, 25);
            cmbActivityPlan.TabIndex = 55;
            cmbActivityPlan.SelectionChangeCommitted += cmbActivityPlan_SelectionChangeCommitted;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 7F);
            label1.Location = new Point(47, 17);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(44, 17);
            label1.TabIndex = 54;
            label1.Text = "Plan :";
            // 
            // txtPlanSequenceNumber
            // 
            txtPlanSequenceNumber.Enabled = false;
            txtPlanSequenceNumber.Font = new Font("Microsoft Sans Serif", 7F);
            txtPlanSequenceNumber.Location = new Point(1737, 10);
            txtPlanSequenceNumber.Margin = new Padding(5, 6, 5, 6);
            txtPlanSequenceNumber.Name = "txtPlanSequenceNumber";
            txtPlanSequenceNumber.Size = new Size(116, 23);
            txtPlanSequenceNumber.TabIndex = 57;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 7F);
            label2.Location = new Point(1635, 19);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(77, 17);
            label2.TabIndex = 56;
            label2.Text = "Plan Seq#:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 7F);
            label3.Location = new Point(1145, 67);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(54, 17);
            label3.TabIndex = 58;
            label3.Text = "Parent:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 7F);
            label9.Location = new Point(33, 69);
            label9.Margin = new Padding(5, 0, 5, 0);
            label9.Name = "label9";
            label9.Size = new Size(52, 17);
            label9.TabIndex = 60;
            label9.Text = "Switch:";
            // 
            // cmbActivitySwitch
            // 
            cmbActivitySwitch.Font = new Font("Microsoft Sans Serif", 7F);
            cmbActivitySwitch.FormattingEnabled = true;
            cmbActivitySwitch.Location = new Point(103, 56);
            cmbActivitySwitch.Margin = new Padding(5, 6, 5, 6);
            cmbActivitySwitch.Name = "cmbActivitySwitch";
            cmbActivitySwitch.Size = new Size(1011, 25);
            cmbActivitySwitch.TabIndex = 59;
            cmbActivitySwitch.SelectionChangeCommitted += cmbActivitySwitch_SelectionChangeCommitted;
            // 
            // pnlActivityDetail
            // 
            pnlActivityDetail.Controls.Add(cmbActivity);
            pnlActivityDetail.Controls.Add(label4);
            pnlActivityDetail.Controls.Add(txtActivityId);
            pnlActivityDetail.Controls.Add(label5);
            pnlActivityDetail.Controls.Add(cmbActivityVersion);
            pnlActivityDetail.Controls.Add(label6);
            pnlActivityDetail.Controls.Add(label7);
            pnlActivityDetail.Controls.Add(cmbActivityRule);
            pnlActivityDetail.Controls.Add(cmdDiscoverActivityRule);
            pnlActivityDetail.Controls.Add(cmdTestActivityRule);
            pnlActivityDetail.Controls.Add(label8);
            pnlActivityDetail.Controls.Add(lnkFunction);
            pnlActivityDetail.Controls.Add(cmbActivityRuleIdentifier);
            pnlActivityDetail.Controls.Add(lblFunctionName);
            pnlActivityDetail.Controls.Add(cmdTestActivityRuleIdentifier);
            pnlActivityDetail.Controls.Add(label15);
            pnlActivityDetail.Location = new Point(5, 169);
            pnlActivityDetail.Margin = new Padding(5, 6, 5, 6);
            pnlActivityDetail.Name = "pnlActivityDetail";
            pnlActivityDetail.Size = new Size(2568, 133);
            pnlActivityDetail.TabIndex = 63;
            // 
            // cmbActivity
            // 
            cmbActivity.Font = new Font("Microsoft Sans Serif", 7F);
            cmbActivity.FormattingEnabled = true;
            cmbActivity.Location = new Point(98, 8);
            cmbActivity.Margin = new Padding(5, 6, 5, 6);
            cmbActivity.Name = "cmbActivity";
            cmbActivity.Size = new Size(1924, 25);
            cmbActivity.TabIndex = 56;
            cmbActivity.SelectionChangeCommitted += cmbActivity_SelectionChangeCommitted;
            // 
            // pnlSwitchOptions
            // 
            pnlSwitchOptions.Controls.Add(label12);
            pnlSwitchOptions.Controls.Add(chkValidatingActivity);
            pnlSwitchOptions.Controls.Add(label11);
            pnlSwitchOptions.Controls.Add(cmbSwitchConditional);
            pnlSwitchOptions.Location = new Point(5, 106);
            pnlSwitchOptions.Margin = new Padding(5, 6, 5, 6);
            pnlSwitchOptions.Name = "pnlSwitchOptions";
            pnlSwitchOptions.Size = new Size(2568, 54);
            pnlSwitchOptions.TabIndex = 64;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 7F);
            label12.Location = new Point(255, 19);
            label12.Margin = new Padding(5, 0, 5, 0);
            label12.Name = "label12";
            label12.Size = new Size(122, 17);
            label12.TabIndex = 64;
            label12.Text = "Validating Activity:";
            // 
            // chkValidatingActivity
            // 
            chkValidatingActivity.AutoSize = true;
            chkValidatingActivity.Location = new Point(412, 21);
            chkValidatingActivity.Margin = new Padding(5, 6, 5, 6);
            chkValidatingActivity.Name = "chkValidatingActivity";
            chkValidatingActivity.Size = new Size(22, 21);
            chkValidatingActivity.TabIndex = 63;
            chkValidatingActivity.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 7F);
            label11.Location = new Point(7, 17);
            label11.Margin = new Padding(5, 0, 5, 0);
            label11.Name = "label11";
            label11.Size = new Size(71, 17);
            label11.TabIndex = 62;
            label11.Text = "Condition:";
            // 
            // cmbSwitchConditional
            // 
            cmbSwitchConditional.Font = new Font("Microsoft Sans Serif", 7F);
            cmbSwitchConditional.FormattingEnabled = true;
            cmbSwitchConditional.Location = new Point(100, 8);
            cmbSwitchConditional.Margin = new Padding(5, 6, 5, 6);
            cmbSwitchConditional.Name = "cmbSwitchConditional";
            cmbSwitchConditional.Size = new Size(117, 25);
            cmbSwitchConditional.TabIndex = 61;
            // 
            // txtNestingSequenceNumber
            // 
            txtNestingSequenceNumber.Enabled = false;
            txtNestingSequenceNumber.Font = new Font("Microsoft Sans Serif", 7F);
            txtNestingSequenceNumber.Location = new Point(2262, 60);
            txtNestingSequenceNumber.Margin = new Padding(5, 6, 5, 6);
            txtNestingSequenceNumber.Name = "txtNestingSequenceNumber";
            txtNestingSequenceNumber.Size = new Size(82, 23);
            txtNestingSequenceNumber.TabIndex = 66;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 7F);
            label10.Location = new Point(2140, 69);
            label10.Margin = new Padding(5, 0, 5, 0);
            label10.Name = "label10";
            label10.Size = new Size(97, 17);
            label10.TabIndex = 65;
            label10.Text = "Nesting Seq#:";
            // 
            // txtParentNestingSequenceNumber
            // 
            txtParentNestingSequenceNumber.Enabled = false;
            txtParentNestingSequenceNumber.Font = new Font("Microsoft Sans Serif", 7F);
            txtParentNestingSequenceNumber.Location = new Point(2262, 10);
            txtParentNestingSequenceNumber.Margin = new Padding(5, 6, 5, 6);
            txtParentNestingSequenceNumber.Name = "txtParentNestingSequenceNumber";
            txtParentNestingSequenceNumber.Size = new Size(82, 23);
            txtParentNestingSequenceNumber.TabIndex = 68;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Microsoft Sans Serif", 7F);
            label13.Location = new Point(2082, 17);
            label13.Margin = new Padding(5, 0, 5, 0);
            label13.Name = "label13";
            label13.Size = new Size(143, 17);
            label13.TabIndex = 67;
            label13.Text = "Parent Nesting Seq#:";
            // 
            // txtBranchLevel
            // 
            txtBranchLevel.Enabled = false;
            txtBranchLevel.Font = new Font("Microsoft Sans Serif", 7F);
            txtBranchLevel.Location = new Point(2488, 60);
            txtBranchLevel.Margin = new Padding(5, 6, 5, 6);
            txtBranchLevel.Name = "txtBranchLevel";
            txtBranchLevel.Size = new Size(82, 23);
            txtBranchLevel.TabIndex = 70;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Microsoft Sans Serif", 7F);
            label14.Location = new Point(2367, 69);
            label14.Margin = new Padding(5, 0, 5, 0);
            label14.Name = "label14";
            label14.Size = new Size(95, 17);
            label14.TabIndex = 69;
            label14.Text = "Branch Level:";
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(cmbActivityPlan);
            pnlHeader.Controls.Add(txtBranchLevel);
            pnlHeader.Controls.Add(cmbParentActivity);
            pnlHeader.Controls.Add(label14);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(txtParentNestingSequenceNumber);
            pnlHeader.Controls.Add(label2);
            pnlHeader.Controls.Add(label13);
            pnlHeader.Controls.Add(txtPlanSequenceNumber);
            pnlHeader.Controls.Add(txtNestingSequenceNumber);
            pnlHeader.Controls.Add(label3);
            pnlHeader.Controls.Add(label10);
            pnlHeader.Controls.Add(cmbActivitySwitch);
            pnlHeader.Controls.Add(pnlSwitchOptions);
            pnlHeader.Controls.Add(label9);
            pnlHeader.Controls.Add(pnlActivityDetail);
            pnlHeader.Location = new Point(12, 2);
            pnlHeader.Margin = new Padding(5, 6, 5, 6);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(2580, 310);
            pnlHeader.TabIndex = 71;
            // 
            // ucActivity
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(pnlHeader);
            Controls.Add(tbcActivityData);
            Controls.Add(cmdSaveActivity);
            Controls.Add(cmdNewActivity);
            Margin = new Padding(5, 6, 5, 6);
            Name = "ucActivity";
            Size = new Size(2613, 2337);
            tbcActivityData.ResumeLayout(false);
            tbpActivityData_ActionList.ResumeLayout(false);
            tbpActivityData_FunctionParameterMapping.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvParameterMapping).EndInit();
            pnlActivityDetail.ResumeLayout(false);
            pnlActivityDetail.PerformLayout();
            pnlSwitchOptions.ResumeLayout(false);
            pnlSwitchOptions.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ComboBox cmbParentActivity;
        private System.Windows.Forms.LinkLabel lnkFunction;
        private System.Windows.Forms.Label lblFunctionName;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button cmdSaveActivity;
        private System.Windows.Forms.Button cmdNewActivity;
        private System.Windows.Forms.Button cmdTestActivityRuleIdentifier;
        private System.Windows.Forms.ComboBox cmbActivityRuleIdentifier;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button cmdTestActivityRule;
        private System.Windows.Forms.Button cmdDiscoverActivityRule;
        private System.Windows.Forms.ComboBox cmbActivityRule;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbActivityVersion;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtActivityId;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TabControl tbcActivityData;
        private System.Windows.Forms.TabPage tbpActivityData_ActionList;
        private System.Windows.Forms.TabPage tbpActivityData_FunctionParameterMapping;
        private System.Windows.Forms.DataGridView dgvParameterMapping;
        private System.Windows.Forms.ComboBox dyn_ParameterElementIdentifier;
        private Custom_Controls.ccActivityActionList ccaaActionList;
        private System.Windows.Forms.ComboBox cmbActivityPlan;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPlanSequenceNumber;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmbActivitySwitch;
        private System.Windows.Forms.Panel pnlActivityDetail;
        private System.Windows.Forms.Panel pnlSwitchOptions;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.CheckBox chkValidatingActivity;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cmbSwitchConditional;
        private System.Windows.Forms.TextBox txtNestingSequenceNumber;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbActivity;
        private System.Windows.Forms.TextBox txtParentNestingSequenceNumber;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtBranchLevel;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel pnlHeader;
    }
}
