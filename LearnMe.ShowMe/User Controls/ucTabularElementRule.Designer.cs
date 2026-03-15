namespace LearnMe.User_Controls
{
    partial class ucTabularElementRule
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
            this.tbcMain = new System.Windows.Forms.TabControl();
            this.tbpRowLocator = new System.Windows.Forms.TabPage();
            this.uceiRowScope = new LearnMe.User_Controls.ucElementInteraction();
            this.tbpColumnHeader = new System.Windows.Forms.TabPage();
            this.uceiColumnHeaderDefintion = new LearnMe.User_Controls.ucElementInteraction();
            this.tbpCellValue = new System.Windows.Forms.TabPage();
            this.pnlCellDef_Detail = new System.Windows.Forms.Panel();
            this.pnlCellDef_Options = new System.Windows.Forms.Panel();
            this.cmdCellDef_New = new System.Windows.Forms.Button();
            this.cmdCellDef_Cancel = new System.Windows.Forms.Button();
            this.cmdCellDef_Save = new System.Windows.Forms.Button();
            this.txtCellDef_DefinitionName = new System.Windows.Forms.TextBox();
            this.cmdCellDef_Delete = new System.Windows.Forms.Button();
            this.cmdCellDef_Edit = new System.Windows.Forms.Button();
            this.cmbCellDef_DefinitionList = new System.Windows.Forms.ComboBox();
            this.tbcMain.SuspendLayout();
            this.tbpRowLocator.SuspendLayout();
            this.tbpColumnHeader.SuspendLayout();
            this.tbpCellValue.SuspendLayout();
            this.pnlCellDef_Options.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbcMain
            // 
            this.tbcMain.Controls.Add(this.tbpRowLocator);
            this.tbcMain.Controls.Add(this.tbpColumnHeader);
            this.tbcMain.Controls.Add(this.tbpCellValue);
            this.tbcMain.Location = new System.Drawing.Point(0, 7);
            this.tbcMain.Name = "tbcMain";
            this.tbcMain.SelectedIndex = 0;
            this.tbcMain.Size = new System.Drawing.Size(764, 930);
            this.tbcMain.TabIndex = 0;
            // 
            // tbpRowLocator
            // 
            this.tbpRowLocator.Controls.Add(this.uceiRowScope);
            this.tbpRowLocator.Location = new System.Drawing.Point(4, 22);
            this.tbpRowLocator.Name = "tbpRowLocator";
            this.tbpRowLocator.Padding = new System.Windows.Forms.Padding(3);
            this.tbpRowLocator.Size = new System.Drawing.Size(756, 904);
            this.tbpRowLocator.TabIndex = 0;
            this.tbpRowLocator.Text = "Row Scope";
            this.tbpRowLocator.UseVisualStyleBackColor = true;
            // 
            // uceiRowScope
            // 
            this.uceiRowScope.Location = new System.Drawing.Point(0, 7);
            this.uceiRowScope.Name = "uceiRowScope";
            this.uceiRowScope.Size = new System.Drawing.Size(726, 815);
            this.uceiRowScope.TabIndex = 0;
            // 
            // tbpColumnHeader
            // 
            this.tbpColumnHeader.Controls.Add(this.uceiColumnHeaderDefintion);
            this.tbpColumnHeader.Location = new System.Drawing.Point(4, 22);
            this.tbpColumnHeader.Name = "tbpColumnHeader";
            this.tbpColumnHeader.Padding = new System.Windows.Forms.Padding(3);
            this.tbpColumnHeader.Size = new System.Drawing.Size(756, 904);
            this.tbpColumnHeader.TabIndex = 2;
            this.tbpColumnHeader.Text = "Column Header Definition";
            this.tbpColumnHeader.UseVisualStyleBackColor = true;
            // 
            // uceiColumnHeaderDefintion
            // 
            this.uceiColumnHeaderDefintion.Location = new System.Drawing.Point(0, 7);
            this.uceiColumnHeaderDefintion.Name = "uceiColumnHeaderDefintion";
            this.uceiColumnHeaderDefintion.Size = new System.Drawing.Size(732, 992);
            this.uceiColumnHeaderDefintion.TabIndex = 0;
            // 
            // tbpCellValue
            // 
            this.tbpCellValue.Controls.Add(this.pnlCellDef_Detail);
            this.tbpCellValue.Controls.Add(this.pnlCellDef_Options);
            this.tbpCellValue.Location = new System.Drawing.Point(4, 22);
            this.tbpCellValue.Name = "tbpCellValue";
            this.tbpCellValue.Padding = new System.Windows.Forms.Padding(3);
            this.tbpCellValue.Size = new System.Drawing.Size(756, 904);
            this.tbpCellValue.TabIndex = 4;
            this.tbpCellValue.Text = "Cell Value Definition";
            this.tbpCellValue.UseVisualStyleBackColor = true;
            // 
            // pnlCellDef_Detail
            // 
            this.pnlCellDef_Detail.Location = new System.Drawing.Point(6, 70);
            this.pnlCellDef_Detail.Name = "pnlCellDef_Detail";
            this.pnlCellDef_Detail.Size = new System.Drawing.Size(744, 828);
            this.pnlCellDef_Detail.TabIndex = 2;
            // 
            // pnlCellDef_Options
            // 
            this.pnlCellDef_Options.Controls.Add(this.cmdCellDef_New);
            this.pnlCellDef_Options.Controls.Add(this.cmdCellDef_Cancel);
            this.pnlCellDef_Options.Controls.Add(this.cmdCellDef_Save);
            this.pnlCellDef_Options.Controls.Add(this.txtCellDef_DefinitionName);
            this.pnlCellDef_Options.Controls.Add(this.cmdCellDef_Delete);
            this.pnlCellDef_Options.Controls.Add(this.cmdCellDef_Edit);
            this.pnlCellDef_Options.Controls.Add(this.cmbCellDef_DefinitionList);
            this.pnlCellDef_Options.Location = new System.Drawing.Point(6, 3);
            this.pnlCellDef_Options.Name = "pnlCellDef_Options";
            this.pnlCellDef_Options.Size = new System.Drawing.Size(744, 61);
            this.pnlCellDef_Options.TabIndex = 1;
            // 
            // cmdCellDef_New
            // 
            this.cmdCellDef_New.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.new_icon;
            this.cmdCellDef_New.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdCellDef_New.Location = new System.Drawing.Point(342, 26);
            this.cmdCellDef_New.Name = "cmdCellDef_New";
            this.cmdCellDef_New.Size = new System.Drawing.Size(30, 30);
            this.cmdCellDef_New.TabIndex = 6;
            this.cmdCellDef_New.UseVisualStyleBackColor = true;
            this.cmdCellDef_New.Click += new System.EventHandler(this.CmdCellDef_New_Click);
            // 
            // cmdCellDef_Cancel
            // 
            this.cmdCellDef_Cancel.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.cancel_icon;
            this.cmdCellDef_Cancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdCellDef_Cancel.Location = new System.Drawing.Point(712, 26);
            this.cmdCellDef_Cancel.Name = "cmdCellDef_Cancel";
            this.cmdCellDef_Cancel.Size = new System.Drawing.Size(30, 30);
            this.cmdCellDef_Cancel.TabIndex = 5;
            this.cmdCellDef_Cancel.UseVisualStyleBackColor = true;
            this.cmdCellDef_Cancel.Click += new System.EventHandler(this.CmdCellDef_Cancel_Click);
            // 
            // cmdCellDef_Save
            // 
            this.cmdCellDef_Save.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.save_icon;
            this.cmdCellDef_Save.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdCellDef_Save.Location = new System.Drawing.Point(677, 26);
            this.cmdCellDef_Save.Name = "cmdCellDef_Save";
            this.cmdCellDef_Save.Size = new System.Drawing.Size(30, 30);
            this.cmdCellDef_Save.TabIndex = 4;
            this.cmdCellDef_Save.UseVisualStyleBackColor = true;
            this.cmdCellDef_Save.Click += new System.EventHandler(this.CmdCellDef_Save_Click);
            // 
            // txtCellDef_DefinitionName
            // 
            this.txtCellDef_DefinitionName.Location = new System.Drawing.Point(377, 4);
            this.txtCellDef_DefinitionName.Name = "txtCellDef_DefinitionName";
            this.txtCellDef_DefinitionName.Size = new System.Drawing.Size(364, 20);
            this.txtCellDef_DefinitionName.TabIndex = 3;
            // 
            // cmdCellDef_Delete
            // 
            this.cmdCellDef_Delete.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.delete_icon2;
            this.cmdCellDef_Delete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.cmdCellDef_Delete.Location = new System.Drawing.Point(307, 26);
            this.cmdCellDef_Delete.Name = "cmdCellDef_Delete";
            this.cmdCellDef_Delete.Size = new System.Drawing.Size(30, 30);
            this.cmdCellDef_Delete.TabIndex = 2;
            this.cmdCellDef_Delete.UseVisualStyleBackColor = true;
            this.cmdCellDef_Delete.Click += new System.EventHandler(this.CmdCellDef_Delete_Click);
            // 
            // cmdCellDef_Edit
            // 
            this.cmdCellDef_Edit.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.edit_icon2;
            this.cmdCellDef_Edit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.cmdCellDef_Edit.Location = new System.Drawing.Point(272, 26);
            this.cmdCellDef_Edit.Name = "cmdCellDef_Edit";
            this.cmdCellDef_Edit.Size = new System.Drawing.Size(30, 30);
            this.cmdCellDef_Edit.TabIndex = 1;
            this.cmdCellDef_Edit.UseVisualStyleBackColor = true;
            this.cmdCellDef_Edit.Click += new System.EventHandler(this.CmdCellDef_Edit_Click);
            // 
            // cmbCellDef_DefinitionList
            // 
            this.cmbCellDef_DefinitionList.FormattingEnabled = true;
            this.cmbCellDef_DefinitionList.Location = new System.Drawing.Point(3, 3);
            this.cmbCellDef_DefinitionList.Name = "cmbCellDef_DefinitionList";
            this.cmbCellDef_DefinitionList.Size = new System.Drawing.Size(368, 21);
            this.cmbCellDef_DefinitionList.TabIndex = 0;
            this.cmbCellDef_DefinitionList.SelectionChangeCommitted += new System.EventHandler(this.CmbCellDef_DefinitionList_SelectedIndexChanged);
            // 
            // ucTabularElementRule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tbcMain);
            this.Name = "ucTabularElementRule";
            this.Size = new System.Drawing.Size(782, 946);
            this.tbcMain.ResumeLayout(false);
            this.tbpRowLocator.ResumeLayout(false);
            this.tbpColumnHeader.ResumeLayout(false);
            this.tbpCellValue.ResumeLayout(false);
            this.pnlCellDef_Options.ResumeLayout(false);
            this.pnlCellDef_Options.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbcMain;
        private System.Windows.Forms.TabPage tbpRowLocator;
        private System.Windows.Forms.TabPage tbpColumnHeader;
        private System.Windows.Forms.TabPage tbpCellValue;
        private ucElementInteraction uceiRowScope;
        private ucElementInteraction uceiColumnHeaderDefintion;
        private System.Windows.Forms.Panel pnlCellDef_Detail;
        private System.Windows.Forms.Panel pnlCellDef_Options;
        private System.Windows.Forms.Button cmdCellDef_New;
        private System.Windows.Forms.Button cmdCellDef_Cancel;
        private System.Windows.Forms.Button cmdCellDef_Save;
        private System.Windows.Forms.TextBox txtCellDef_DefinitionName;
        private System.Windows.Forms.Button cmdCellDef_Delete;
        private System.Windows.Forms.Button cmdCellDef_Edit;
        private System.Windows.Forms.ComboBox cmbCellDef_DefinitionList;
    }
}
