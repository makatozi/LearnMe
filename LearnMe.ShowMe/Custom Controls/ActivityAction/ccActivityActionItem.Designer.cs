
namespace LearnMe.Custom_Controls
{
    partial class ccActivityActionItem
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ccActivityActionItem));
            this.lblSequenceNumber = new System.Windows.Forms.Label();
            this.pbxRemoveAction = new System.Windows.Forms.PictureBox();
            this.pbxArrowDown = new System.Windows.Forms.PictureBox();
            this.pbxArrowUp = new System.Windows.Forms.PictureBox();
            this.pbxNoBreakpoint = new System.Windows.Forms.PictureBox();
            this.pbxExecuting = new System.Windows.Forms.PictureBox();
            this.pbxBreakpoint = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtActivityRule = new System.Windows.Forms.TextBox();
            this.cmdTestActivityRule = new System.Windows.Forms.Button();
            this.cmbRuleIdentifier = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmdTestActivityRuleIdentifier = new System.Windows.Forms.Button();
            this.cmbActivity = new System.Windows.Forms.ComboBox();
            this.pnlError = new System.Windows.Forms.Panel();
            this.lblErrorMessage = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.pnlExecutionResult = new System.Windows.Forms.Panel();
            this.lblResult = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtBranchLevel = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtParentNestingSequenceNumber = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtParentActionSequenceNumber = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.pbxActionDisabled = new System.Windows.Forms.PictureBox();
            this.pbxActionEnabled = new System.Windows.Forms.PictureBox();
            this.ccalActionList = new LearnMe.Custom_Controls.ccActivityActionList();
            ((System.ComponentModel.ISupportInitialize)(this.pbxRemoveAction)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxArrowDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxArrowUp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxNoBreakpoint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxExecuting)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxBreakpoint)).BeginInit();
            this.pnlError.SuspendLayout();
            this.pnlExecutionResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxActionDisabled)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxActionEnabled)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSequenceNumber
            // 
            this.lblSequenceNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSequenceNumber.Location = new System.Drawing.Point(1, -3);
            this.lblSequenceNumber.Name = "lblSequenceNumber";
            this.lblSequenceNumber.Size = new System.Drawing.Size(42, 13);
            this.lblSequenceNumber.TabIndex = 16;
            this.lblSequenceNumber.Text = "lblSeq#";
            this.lblSequenceNumber.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pbxRemoveAction
            // 
            this.pbxRemoveAction.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbxRemoveAction.BackgroundImage")));
            this.pbxRemoveAction.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbxRemoveAction.Location = new System.Drawing.Point(35, 33);
            this.pbxRemoveAction.Name = "pbxRemoveAction";
            this.pbxRemoveAction.Size = new System.Drawing.Size(10, 12);
            this.pbxRemoveAction.TabIndex = 22;
            this.pbxRemoveAction.TabStop = false;
            this.pbxRemoveAction.Click += new System.EventHandler(this.pbxRemoveAction_Click);
            // 
            // pbxArrowDown
            // 
            this.pbxArrowDown.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbxArrowDown.BackgroundImage")));
            this.pbxArrowDown.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbxArrowDown.Location = new System.Drawing.Point(17, 32);
            this.pbxArrowDown.Name = "pbxArrowDown";
            this.pbxArrowDown.Size = new System.Drawing.Size(10, 12);
            this.pbxArrowDown.TabIndex = 21;
            this.pbxArrowDown.TabStop = false;
            this.pbxArrowDown.Click += new System.EventHandler(this.pbxArrowDown_Click);
            // 
            // pbxArrowUp
            // 
            this.pbxArrowUp.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbxArrowUp.BackgroundImage")));
            this.pbxArrowUp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbxArrowUp.Location = new System.Drawing.Point(0, 32);
            this.pbxArrowUp.Name = "pbxArrowUp";
            this.pbxArrowUp.Size = new System.Drawing.Size(10, 12);
            this.pbxArrowUp.TabIndex = 20;
            this.pbxArrowUp.TabStop = false;
            this.pbxArrowUp.Click += new System.EventHandler(this.pbxArrowUp_Click);
            // 
            // pbxNoBreakpoint
            // 
            this.pbxNoBreakpoint.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.noBreakpoint1;
            this.pbxNoBreakpoint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbxNoBreakpoint.Location = new System.Drawing.Point(28, 13);
            this.pbxNoBreakpoint.Name = "pbxNoBreakpoint";
            this.pbxNoBreakpoint.Size = new System.Drawing.Size(13, 13);
            this.pbxNoBreakpoint.TabIndex = 19;
            this.pbxNoBreakpoint.TabStop = false;
            this.pbxNoBreakpoint.Click += new System.EventHandler(this.pbxNoBreakpoint_Click);
            // 
            // pbxExecuting
            // 
            this.pbxExecuting.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbxExecuting.BackgroundImage")));
            this.pbxExecuting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbxExecuting.Location = new System.Drawing.Point(49, 13);
            this.pbxExecuting.Name = "pbxExecuting";
            this.pbxExecuting.Size = new System.Drawing.Size(13, 13);
            this.pbxExecuting.TabIndex = 18;
            this.pbxExecuting.TabStop = false;
            // 
            // pbxBreakpoint
            // 
            this.pbxBreakpoint.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbxBreakpoint.BackgroundImage")));
            this.pbxBreakpoint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbxBreakpoint.Location = new System.Drawing.Point(28, 13);
            this.pbxBreakpoint.Name = "pbxBreakpoint";
            this.pbxBreakpoint.Size = new System.Drawing.Size(13, 13);
            this.pbxBreakpoint.TabIndex = 17;
            this.pbxBreakpoint.TabStop = false;
            this.pbxBreakpoint.Click += new System.EventHandler(this.pbxBreakpoint_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.label1.Location = new System.Drawing.Point(77, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(17, 13);
            this.label1.TabIndex = 24;
            this.label1.Text = "A:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.label2.Location = new System.Drawing.Point(451, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(17, 13);
            this.label2.TabIndex = 26;
            this.label2.Text = "R:";
            // 
            // txtActivityRule
            // 
            this.txtActivityRule.Enabled = false;
            this.txtActivityRule.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.txtActivityRule.Location = new System.Drawing.Point(470, 3);
            this.txtActivityRule.Name = "txtActivityRule";
            this.txtActivityRule.Size = new System.Drawing.Size(310, 18);
            this.txtActivityRule.TabIndex = 25;
            // 
            // cmdTestActivityRule
            // 
            this.cmdTestActivityRule.Location = new System.Drawing.Point(786, -1);
            this.cmdTestActivityRule.Name = "cmdTestActivityRule";
            this.cmdTestActivityRule.Size = new System.Drawing.Size(22, 23);
            this.cmdTestActivityRule.TabIndex = 27;
            this.cmdTestActivityRule.Text = "T";
            this.cmdTestActivityRule.UseVisualStyleBackColor = true;
            this.cmdTestActivityRule.Click += new System.EventHandler(this.cmdTestActivityRule_Click);
            // 
            // cmbRuleIdentifier
            // 
            this.cmbRuleIdentifier.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.cmbRuleIdentifier.FormattingEnabled = true;
            this.cmbRuleIdentifier.Location = new System.Drawing.Point(840, 1);
            this.cmbRuleIdentifier.Name = "cmbRuleIdentifier";
            this.cmbRuleIdentifier.Size = new System.Drawing.Size(314, 20);
            this.cmbRuleIdentifier.TabIndex = 28;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.label3.Location = new System.Drawing.Point(826, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(13, 13);
            this.label3.TabIndex = 29;
            this.label3.Text = "I:";
            // 
            // cmdTestActivityRuleIdentifier
            // 
            this.cmdTestActivityRuleIdentifier.Location = new System.Drawing.Point(1159, 0);
            this.cmdTestActivityRuleIdentifier.Name = "cmdTestActivityRuleIdentifier";
            this.cmdTestActivityRuleIdentifier.Size = new System.Drawing.Size(22, 23);
            this.cmdTestActivityRuleIdentifier.TabIndex = 30;
            this.cmdTestActivityRuleIdentifier.Text = "T";
            this.cmdTestActivityRuleIdentifier.UseVisualStyleBackColor = true;
            this.cmdTestActivityRuleIdentifier.Click += new System.EventHandler(this.cmdTestActivityRuleIdentifier_Click);
            // 
            // cmbActivity
            // 
            this.cmbActivity.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.cmbActivity.FormattingEnabled = true;
            this.cmbActivity.Location = new System.Drawing.Point(96, 2);
            this.cmbActivity.Name = "cmbActivity";
            this.cmbActivity.Size = new System.Drawing.Size(349, 20);
            this.cmbActivity.TabIndex = 32;
            this.cmbActivity.SelectionChangeCommitted += new System.EventHandler(this.cmbActivity_SelectionChangeCommitted);
            // 
            // pnlError
            // 
            this.pnlError.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlError.Controls.Add(this.lblErrorMessage);
            this.pnlError.Controls.Add(this.label7);
            this.pnlError.Location = new System.Drawing.Point(330, 24);
            this.pnlError.Name = "pnlError";
            this.pnlError.Size = new System.Drawing.Size(538, 35);
            this.pnlError.TabIndex = 34;
            // 
            // lblErrorMessage
            // 
            this.lblErrorMessage.AutoSize = true;
            this.lblErrorMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblErrorMessage.Location = new System.Drawing.Point(32, 2);
            this.lblErrorMessage.Name = "lblErrorMessage";
            this.lblErrorMessage.Size = new System.Drawing.Size(82, 13);
            this.lblErrorMessage.TabIndex = 13;
            this.lblErrorMessage.Text = "lblErrorMessage";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(2, 2);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(32, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "Error:";
            // 
            // pnlExecutionResult
            // 
            this.pnlExecutionResult.Controls.Add(this.lblResult);
            this.pnlExecutionResult.Controls.Add(this.label6);
            this.pnlExecutionResult.Location = new System.Drawing.Point(78, 25);
            this.pnlExecutionResult.Name = "pnlExecutionResult";
            this.pnlExecutionResult.Size = new System.Drawing.Size(246, 35);
            this.pnlExecutionResult.TabIndex = 33;
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResult.Location = new System.Drawing.Point(3, 16);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(46, 13);
            this.lblResult.TabIndex = 12;
            this.lblResult.Text = "lblResult";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(1, 1);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(39, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Result:";
            // 
            // txtBranchLevel
            // 
            this.txtBranchLevel.Enabled = false;
            this.txtBranchLevel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.txtBranchLevel.Location = new System.Drawing.Point(1130, 41);
            this.txtBranchLevel.Name = "txtBranchLevel";
            this.txtBranchLevel.Size = new System.Drawing.Size(51, 18);
            this.txtBranchLevel.TabIndex = 76;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.label14.Location = new System.Drawing.Point(1071, 46);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(60, 13);
            this.label14.TabIndex = 75;
            this.label14.Text = "Branch Lvl:";
            // 
            // txtParentNestingSequenceNumber
            // 
            this.txtParentNestingSequenceNumber.Enabled = false;
            this.txtParentNestingSequenceNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.txtParentNestingSequenceNumber.Location = new System.Drawing.Point(1016, 24);
            this.txtParentNestingSequenceNumber.Name = "txtParentNestingSequenceNumber";
            this.txtParentNestingSequenceNumber.Size = new System.Drawing.Size(51, 18);
            this.txtParentNestingSequenceNumber.TabIndex = 74;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.label13.Location = new System.Drawing.Point(908, 25);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(107, 13);
            this.label13.TabIndex = 73;
            this.label13.Text = "Parent Nesting Seq#:";
            // 
            // txtParentActionSequenceNumber
            // 
            this.txtParentActionSequenceNumber.Enabled = false;
            this.txtParentActionSequenceNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.txtParentActionSequenceNumber.Location = new System.Drawing.Point(1015, 42);
            this.txtParentActionSequenceNumber.Name = "txtParentActionSequenceNumber";
            this.txtParentActionSequenceNumber.Size = new System.Drawing.Size(51, 18);
            this.txtParentActionSequenceNumber.TabIndex = 72;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.label10.Location = new System.Drawing.Point(913, 45);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(101, 13);
            this.label10.TabIndex = 71;
            this.label10.Text = "Parent Action Seq#:";
            // 
            // pbxActionDisabled
            // 
            this.pbxActionDisabled.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.red_off_switch1;
            this.pbxActionDisabled.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbxActionDisabled.Location = new System.Drawing.Point(0, 16);
            this.pbxActionDisabled.Name = "pbxActionDisabled";
            this.pbxActionDisabled.Size = new System.Drawing.Size(22, 10);
            this.pbxActionDisabled.TabIndex = 77;
            this.pbxActionDisabled.TabStop = false;
            this.pbxActionDisabled.Click += new System.EventHandler(this.pbxActionDisabled_Click);
            // 
            // pbxActionEnabled
            // 
            this.pbxActionEnabled.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.purple_on_switch;
            this.pbxActionEnabled.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbxActionEnabled.Location = new System.Drawing.Point(0, 12);
            this.pbxActionEnabled.Name = "pbxActionEnabled";
            this.pbxActionEnabled.Size = new System.Drawing.Size(22, 16);
            this.pbxActionEnabled.TabIndex = 78;
            this.pbxActionEnabled.TabStop = false;
            this.pbxActionEnabled.Click += new System.EventHandler(this.pbxActionEnabled_Click);
            // 
            // ccalActionList
            // 
            this.ccalActionList.BackColor = System.Drawing.SystemColors.Control;
            this.ccalActionList.Location = new System.Drawing.Point(0, 64);
            this.ccalActionList.Name = "ccalActionList";
            this.ccalActionList.Size = new System.Drawing.Size(1181, 121);
            this.ccalActionList.TabIndex = 31;
            // 
            // ccActivityActionItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.pbxActionEnabled);
            this.Controls.Add(this.pbxActionDisabled);
            this.Controls.Add(this.txtBranchLevel);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtParentNestingSequenceNumber);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.txtParentActionSequenceNumber);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.pnlError);
            this.Controls.Add(this.pnlExecutionResult);
            this.Controls.Add(this.cmbActivity);
            this.Controls.Add(this.ccalActionList);
            this.Controls.Add(this.cmdTestActivityRuleIdentifier);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbRuleIdentifier);
            this.Controls.Add(this.cmdTestActivityRule);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtActivityRule);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pbxRemoveAction);
            this.Controls.Add(this.pbxArrowDown);
            this.Controls.Add(this.pbxArrowUp);
            this.Controls.Add(this.pbxNoBreakpoint);
            this.Controls.Add(this.pbxExecuting);
            this.Controls.Add(this.pbxBreakpoint);
            this.Controls.Add(this.lblSequenceNumber);
            this.Name = "ccActivityActionItem";
            this.Size = new System.Drawing.Size(1190, 196);
            ((System.ComponentModel.ISupportInitialize)(this.pbxRemoveAction)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxArrowDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxArrowUp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxNoBreakpoint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxExecuting)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxBreakpoint)).EndInit();
            this.pnlError.ResumeLayout(false);
            this.pnlError.PerformLayout();
            this.pnlExecutionResult.ResumeLayout(false);
            this.pnlExecutionResult.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxActionDisabled)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxActionEnabled)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbxRemoveAction;
        private System.Windows.Forms.PictureBox pbxArrowDown;
        private System.Windows.Forms.PictureBox pbxArrowUp;
        private System.Windows.Forms.PictureBox pbxNoBreakpoint;
        private System.Windows.Forms.PictureBox pbxExecuting;
        private System.Windows.Forms.PictureBox pbxBreakpoint;
        private System.Windows.Forms.Label lblSequenceNumber;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtActivityRule;
        private System.Windows.Forms.Button cmdTestActivityRule;
        private System.Windows.Forms.ComboBox cmbRuleIdentifier;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button cmdTestActivityRuleIdentifier;
        private ccActivityActionList ccalActionList;
        private System.Windows.Forms.ComboBox cmbActivity;
        private System.Windows.Forms.Panel pnlError;
        private System.Windows.Forms.Label lblErrorMessage;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel pnlExecutionResult;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtBranchLevel;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtParentNestingSequenceNumber;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtParentActionSequenceNumber;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.PictureBox pbxActionDisabled;
        private System.Windows.Forms.PictureBox pbxActionEnabled;
    }
}
