
namespace LearnMe.User_Controls
{
    partial class ucAdmin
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
            this.tbcAdmin = new System.Windows.Forms.TabControl();
            this.tbpAdmin_Alerts = new System.Windows.Forms.TabPage();
            this.ucGeneralAlert1 = new LearnMe.User_Controls.ucGeneralAlert();
            this.tbpAdmin_Functions = new System.Windows.Forms.TabPage();
            this.tbpProjects = new System.Windows.Forms.TabPage();
            this.tbpUsers = new System.Windows.Forms.TabPage();
            this.dgvProjects = new System.Windows.Forms.DataGridView();
            this.dyn_ProjectTitle = new System.Windows.Forms.TextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveProjectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tbcAdmin.SuspendLayout();
            this.tbpAdmin_Alerts.SuspendLayout();
            this.tbpProjects.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProjects)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbcAdmin
            // 
            this.tbcAdmin.Controls.Add(this.tbpAdmin_Alerts);
            this.tbcAdmin.Controls.Add(this.tbpAdmin_Functions);
            this.tbcAdmin.Controls.Add(this.tbpProjects);
            this.tbcAdmin.Controls.Add(this.tbpUsers);
            this.tbcAdmin.Location = new System.Drawing.Point(-3, -4);
            this.tbcAdmin.Name = "tbcAdmin";
            this.tbcAdmin.SelectedIndex = 0;
            this.tbcAdmin.Size = new System.Drawing.Size(1941, 995);
            this.tbcAdmin.TabIndex = 2;
            // 
            // tbpAdmin_Alerts
            // 
            this.tbpAdmin_Alerts.Controls.Add(this.ucGeneralAlert1);
            this.tbpAdmin_Alerts.Location = new System.Drawing.Point(4, 22);
            this.tbpAdmin_Alerts.Name = "tbpAdmin_Alerts";
            this.tbpAdmin_Alerts.Padding = new System.Windows.Forms.Padding(3);
            this.tbpAdmin_Alerts.Size = new System.Drawing.Size(1933, 969);
            this.tbpAdmin_Alerts.TabIndex = 0;
            this.tbpAdmin_Alerts.Text = "System Alerts";
            this.tbpAdmin_Alerts.UseVisualStyleBackColor = true;
            // 
            // ucGeneralAlert1
            // 
            this.ucGeneralAlert1.Location = new System.Drawing.Point(6, 6);
            this.ucGeneralAlert1.Name = "ucGeneralAlert1";
            this.ucGeneralAlert1.Size = new System.Drawing.Size(1830, 908);
            this.ucGeneralAlert1.TabIndex = 0;
            // 
            // tbpAdmin_Functions
            // 
            this.tbpAdmin_Functions.Location = new System.Drawing.Point(4, 22);
            this.tbpAdmin_Functions.Name = "tbpAdmin_Functions";
            this.tbpAdmin_Functions.Padding = new System.Windows.Forms.Padding(3);
            this.tbpAdmin_Functions.Size = new System.Drawing.Size(1933, 969);
            this.tbpAdmin_Functions.TabIndex = 1;
            this.tbpAdmin_Functions.Text = "Functions";
            this.tbpAdmin_Functions.UseVisualStyleBackColor = true;
            // 
            // tbpProjects
            // 
            this.tbpProjects.Controls.Add(this.dyn_ProjectTitle);
            this.tbpProjects.Controls.Add(this.dgvProjects);
            this.tbpProjects.Controls.Add(this.menuStrip1);
            this.tbpProjects.Location = new System.Drawing.Point(4, 22);
            this.tbpProjects.Name = "tbpProjects";
            this.tbpProjects.Padding = new System.Windows.Forms.Padding(3);
            this.tbpProjects.Size = new System.Drawing.Size(1933, 969);
            this.tbpProjects.TabIndex = 2;
            this.tbpProjects.Text = "Projects";
            this.tbpProjects.UseVisualStyleBackColor = true;
            // 
            // tbpUsers
            // 
            this.tbpUsers.Location = new System.Drawing.Point(4, 22);
            this.tbpUsers.Name = "tbpUsers";
            this.tbpUsers.Padding = new System.Windows.Forms.Padding(3);
            this.tbpUsers.Size = new System.Drawing.Size(1933, 969);
            this.tbpUsers.TabIndex = 3;
            this.tbpUsers.Text = "Users";
            this.tbpUsers.UseVisualStyleBackColor = true;
            // 
            // dgvProjects
            // 
            this.dgvProjects.AllowDrop = true;
            this.dgvProjects.AllowUserToAddRows = false;
            this.dgvProjects.AllowUserToDeleteRows = false;
            this.dgvProjects.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvProjects.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProjects.Location = new System.Drawing.Point(51, 67);
            this.dgvProjects.Name = "dgvProjects";
            this.dgvProjects.RowHeadersVisible = false;
            this.dgvProjects.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProjects.ShowEditingIcon = false;
            this.dgvProjects.Size = new System.Drawing.Size(120, 84);
            this.dgvProjects.TabIndex = 28;
            this.dgvProjects.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProjects_CellDoubleClick);
            this.dgvProjects.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dgvProjects_KeyUp);
            // 
            // dyn_ProjectTitle
            // 
            this.dyn_ProjectTitle.Location = new System.Drawing.Point(208, 131);
            this.dyn_ProjectTitle.Name = "dyn_ProjectTitle";
            this.dyn_ProjectTitle.Size = new System.Drawing.Size(100, 20);
            this.dyn_ProjectTitle.TabIndex = 29;
            this.dyn_ProjectTitle.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dyn_ProjectTitle_KeyDown);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(3, 3);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1927, 24);
            this.menuStrip1.TabIndex = 30;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.saveProjectToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // saveProjectToolStripMenuItem
            // 
            this.saveProjectToolStripMenuItem.Name = "saveProjectToolStripMenuItem";
            this.saveProjectToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.saveProjectToolStripMenuItem.Text = "Save";
            this.saveProjectToolStripMenuItem.Click += new System.EventHandler(this.saveProjectToolStripMenuItem_Click);
            // 
            // ucAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tbcAdmin);
            this.Name = "ucAdmin";
            this.Size = new System.Drawing.Size(1943, 998);
            this.tbcAdmin.ResumeLayout(false);
            this.tbpAdmin_Alerts.ResumeLayout(false);
            this.tbpProjects.ResumeLayout(false);
            this.tbpProjects.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProjects)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbcAdmin;
        private System.Windows.Forms.TabPage tbpAdmin_Alerts;
        private ucGeneralAlert ucGeneralAlert1;
        private System.Windows.Forms.TabPage tbpAdmin_Functions;
        private System.Windows.Forms.TabPage tbpProjects;
        private System.Windows.Forms.TabPage tbpUsers;
        private System.Windows.Forms.DataGridView dgvProjects;
        private System.Windows.Forms.TextBox dyn_ProjectTitle;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveProjectToolStripMenuItem;
    }
}
