
namespace LearnMe.User_Controls
{
    partial class ucExecutionConfig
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
            this.cmb_Config_Automation_Environment = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtConfig_Environment_URL = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.cmb_Config_Automation_BrowserVersion = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmb_Config_Automation_BrowserType = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.cmdNewEnvironment = new System.Windows.Forms.Button();
            this.cmdSaveEnvironment = new System.Windows.Forms.Button();
            this.cmdEditEnvironment = new System.Windows.Forms.Button();
            this.cmdCancel = new System.Windows.Forms.Button();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmb_Config_Automation_Environment
            // 
            this.cmb_Config_Automation_Environment.FormattingEnabled = true;
            this.cmb_Config_Automation_Environment.Location = new System.Drawing.Point(79, 14);
            this.cmb_Config_Automation_Environment.Name = "cmb_Config_Automation_Environment";
            this.cmb_Config_Automation_Environment.Size = new System.Drawing.Size(1692, 21);
            this.cmb_Config_Automation_Environment.TabIndex = 5;
            this.cmb_Config_Automation_Environment.SelectionChangeCommitted += new System.EventHandler(this.cmb_Config_Automation_Environment_SelectionChangeCommitted);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Environment:";
            // 
            // txtConfig_Environment_URL
            // 
            this.txtConfig_Environment_URL.Location = new System.Drawing.Point(79, 54);
            this.txtConfig_Environment_URL.Name = "txtConfig_Environment_URL";
            this.txtConfig_Environment_URL.Size = new System.Drawing.Size(1692, 20);
            this.txtConfig_Environment_URL.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(39, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "URL :";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.cmdCancel);
            this.tabPage1.Controls.Add(this.cmdSaveEnvironment);
            this.tabPage1.Controls.Add(this.cmdNewEnvironment);
            this.tabPage1.Controls.Add(this.cmdEditEnvironment);
            this.tabPage1.Controls.Add(this.cmb_Config_Automation_Environment);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.txtConfig_Environment_URL);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1846, 85);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Environment";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // cmb_Config_Automation_BrowserVersion
            // 
            this.cmb_Config_Automation_BrowserVersion.FormattingEnabled = true;
            this.cmb_Config_Automation_BrowserVersion.Location = new System.Drawing.Point(98, 57);
            this.cmb_Config_Automation_BrowserVersion.Name = "cmb_Config_Automation_BrowserVersion";
            this.cmb_Config_Automation_BrowserVersion.Size = new System.Drawing.Size(1673, 21);
            this.cmb_Config_Automation_BrowserVersion.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Browser Version:";
            // 
            // cmb_Config_Automation_BrowserType
            // 
            this.cmb_Config_Automation_BrowserType.FormattingEnabled = true;
            this.cmb_Config_Automation_BrowserType.Location = new System.Drawing.Point(98, 17);
            this.cmb_Config_Automation_BrowserType.Name = "cmb_Config_Automation_BrowserType";
            this.cmb_Config_Automation_BrowserType.Size = new System.Drawing.Size(1673, 21);
            this.cmb_Config_Automation_BrowserType.TabIndex = 1;
            this.cmb_Config_Automation_BrowserType.SelectionChangeCommitted += new System.EventHandler(this.cmb_Config_Automation_BrowserType_SelectionChangeCommitted);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 24);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Browser Type :";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.cmb_Config_Automation_BrowserVersion);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.cmb_Config_Automation_BrowserType);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1846, 85);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Browser";
            this.tabPage2.UseVisualStyleBackColor = true;
            this.tabPage2.Visible = false;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(-4, -4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1854, 111);
            this.tabControl1.TabIndex = 0;
            // 
            // cmdNewEnvironment
            // 
            this.cmdNewEnvironment.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.new_icon;
            this.cmdNewEnvironment.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdNewEnvironment.Location = new System.Drawing.Point(1809, 13);
            this.cmdNewEnvironment.Name = "cmdNewEnvironment";
            this.cmdNewEnvironment.Size = new System.Drawing.Size(26, 23);
            this.cmdNewEnvironment.TabIndex = 7;
            this.cmdNewEnvironment.UseVisualStyleBackColor = true;
            this.cmdNewEnvironment.Click += new System.EventHandler(this.cmdNewEnvironment_Click);
            // 
            // cmdSaveEnvironment
            // 
            this.cmdSaveEnvironment.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.save_icon;
            this.cmdSaveEnvironment.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdSaveEnvironment.Location = new System.Drawing.Point(1777, 52);
            this.cmdSaveEnvironment.Name = "cmdSaveEnvironment";
            this.cmdSaveEnvironment.Size = new System.Drawing.Size(26, 23);
            this.cmdSaveEnvironment.TabIndex = 8;
            this.cmdSaveEnvironment.UseVisualStyleBackColor = true;
            this.cmdSaveEnvironment.Click += new System.EventHandler(this.cmdSaveEnvironment_Click);
            // 
            // cmdEditEnvironment
            // 
            this.cmdEditEnvironment.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.edit_icon2;
            this.cmdEditEnvironment.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdEditEnvironment.Location = new System.Drawing.Point(1777, 13);
            this.cmdEditEnvironment.Name = "cmdEditEnvironment";
            this.cmdEditEnvironment.Size = new System.Drawing.Size(26, 23);
            this.cmdEditEnvironment.TabIndex = 6;
            this.cmdEditEnvironment.UseVisualStyleBackColor = true;
            this.cmdEditEnvironment.Click += new System.EventHandler(this.cmdEditEnvironment_Click);
            // 
            // cmdCancel
            // 
            this.cmdCancel.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.cancel_icon;
            this.cmdCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdCancel.Location = new System.Drawing.Point(1809, 53);
            this.cmdCancel.Name = "cmdCancel";
            this.cmdCancel.Size = new System.Drawing.Size(26, 23);
            this.cmdCancel.TabIndex = 9;
            this.cmdCancel.UseVisualStyleBackColor = true;
            this.cmdCancel.Click += new System.EventHandler(this.cmdCancel_Click);
            // 
            // ucExecutionConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabControl1);
            this.Name = "ucExecutionConfig";
            this.Size = new System.Drawing.Size(1851, 110);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cmb_Config_Automation_Environment;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtConfig_Environment_URL;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.ComboBox cmb_Config_Automation_BrowserVersion;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmb_Config_Automation_BrowserType;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.Button cmdSaveEnvironment;
        private System.Windows.Forms.Button cmdNewEnvironment;
        private System.Windows.Forms.Button cmdEditEnvironment;
        private System.Windows.Forms.Button cmdCancel;
    }
}
