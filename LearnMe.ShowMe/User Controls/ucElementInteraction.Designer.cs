namespace LearnMe.User_Controls
{
    partial class ucElementInteraction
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
            pnlInteractionOptions = new Panel();
            label4 = new Label();
            chkInteraction_Preselect = new CheckBox();
            txtIntreraction_InputText = new TextBox();
            label3 = new Label();
            label2 = new Label();
            chkInteraction_UseDataValue = new CheckBox();
            cmbInteraction_SpecialKey = new ComboBox();
            label1 = new Label();
            cmbInteraction_InputType = new ComboBox();
            label11 = new Label();
            ucelElementLocator = new ucElementLocator();
            pnlIdentificationOptions = new Panel();
            label5 = new Label();
            chkIdentification_UseConstantIdentifier = new CheckBox();
            txtIdentification_ConstantIdentifier = new TextBox();
            label6 = new Label();
            label7 = new Label();
            chkIdentification_UseFindRule = new CheckBox();
            cmdSave = new Button();
            pnlInteractionOptions.SuspendLayout();
            pnlIdentificationOptions.SuspendLayout();
            SuspendLayout();
            // 
            // pnlInteractionOptions
            // 
            pnlInteractionOptions.Controls.Add(label4);
            pnlInteractionOptions.Controls.Add(chkInteraction_Preselect);
            pnlInteractionOptions.Controls.Add(txtIntreraction_InputText);
            pnlInteractionOptions.Controls.Add(label3);
            pnlInteractionOptions.Controls.Add(label2);
            pnlInteractionOptions.Controls.Add(chkInteraction_UseDataValue);
            pnlInteractionOptions.Controls.Add(cmbInteraction_SpecialKey);
            pnlInteractionOptions.Controls.Add(label1);
            pnlInteractionOptions.Controls.Add(cmbInteraction_InputType);
            pnlInteractionOptions.Controls.Add(label11);
            pnlInteractionOptions.Location = new Point(8, 776);
            pnlInteractionOptions.Margin = new Padding(5, 6, 5, 6);
            pnlInteractionOptions.Name = "pnlInteractionOptions";
            pnlInteractionOptions.Size = new Size(831, 83);
            pnlInteractionOptions.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 6.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(642, 10);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(74, 16);
            label4.TabIndex = 34;
            label4.Text = "Pre-select :";
            // 
            // chkInteraction_Preselect
            // 
            chkInteraction_Preselect.AutoSize = true;
            chkInteraction_Preselect.Location = new Point(642, 40);
            chkInteraction_Preselect.Margin = new Padding(5, 6, 5, 6);
            chkInteraction_Preselect.Name = "chkInteraction_Preselect";
            chkInteraction_Preselect.Size = new Size(22, 21);
            chkInteraction_Preselect.TabIndex = 33;
            chkInteraction_Preselect.UseVisualStyleBackColor = true;
            // 
            // txtIntreraction_InputText
            // 
            txtIntreraction_InputText.Font = new Font("Microsoft Sans Serif", 6.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtIntreraction_InputText.Location = new Point(445, 40);
            txtIntreraction_InputText.Margin = new Padding(5, 6, 5, 6);
            txtIntreraction_InputText.Name = "txtIntreraction_InputText";
            txtIntreraction_InputText.Size = new Size(184, 22);
            txtIntreraction_InputText.TabIndex = 32;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 6.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(440, 10);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(70, 16);
            label3.TabIndex = 31;
            label3.Text = "Input Text :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 6.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(302, 8);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(111, 16);
            label2.TabIndex = 30;
            label2.Text = "Input Data Value :";
            // 
            // chkInteraction_UseDataValue
            // 
            chkInteraction_UseDataValue.AutoSize = true;
            chkInteraction_UseDataValue.Location = new Point(303, 39);
            chkInteraction_UseDataValue.Margin = new Padding(5, 6, 5, 6);
            chkInteraction_UseDataValue.Name = "chkInteraction_UseDataValue";
            chkInteraction_UseDataValue.Size = new Size(22, 21);
            chkInteraction_UseDataValue.TabIndex = 29;
            chkInteraction_UseDataValue.UseVisualStyleBackColor = true;
            chkInteraction_UseDataValue.CheckedChanged += ChkInteraction_UseDataValue_CheckedChanged;
            // 
            // cmbInteraction_SpecialKey
            // 
            cmbInteraction_SpecialKey.Font = new Font("Microsoft Sans Serif", 6.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbInteraction_SpecialKey.FormattingEnabled = true;
            cmbInteraction_SpecialKey.Location = new Point(162, 35);
            cmbInteraction_SpecialKey.Margin = new Padding(5, 6, 5, 6);
            cmbInteraction_SpecialKey.Name = "cmbInteraction_SpecialKey";
            cmbInteraction_SpecialKey.Size = new Size(131, 24);
            cmbInteraction_SpecialKey.TabIndex = 20;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 6.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(160, 6);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(85, 16);
            label1.TabIndex = 19;
            label1.Text = "Special Key :";
            // 
            // cmbInteraction_InputType
            // 
            cmbInteraction_InputType.Font = new Font("Microsoft Sans Serif", 6.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbInteraction_InputType.FormattingEnabled = true;
            cmbInteraction_InputType.Location = new Point(8, 35);
            cmbInteraction_InputType.Margin = new Padding(5, 6, 5, 6);
            cmbInteraction_InputType.Name = "cmbInteraction_InputType";
            cmbInteraction_InputType.Size = new Size(139, 24);
            cmbInteraction_InputType.TabIndex = 18;
            cmbInteraction_InputType.SelectedIndexChanged += CmbInteraction_InputType_SelectedIndexChanged;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 6.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(5, 6);
            label11.Margin = new Padding(5, 0, 5, 0);
            label11.Name = "label11";
            label11.Size = new Size(76, 16);
            label11.TabIndex = 17;
            label11.Text = "Input Type :";
            // 
            // ucelElementLocator
            // 
            ucelElementLocator.BackColor = SystemColors.Control;
            ucelElementLocator.Location = new Point(0, 0);
            ucelElementLocator.Margin = new Padding(8, 12, 8, 12);
            ucelElementLocator.Name = "ucelElementLocator";
            ucelElementLocator.Size = new Size(836, 696);
            ucelElementLocator.TabIndex = 0;
            // 
            // pnlIdentificationOptions
            // 
            pnlIdentificationOptions.Controls.Add(label5);
            pnlIdentificationOptions.Controls.Add(chkIdentification_UseConstantIdentifier);
            pnlIdentificationOptions.Controls.Add(txtIdentification_ConstantIdentifier);
            pnlIdentificationOptions.Controls.Add(label6);
            pnlIdentificationOptions.Controls.Add(label7);
            pnlIdentificationOptions.Controls.Add(chkIdentification_UseFindRule);
            pnlIdentificationOptions.Location = new Point(13, 695);
            pnlIdentificationOptions.Margin = new Padding(5, 6, 5, 6);
            pnlIdentificationOptions.Name = "pnlIdentificationOptions";
            pnlIdentificationOptions.Size = new Size(826, 83);
            pnlIdentificationOptions.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 6.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(214, 17);
            label5.Margin = new Padding(5, 0, 5, 0);
            label5.Name = "label5";
            label5.Size = new Size(146, 16);
            label5.TabIndex = 34;
            label5.Text = "Use Constant Identifier :";
            // 
            // chkIdentification_UseConstantIdentifier
            // 
            chkIdentification_UseConstantIdentifier.AutoSize = true;
            chkIdentification_UseConstantIdentifier.Location = new Point(214, 47);
            chkIdentification_UseConstantIdentifier.Margin = new Padding(5, 6, 5, 6);
            chkIdentification_UseConstantIdentifier.Name = "chkIdentification_UseConstantIdentifier";
            chkIdentification_UseConstantIdentifier.Size = new Size(22, 21);
            chkIdentification_UseConstantIdentifier.TabIndex = 33;
            chkIdentification_UseConstantIdentifier.UseVisualStyleBackColor = true;
            // 
            // txtIdentification_ConstantIdentifier
            // 
            txtIdentification_ConstantIdentifier.Font = new Font("Microsoft Sans Serif", 6.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtIdentification_ConstantIdentifier.Location = new Point(397, 47);
            txtIdentification_ConstantIdentifier.Margin = new Padding(5, 6, 5, 6);
            txtIdentification_ConstantIdentifier.Name = "txtIdentification_ConstantIdentifier";
            txtIdentification_ConstantIdentifier.Size = new Size(412, 22);
            txtIdentification_ConstantIdentifier.TabIndex = 32;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 6.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(392, 17);
            label6.Margin = new Padding(5, 0, 5, 0);
            label6.Name = "label6";
            label6.Size = new Size(115, 16);
            label6.TabIndex = 31;
            label6.Text = "Constant Identifier:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 6.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(16, 17);
            label7.Margin = new Padding(5, 0, 5, 0);
            label7.Name = "label7";
            label7.Size = new Size(141, 16);
            label7.TabIndex = 30;
            label7.Text = "Use Locator Definition:";
            // 
            // chkIdentification_UseFindRule
            // 
            chkIdentification_UseFindRule.AutoSize = true;
            chkIdentification_UseFindRule.Location = new Point(16, 48);
            chkIdentification_UseFindRule.Margin = new Padding(5, 6, 5, 6);
            chkIdentification_UseFindRule.Name = "chkIdentification_UseFindRule";
            chkIdentification_UseFindRule.Size = new Size(22, 21);
            chkIdentification_UseFindRule.TabIndex = 29;
            chkIdentification_UseFindRule.UseVisualStyleBackColor = true;
            // 
            // cmdSave
            // 
            cmdSave.Location = new Point(727, 868);
            cmdSave.Name = "cmdSave";
            cmdSave.Size = new Size(112, 34);
            cmdSave.TabIndex = 3;
            cmdSave.Text = "Save";
            cmdSave.UseVisualStyleBackColor = true;
            cmdSave.Click += cmdSave_Click;
            // 
            // ucElementInteraction
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(cmdSave);
            Controls.Add(pnlIdentificationOptions);
            Controls.Add(ucelElementLocator);
            Controls.Add(pnlInteractionOptions);
            Margin = new Padding(5, 6, 5, 6);
            Name = "ucElementInteraction";
            Size = new Size(874, 910);
            pnlInteractionOptions.ResumeLayout(false);
            pnlInteractionOptions.PerformLayout();
            pnlIdentificationOptions.ResumeLayout(false);
            pnlIdentificationOptions.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ucElementLocator ucelElementLocator;
        private System.Windows.Forms.Panel pnlInteractionOptions;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cmbInteraction_SpecialKey;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbInteraction_InputType;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox chkInteraction_UseDataValue;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox chkInteraction_Preselect;
        private System.Windows.Forms.TextBox txtIntreraction_InputText;
        private Panel pnlIdentificationOptions;
        private Label label5;
        private CheckBox chkIdentification_UseConstantIdentifier;
        private TextBox txtIdentification_ConstantIdentifier;
        private Label label6;
        private Label label7;
        private CheckBox chkIdentification_UseFindRule;
        private Button cmdSave;
    }
}
