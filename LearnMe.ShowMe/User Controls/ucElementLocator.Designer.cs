namespace LearnMe.User_Controls
{
    partial class ucElementLocator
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
            pnlLocator = new Panel();
            cctvLocator = new Custom_Controls.ccCustomTreeView();
            label31 = new Label();
            rdbLocatorDirection_Decendant = new RadioButton();
            gbxLocatorDirection = new GroupBox();
            rdbLocatorDirection_Ancestor = new RadioButton();
            tbcMain = new TabControl();
            tbpViaLocator = new TabPage();
            tbpViaActivity = new TabPage();
            cmbSelectionBasedActivity = new ComboBox();
            label33 = new Label();
            pnlLocator.SuspendLayout();
            gbxLocatorDirection.SuspendLayout();
            tbcMain.SuspendLayout();
            tbpViaLocator.SuspendLayout();
            tbpViaActivity.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLocator
            // 
            pnlLocator.BackColor = SystemColors.Control;
            pnlLocator.Controls.Add(cctvLocator);
            pnlLocator.Location = new Point(0, 0);
            pnlLocator.Margin = new Padding(5, 6, 5, 6);
            pnlLocator.Name = "pnlLocator";
            pnlLocator.Size = new Size(940, 1119);
            pnlLocator.TabIndex = 18;
            // 
            // cctvLocator
            // 
            cctvLocator.Location = new Point(7, 13);
            cctvLocator.Margin = new Padding(8, 12, 8, 12);
            cctvLocator.Name = "cctvLocator";
            cctvLocator.Size = new Size(925, 1094);
            cctvLocator.TabIndex = 0;
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Location = new Point(5, 27);
            label31.Margin = new Padding(5, 0, 5, 0);
            label31.Name = "label31";
            label31.Size = new Size(156, 25);
            label31.TabIndex = 28;
            label31.Text = "Locator Direction :";
            // 
            // rdbLocatorDirection_Decendant
            // 
            rdbLocatorDirection_Decendant.AutoSize = true;
            rdbLocatorDirection_Decendant.Location = new Point(177, 19);
            rdbLocatorDirection_Decendant.Margin = new Padding(5, 6, 5, 6);
            rdbLocatorDirection_Decendant.Name = "rdbLocatorDirection_Decendant";
            rdbLocatorDirection_Decendant.Size = new Size(122, 29);
            rdbLocatorDirection_Decendant.TabIndex = 29;
            rdbLocatorDirection_Decendant.TabStop = true;
            rdbLocatorDirection_Decendant.Text = "Decendant";
            rdbLocatorDirection_Decendant.UseVisualStyleBackColor = true;
            // 
            // gbxLocatorDirection
            // 
            gbxLocatorDirection.BackColor = SystemColors.Control;
            gbxLocatorDirection.Controls.Add(rdbLocatorDirection_Ancestor);
            gbxLocatorDirection.Controls.Add(label31);
            gbxLocatorDirection.Controls.Add(rdbLocatorDirection_Decendant);
            gbxLocatorDirection.Location = new Point(5, 1131);
            gbxLocatorDirection.Margin = new Padding(5, 6, 5, 6);
            gbxLocatorDirection.Name = "gbxLocatorDirection";
            gbxLocatorDirection.Padding = new Padding(5, 6, 5, 6);
            gbxLocatorDirection.Size = new Size(935, 67);
            gbxLocatorDirection.TabIndex = 30;
            gbxLocatorDirection.TabStop = false;
            // 
            // rdbLocatorDirection_Ancestor
            // 
            rdbLocatorDirection_Ancestor.AutoSize = true;
            rdbLocatorDirection_Ancestor.Location = new Point(350, 19);
            rdbLocatorDirection_Ancestor.Margin = new Padding(5, 6, 5, 6);
            rdbLocatorDirection_Ancestor.Name = "rdbLocatorDirection_Ancestor";
            rdbLocatorDirection_Ancestor.Size = new Size(107, 29);
            rdbLocatorDirection_Ancestor.TabIndex = 30;
            rdbLocatorDirection_Ancestor.TabStop = true;
            rdbLocatorDirection_Ancestor.Text = "Ancestor";
            rdbLocatorDirection_Ancestor.UseVisualStyleBackColor = true;
            // 
            // tbcMain
            // 
            tbcMain.Controls.Add(tbpViaLocator);
            tbcMain.Controls.Add(tbpViaActivity);
            tbcMain.Location = new Point(0, 0);
            tbcMain.Margin = new Padding(5, 6, 5, 6);
            tbcMain.Name = "tbcMain";
            tbcMain.SelectedIndex = 0;
            tbcMain.Size = new Size(960, 1250);
            tbcMain.TabIndex = 32;
            // 
            // tbpViaLocator
            // 
            tbpViaLocator.Controls.Add(pnlLocator);
            tbpViaLocator.Controls.Add(gbxLocatorDirection);
            tbpViaLocator.Location = new Point(4, 34);
            tbpViaLocator.Margin = new Padding(5, 6, 5, 6);
            tbpViaLocator.Name = "tbpViaLocator";
            tbpViaLocator.Padding = new Padding(5, 6, 5, 6);
            tbpViaLocator.Size = new Size(952, 1212);
            tbpViaLocator.TabIndex = 0;
            tbpViaLocator.Text = "Via Locator";
            tbpViaLocator.UseVisualStyleBackColor = true;
            // 
            // tbpViaActivity
            // 
            tbpViaActivity.Controls.Add(cmbSelectionBasedActivity);
            tbpViaActivity.Controls.Add(label33);
            tbpViaActivity.Location = new Point(4, 34);
            tbpViaActivity.Margin = new Padding(5, 6, 5, 6);
            tbpViaActivity.Name = "tbpViaActivity";
            tbpViaActivity.Padding = new Padding(5, 6, 5, 6);
            tbpViaActivity.Size = new Size(1274, 1681);
            tbpViaActivity.TabIndex = 1;
            tbpViaActivity.Text = "Via Activity";
            tbpViaActivity.UseVisualStyleBackColor = true;
            // 
            // cmbSelectionBasedActivity
            // 
            cmbSelectionBasedActivity.FormattingEnabled = true;
            cmbSelectionBasedActivity.Location = new Point(182, 12);
            cmbSelectionBasedActivity.Margin = new Padding(5, 6, 5, 6);
            cmbSelectionBasedActivity.Name = "cmbSelectionBasedActivity";
            cmbSelectionBasedActivity.Size = new Size(1074, 33);
            cmbSelectionBasedActivity.TabIndex = 21;
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Location = new Point(15, 19);
            label33.Margin = new Padding(5, 0, 5, 0);
            label33.Name = "label33";
            label33.Size = new Size(155, 25);
            label33.TabIndex = 20;
            label33.Text = "Selection Activity :";
            // 
            // ucElementLocator
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tbcMain);
            Margin = new Padding(5, 6, 5, 6);
            Name = "ucElementLocator";
            Size = new Size(966, 1254);
            Load += UcElementLocator_Load;
            pnlLocator.ResumeLayout(false);
            gbxLocatorDirection.ResumeLayout(false);
            gbxLocatorDirection.PerformLayout();
            tbcMain.ResumeLayout(false);
            tbpViaLocator.ResumeLayout(false);
            tbpViaActivity.ResumeLayout(false);
            tbpViaActivity.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlLocator;
        private Custom_Controls.ccCustomTreeView cctvLocator;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.RadioButton rdbLocatorDirection_Decendant;
        private System.Windows.Forms.GroupBox gbxLocatorDirection;
        private System.Windows.Forms.RadioButton rdbLocatorDirection_Ancestor;
        private System.Windows.Forms.TabControl tbcMain;
        private System.Windows.Forms.TabPage tbpViaLocator;
        private System.Windows.Forms.TabPage tbpViaActivity;
        private System.Windows.Forms.ComboBox cmbSelectionBasedActivity;
        private System.Windows.Forms.Label label33;
    }
}
