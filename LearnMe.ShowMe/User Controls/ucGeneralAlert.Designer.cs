namespace LearnMe.User_Controls
{
    partial class ucGeneralAlert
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucGeneralAlert));
            this.cmbAlert = new System.Windows.Forms.ComboBox();
            this.cmdNewAlert = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlAlertLocator = new System.Windows.Forms.Panel();
            this.cctvAlertLocator = new LearnMe.Custom_Controls.ccCustomTreeView();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbAlertType = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbAlertPathContext = new System.Windows.Forms.ComboBox();
            this.lsbAvailableResponses = new System.Windows.Forms.ListBox();
            this.lsbCurrentResponses = new System.Windows.Forms.ListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmdLoadSelectedActivity = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbResponseSpecialKey = new System.Windows.Forms.ComboBox();
            this.txtResponsenputText = new System.Windows.Forms.TextBox();
            this.cmbResponseInputType = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbResponseTargetProperty = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlResponseLocator = new System.Windows.Forms.Panel();
            this.cctvResponseLocator = new LearnMe.Custom_Controls.ccCustomTreeView();
            this.cmdSave = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblErrorMessage = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.cmdReloadActivity = new System.Windows.Forms.Button();
            this.pnlAlertLocator.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.pnlResponseLocator.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbAlert
            // 
            this.cmbAlert.FormattingEnabled = true;
            this.cmbAlert.Location = new System.Drawing.Point(97, 7);
            this.cmbAlert.Name = "cmbAlert";
            this.cmbAlert.Size = new System.Drawing.Size(1223, 21);
            this.cmbAlert.TabIndex = 0;
            this.cmbAlert.SelectionChangeCommitted += new System.EventHandler(this.CmbAlert_SelectedIndexChanged);
            // 
            // cmdNewAlert
            // 
            this.cmdNewAlert.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("cmdNewAlert.BackgroundImage")));
            this.cmdNewAlert.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdNewAlert.Location = new System.Drawing.Point(1359, 3);
            this.cmdNewAlert.Name = "cmdNewAlert";
            this.cmdNewAlert.Size = new System.Drawing.Size(28, 29);
            this.cmdNewAlert.TabIndex = 1;
            this.cmdNewAlert.UseVisualStyleBackColor = true;
            this.cmdNewAlert.Click += new System.EventHandler(this.CmdNewAlert_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Select Alert :";
            // 
            // pnlAlertLocator
            // 
            this.pnlAlertLocator.Controls.Add(this.cctvAlertLocator);
            this.pnlAlertLocator.Location = new System.Drawing.Point(27, 50);
            this.pnlAlertLocator.Name = "pnlAlertLocator";
            this.pnlAlertLocator.Size = new System.Drawing.Size(605, 757);
            this.pnlAlertLocator.TabIndex = 6;
            // 
            // cctvAlertLocator
            // 
            this.cctvAlertLocator.Location = new System.Drawing.Point(4, 5);
            this.cctvAlertLocator.Name = "cctvAlertLocator";
            this.cctvAlertLocator.Size = new System.Drawing.Size(498, 529);
            this.cctvAlertLocator.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(688, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Alert Type :";
            // 
            // cmbAlertType
            // 
            this.cmbAlertType.FormattingEnabled = true;
            this.cmbAlertType.Location = new System.Drawing.Point(755, 58);
            this.cmbAlertType.Name = "cmbAlertType";
            this.cmbAlertType.Size = new System.Drawing.Size(636, 21);
            this.cmbAlertType.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(651, 107);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Alert Path Context :";
            // 
            // cmbAlertPathContext
            // 
            this.cmbAlertPathContext.FormattingEnabled = true;
            this.cmbAlertPathContext.Location = new System.Drawing.Point(755, 99);
            this.cmbAlertPathContext.Name = "cmbAlertPathContext";
            this.cmbAlertPathContext.Size = new System.Drawing.Size(636, 21);
            this.cmbAlertPathContext.TabIndex = 9;
            // 
            // lsbAvailableResponses
            // 
            this.lsbAvailableResponses.AllowDrop = true;
            this.lsbAvailableResponses.FormattingEnabled = true;
            this.lsbAvailableResponses.Location = new System.Drawing.Point(380, 51);
            this.lsbAvailableResponses.Name = "lsbAvailableResponses";
            this.lsbAvailableResponses.Size = new System.Drawing.Size(349, 199);
            this.lsbAvailableResponses.TabIndex = 11;
            this.lsbAvailableResponses.DragDrop += new System.Windows.Forms.DragEventHandler(this.LsbAvailableResponses_DragDrop);
            this.lsbAvailableResponses.DragOver += new System.Windows.Forms.DragEventHandler(this.LsbAvailableResponses_DragOver);
            this.lsbAvailableResponses.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LsbAvailableResponses_MouseDown);
            // 
            // lsbCurrentResponses
            // 
            this.lsbCurrentResponses.AllowDrop = true;
            this.lsbCurrentResponses.FormattingEnabled = true;
            this.lsbCurrentResponses.Location = new System.Drawing.Point(9, 51);
            this.lsbCurrentResponses.Name = "lsbCurrentResponses";
            this.lsbCurrentResponses.Size = new System.Drawing.Size(353, 199);
            this.lsbCurrentResponses.TabIndex = 12;
            this.lsbCurrentResponses.DragDrop += new System.Windows.Forms.DragEventHandler(this.LsbCurrentResponses_DragDrop);
            this.lsbCurrentResponses.DragOver += new System.Windows.Forms.DragEventHandler(this.LsbCurrentResponses_DragOver);
            this.lsbCurrentResponses.DoubleClick += new System.EventHandler(this.LsbCurrentResponses_DoubleClick);
            this.lsbCurrentResponses.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LsbCurrentResponses_MouseDown);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmdLoadSelectedActivity);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.cmbResponseSpecialKey);
            this.groupBox1.Controls.Add(this.txtResponsenputText);
            this.groupBox1.Controls.Add(this.cmbResponseInputType);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.cmbResponseTargetProperty);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.pnlResponseLocator);
            this.groupBox1.Controls.Add(this.lsbAvailableResponses);
            this.groupBox1.Controls.Add(this.lsbCurrentResponses);
            this.groupBox1.Location = new System.Drawing.Point(656, 130);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(735, 677);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Response Definition";
            // 
            // cmdLoadSelectedActivity
            // 
            this.cmdLoadSelectedActivity.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("cmdLoadSelectedActivity.BackgroundImage")));
            this.cmdLoadSelectedActivity.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdLoadSelectedActivity.Location = new System.Drawing.Point(72, 19);
            this.cmdLoadSelectedActivity.Name = "cmdLoadSelectedActivity";
            this.cmdLoadSelectedActivity.Size = new System.Drawing.Size(45, 29);
            this.cmdLoadSelectedActivity.TabIndex = 31;
            this.cmdLoadSelectedActivity.UseVisualStyleBackColor = true;
            this.cmdLoadSelectedActivity.Click += new System.EventHandler(this.CmdLoadSelectedActivity_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(378, 33);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(66, 13);
            this.label9.TabIndex = 28;
            this.label9.Text = "AvailableList";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 35);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 13);
            this.label8.TabIndex = 27;
            this.label8.Text = "Current List";
            // 
            // cmbResponseSpecialKey
            // 
            this.cmbResponseSpecialKey.FormattingEnabled = true;
            this.cmbResponseSpecialKey.Location = new System.Drawing.Point(466, 360);
            this.cmbResponseSpecialKey.Name = "cmbResponseSpecialKey";
            this.cmbResponseSpecialKey.Size = new System.Drawing.Size(263, 21);
            this.cmbResponseSpecialKey.TabIndex = 24;
            // 
            // txtResponsenputText
            // 
            this.txtResponsenputText.Location = new System.Drawing.Point(466, 400);
            this.txtResponsenputText.Name = "txtResponsenputText";
            this.txtResponsenputText.Size = new System.Drawing.Size(263, 20);
            this.txtResponsenputText.TabIndex = 26;
            // 
            // cmbResponseInputType
            // 
            this.cmbResponseInputType.FormattingEnabled = true;
            this.cmbResponseInputType.Location = new System.Drawing.Point(469, 316);
            this.cmbResponseInputType.Name = "cmbResponseInputType";
            this.cmbResponseInputType.Size = new System.Drawing.Size(260, 21);
            this.cmbResponseInputType.TabIndex = 22;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(399, 407);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(61, 13);
            this.label7.TabIndex = 25;
            this.label7.Text = "Input Text :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(391, 368);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 13);
            this.label6.TabIndex = 23;
            this.label6.Text = "Special Key :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(396, 324);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 13);
            this.label5.TabIndex = 21;
            this.label5.Text = "Input Type :";
            // 
            // cmbResponseTargetProperty
            // 
            this.cmbResponseTargetProperty.FormattingEnabled = true;
            this.cmbResponseTargetProperty.Location = new System.Drawing.Point(469, 274);
            this.cmbResponseTargetProperty.Name = "cmbResponseTargetProperty";
            this.cmbResponseTargetProperty.Size = new System.Drawing.Size(260, 21);
            this.cmbResponseTargetProperty.TabIndex = 20;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(377, 277);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 13);
            this.label4.TabIndex = 19;
            this.label4.Text = "Target Property :";
            // 
            // pnlResponseLocator
            // 
            this.pnlResponseLocator.Controls.Add(this.cctvResponseLocator);
            this.pnlResponseLocator.Location = new System.Drawing.Point(6, 273);
            this.pnlResponseLocator.Name = "pnlResponseLocator";
            this.pnlResponseLocator.Size = new System.Drawing.Size(353, 395);
            this.pnlResponseLocator.TabIndex = 13;
            // 
            // cctvResponseLocator
            // 
            this.cctvResponseLocator.Location = new System.Drawing.Point(3, 4);
            this.cctvResponseLocator.Name = "cctvResponseLocator";
            this.cctvResponseLocator.Size = new System.Drawing.Size(279, 347);
            this.cctvResponseLocator.TabIndex = 0;
            // 
            // cmdSave
            // 
            this.cmdSave.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("cmdSave.BackgroundImage")));
            this.cmdSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdSave.Location = new System.Drawing.Point(1342, 827);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(49, 58);
            this.cmdSave.TabIndex = 14;
            this.cmdSave.UseVisualStyleBackColor = true;
            this.cmdSave.Click += new System.EventHandler(this.CmdSave_Click);
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.lblErrorMessage);
            this.panel1.Controls.Add(this.lblMessage);
            this.panel1.Location = new System.Drawing.Point(27, 813);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1309, 59);
            this.panel1.TabIndex = 29;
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
            // cmdReloadActivity
            // 
            this.cmdReloadActivity.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("cmdReloadActivity.BackgroundImage")));
            this.cmdReloadActivity.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdReloadActivity.Location = new System.Drawing.Point(1325, 3);
            this.cmdReloadActivity.Name = "cmdReloadActivity";
            this.cmdReloadActivity.Size = new System.Drawing.Size(28, 29);
            this.cmdReloadActivity.TabIndex = 30;
            this.cmdReloadActivity.UseVisualStyleBackColor = true;
            this.cmdReloadActivity.Click += new System.EventHandler(this.CmdReloadActivity_Click);
            // 
            // ucGeneralAlert
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cmdReloadActivity);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbAlertPathContext);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbAlertType);
            this.Controls.Add(this.pnlAlertLocator);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmdNewAlert);
            this.Controls.Add(this.cmbAlert);
            this.Name = "ucGeneralAlert";
            this.Size = new System.Drawing.Size(1400, 900);
            this.pnlAlertLocator.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.pnlResponseLocator.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbAlert;
        private System.Windows.Forms.Button cmdNewAlert;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlAlertLocator;
        private Custom_Controls.ccCustomTreeView cctvAlertLocator;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbAlertType;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbAlertPathContext;
        private System.Windows.Forms.ListBox lsbAvailableResponses;
        private System.Windows.Forms.ListBox lsbCurrentResponses;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel pnlResponseLocator;
        private Custom_Controls.ccCustomTreeView cctvResponseLocator;
        private System.Windows.Forms.ComboBox cmbResponseSpecialKey;
        private System.Windows.Forms.TextBox txtResponsenputText;
        private System.Windows.Forms.ComboBox cmbResponseInputType;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbResponseTargetProperty;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button cmdSave;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblErrorMessage;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Button cmdReloadActivity;
        private System.Windows.Forms.Button cmdLoadSelectedActivity;
    }
}
