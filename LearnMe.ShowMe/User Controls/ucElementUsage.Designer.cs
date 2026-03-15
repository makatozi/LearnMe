namespace LearnMe.User_Controls
{
    partial class ucElementUsage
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
            tbcMain = new TabControl();
            tbpInputRule = new TabPage();
            cmbInputRule_ElementType = new ComboBox();
            label2 = new Label();
            tbcInputRule_Main = new TabControl();
            tbpInputRule_CustomInvoke = new TabPage();
            uceiInputRule_CustomInvoke_Selector = new ucElementInteraction();
            tbpInputRule_FindValue = new TabPage();
            uceiInputRule_FindValue_Selector = new ucElementInteraction();
            tbpInputRule_SetValue = new TabPage();
            uceisInputRule_SetValue_Selector = new ucElementInteractionSequence();
            tbpInputRule_CustomDismiss = new TabPage();
            uceiInputRule_CustomDismissal_Locator = new ucElementInteraction();
            tbpReadRule = new TabPage();
            uceiReadRule_Locator = new ucElementInteraction();
            cmbReadRule_ElementType = new ComboBox();
            label34 = new Label();
            tbpTabularRule = new TabPage();
            ucteTabularRule_Definition = new ucTabularElementRule();
            tbcMain.SuspendLayout();
            tbpInputRule.SuspendLayout();
            tbcInputRule_Main.SuspendLayout();
            tbpInputRule_CustomInvoke.SuspendLayout();
            tbpInputRule_FindValue.SuspendLayout();
            tbpInputRule_SetValue.SuspendLayout();
            tbpInputRule_CustomDismiss.SuspendLayout();
            tbpReadRule.SuspendLayout();
            tbpTabularRule.SuspendLayout();
            SuspendLayout();
            // 
            // tbcMain
            // 
            tbcMain.Controls.Add(tbpInputRule);
            tbcMain.Controls.Add(tbpReadRule);
            tbcMain.Controls.Add(tbpTabularRule);
            tbcMain.Location = new Point(0, 6);
            tbcMain.Margin = new Padding(5, 6, 5, 6);
            tbcMain.Name = "tbcMain";
            tbcMain.SelectedIndex = 0;
            tbcMain.Size = new Size(1303, 1414);
            tbcMain.TabIndex = 1;
            // 
            // tbpInputRule
            // 
            tbpInputRule.BackColor = Color.Transparent;
            tbpInputRule.Controls.Add(cmbInputRule_ElementType);
            tbpInputRule.Controls.Add(label2);
            tbpInputRule.Controls.Add(tbcInputRule_Main);
            tbpInputRule.Location = new Point(4, 34);
            tbpInputRule.Margin = new Padding(5, 6, 5, 6);
            tbpInputRule.Name = "tbpInputRule";
            tbpInputRule.Padding = new Padding(5, 6, 5, 6);
            tbpInputRule.Size = new Size(1295, 1376);
            tbpInputRule.TabIndex = 0;
            tbpInputRule.Text = "Input Rule";
            // 
            // cmbInputRule_ElementType
            // 
            cmbInputRule_ElementType.FormattingEnabled = true;
            cmbInputRule_ElementType.Location = new Point(152, 19);
            cmbInputRule_ElementType.Margin = new Padding(5, 6, 5, 6);
            cmbInputRule_ElementType.Name = "cmbInputRule_ElementType";
            cmbInputRule_ElementType.Size = new Size(1131, 33);
            cmbInputRule_ElementType.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 31);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(126, 25);
            label2.TabIndex = 1;
            label2.Text = "Element Type :";
            // 
            // tbcInputRule_Main
            // 
            tbcInputRule_Main.Controls.Add(tbpInputRule_CustomInvoke);
            tbcInputRule_Main.Controls.Add(tbpInputRule_FindValue);
            tbcInputRule_Main.Controls.Add(tbpInputRule_SetValue);
            tbcInputRule_Main.Controls.Add(tbpInputRule_CustomDismiss);
            tbcInputRule_Main.Location = new Point(7, 85);
            tbcInputRule_Main.Margin = new Padding(5, 6, 5, 6);
            tbcInputRule_Main.Name = "tbcInputRule_Main";
            tbcInputRule_Main.SelectedIndex = 0;
            tbcInputRule_Main.Size = new Size(1273, 1285);
            tbcInputRule_Main.TabIndex = 0;
            // 
            // tbpInputRule_CustomInvoke
            // 
            tbpInputRule_CustomInvoke.BackColor = Color.Transparent;
            tbpInputRule_CustomInvoke.Controls.Add(uceiInputRule_CustomInvoke_Selector);
            tbpInputRule_CustomInvoke.Location = new Point(4, 34);
            tbpInputRule_CustomInvoke.Margin = new Padding(5, 6, 5, 6);
            tbpInputRule_CustomInvoke.Name = "tbpInputRule_CustomInvoke";
            tbpInputRule_CustomInvoke.Padding = new Padding(5, 6, 5, 6);
            tbpInputRule_CustomInvoke.Size = new Size(1265, 1247);
            tbpInputRule_CustomInvoke.TabIndex = 2;
            tbpInputRule_CustomInvoke.Text = "Invoke Selector";
            // 
            // uceiInputRule_CustomInvoke_Selector
            // 
            uceiInputRule_CustomInvoke_Selector.BackColor = Color.Transparent;
            uceiInputRule_CustomInvoke_Selector.Location = new Point(8, 9);
            uceiInputRule_CustomInvoke_Selector.Margin = new Padding(8, 12, 8, 12);
            uceiInputRule_CustomInvoke_Selector.Name = "uceiInputRule_CustomInvoke_Selector";
            uceiInputRule_CustomInvoke_Selector.Size = new Size(1249, 1222);
            uceiInputRule_CustomInvoke_Selector.TabIndex = 0;
            // 
            // tbpInputRule_FindValue
            // 
            tbpInputRule_FindValue.Controls.Add(uceiInputRule_FindValue_Selector);
            tbpInputRule_FindValue.Location = new Point(4, 34);
            tbpInputRule_FindValue.Margin = new Padding(5, 6, 5, 6);
            tbpInputRule_FindValue.Name = "tbpInputRule_FindValue";
            tbpInputRule_FindValue.Padding = new Padding(5, 6, 5, 6);
            tbpInputRule_FindValue.Size = new Size(192, 62);
            tbpInputRule_FindValue.TabIndex = 0;
            tbpInputRule_FindValue.Text = "FindValue";
            tbpInputRule_FindValue.UseVisualStyleBackColor = true;
            // 
            // uceiInputRule_FindValue_Selector
            // 
            uceiInputRule_FindValue_Selector.Location = new Point(8, 0);
            uceiInputRule_FindValue_Selector.Margin = new Padding(8, 12, 8, 12);
            uceiInputRule_FindValue_Selector.Name = "uceiInputRule_FindValue_Selector";
            uceiInputRule_FindValue_Selector.Size = new Size(1249, 1239);
            uceiInputRule_FindValue_Selector.TabIndex = 0;
            // 
            // tbpInputRule_SetValue
            // 
            tbpInputRule_SetValue.Controls.Add(uceisInputRule_SetValue_Selector);
            tbpInputRule_SetValue.Location = new Point(4, 34);
            tbpInputRule_SetValue.Margin = new Padding(5, 6, 5, 6);
            tbpInputRule_SetValue.Name = "tbpInputRule_SetValue";
            tbpInputRule_SetValue.Padding = new Padding(5, 6, 5, 6);
            tbpInputRule_SetValue.Size = new Size(1265, 1247);
            tbpInputRule_SetValue.TabIndex = 1;
            tbpInputRule_SetValue.Text = "Set Value";
            tbpInputRule_SetValue.UseVisualStyleBackColor = true;
            // 
            // uceisInputRule_SetValue_Selector
            // 
            uceisInputRule_SetValue_Selector.Location = new Point(8, 0);
            uceisInputRule_SetValue_Selector.Margin = new Padding(8, 12, 8, 12);
            uceisInputRule_SetValue_Selector.Name = "uceisInputRule_SetValue_Selector";
            uceisInputRule_SetValue_Selector.Size = new Size(1244, 1095);
            uceisInputRule_SetValue_Selector.TabIndex = 0;
            // 
            // tbpInputRule_CustomDismiss
            // 
            tbpInputRule_CustomDismiss.Controls.Add(uceiInputRule_CustomDismissal_Locator);
            tbpInputRule_CustomDismiss.Location = new Point(4, 34);
            tbpInputRule_CustomDismiss.Margin = new Padding(5, 6, 5, 6);
            tbpInputRule_CustomDismiss.Name = "tbpInputRule_CustomDismiss";
            tbpInputRule_CustomDismiss.Padding = new Padding(5, 6, 5, 6);
            tbpInputRule_CustomDismiss.Size = new Size(192, 62);
            tbpInputRule_CustomDismiss.TabIndex = 3;
            tbpInputRule_CustomDismiss.Text = "Dismiss Selector";
            tbpInputRule_CustomDismiss.UseVisualStyleBackColor = true;
            // 
            // uceiInputRule_CustomDismissal_Locator
            // 
            uceiInputRule_CustomDismissal_Locator.Location = new Point(0, 13);
            uceiInputRule_CustomDismissal_Locator.Margin = new Padding(8, 12, 8, 12);
            uceiInputRule_CustomDismissal_Locator.Name = "uceiInputRule_CustomDismissal_Locator";
            uceiInputRule_CustomDismissal_Locator.Size = new Size(1220, 1635);
            uceiInputRule_CustomDismissal_Locator.TabIndex = 0;
            // 
            // tbpReadRule
            // 
            tbpReadRule.Controls.Add(uceiReadRule_Locator);
            tbpReadRule.Controls.Add(cmbReadRule_ElementType);
            tbpReadRule.Controls.Add(label34);
            tbpReadRule.Location = new Point(4, 34);
            tbpReadRule.Margin = new Padding(5, 6, 5, 6);
            tbpReadRule.Name = "tbpReadRule";
            tbpReadRule.Padding = new Padding(5, 6, 5, 6);
            tbpReadRule.Size = new Size(192, 62);
            tbpReadRule.TabIndex = 1;
            tbpReadRule.Text = "Read Rule";
            tbpReadRule.UseVisualStyleBackColor = true;
            // 
            // uceiReadRule_Locator
            // 
            uceiReadRule_Locator.Location = new Point(7, 85);
            uceiReadRule_Locator.Margin = new Padding(8, 12, 8, 12);
            uceiReadRule_Locator.Name = "uceiReadRule_Locator";
            uceiReadRule_Locator.Size = new Size(1265, 1687);
            uceiReadRule_Locator.TabIndex = 25;
            // 
            // cmbReadRule_ElementType
            // 
            cmbReadRule_ElementType.FormattingEnabled = true;
            cmbReadRule_ElementType.Location = new Point(152, 19);
            cmbReadRule_ElementType.Margin = new Padding(5, 6, 5, 6);
            cmbReadRule_ElementType.Name = "cmbReadRule_ElementType";
            cmbReadRule_ElementType.Size = new Size(1131, 33);
            cmbReadRule_ElementType.TabIndex = 24;
            // 
            // label34
            // 
            label34.AutoSize = true;
            label34.Location = new Point(17, 31);
            label34.Margin = new Padding(5, 0, 5, 0);
            label34.Name = "label34";
            label34.Size = new Size(126, 25);
            label34.TabIndex = 23;
            label34.Text = "Element Type :";
            // 
            // tbpTabularRule
            // 
            tbpTabularRule.Controls.Add(ucteTabularRule_Definition);
            tbpTabularRule.Location = new Point(4, 34);
            tbpTabularRule.Margin = new Padding(5, 6, 5, 6);
            tbpTabularRule.Name = "tbpTabularRule";
            tbpTabularRule.Padding = new Padding(5, 6, 5, 6);
            tbpTabularRule.Size = new Size(192, 62);
            tbpTabularRule.TabIndex = 2;
            tbpTabularRule.Text = "Tabular Rule";
            tbpTabularRule.UseVisualStyleBackColor = true;
            // 
            // ucteTabularRule_Definition
            // 
            ucteTabularRule_Definition.Location = new Point(0, 13);
            ucteTabularRule_Definition.Margin = new Padding(8, 12, 8, 12);
            ucteTabularRule_Definition.Name = "ucteTabularRule_Definition";
            ucteTabularRule_Definition.Size = new Size(1288, 1785);
            ucteTabularRule_Definition.TabIndex = 0;
            // 
            // ucElementUsage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tbcMain);
            Margin = new Padding(5, 6, 5, 6);
            Name = "ucElementUsage";
            Size = new Size(1307, 1430);
            tbcMain.ResumeLayout(false);
            tbpInputRule.ResumeLayout(false);
            tbpInputRule.PerformLayout();
            tbcInputRule_Main.ResumeLayout(false);
            tbpInputRule_CustomInvoke.ResumeLayout(false);
            tbpInputRule_FindValue.ResumeLayout(false);
            tbpInputRule_SetValue.ResumeLayout(false);
            tbpInputRule_CustomDismiss.ResumeLayout(false);
            tbpReadRule.ResumeLayout(false);
            tbpReadRule.PerformLayout();
            tbpTabularRule.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tbcMain;
        private System.Windows.Forms.TabPage tbpInputRule;
        private System.Windows.Forms.ComboBox cmbInputRule_ElementType;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabPage tbpReadRule;
        private System.Windows.Forms.ComboBox cmbReadRule_ElementType;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.TabControl tbcInputRule_Main;
        private System.Windows.Forms.TabPage tbpInputRule_CustomInvoke;
        private ucElementInteraction uceiInputRule_CustomInvoke_Selector;
        private System.Windows.Forms.TabPage tbpInputRule_FindValue;
        private ucElementInteraction uceiInputRule_FindValue_Selector;
        private System.Windows.Forms.TabPage tbpInputRule_SetValue;
        private System.Windows.Forms.TabPage tbpInputRule_CustomDismiss;
        private ucElementInteraction uceiInputRule_CustomDismissal_Locator;
        private ucElementInteraction uceiReadRule_Locator;
        private System.Windows.Forms.TabPage tbpTabularRule;
        private ucTabularElementRule ucteTabularRule_Definition;
        private ucElementInteractionSequence uceisInputRule_SetValue_Selector;
    }
}
