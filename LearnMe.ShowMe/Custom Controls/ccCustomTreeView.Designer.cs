namespace LearnMe.Custom_Controls
{
    partial class ccCustomTreeView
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ccCustomTreeView));
            this.cmdReset = new System.Windows.Forms.Button();
            this.cmdSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.tvMain = new System.Windows.Forms.TreeView();
            this.cmdReDefine = new System.Windows.Forms.Button();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.highlightToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.changeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsElementOptions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmElement_Copy = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmElement_Paste = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.unselectChildrenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setAsTargetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showAllChildrenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.InsertToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.cmsElementOptions.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmdReset
            // 
            this.cmdReset.Location = new System.Drawing.Point(442, 1);
            this.cmdReset.Name = "cmdReset";
            this.cmdReset.Size = new System.Drawing.Size(53, 23);
            this.cmdReset.TabIndex = 8;
            this.cmdReset.Text = "Reset";
            this.cmdReset.UseVisualStyleBackColor = true;
            this.cmdReset.Click += new System.EventHandler(this.CmdReset_Click);
            // 
            // cmdSearch
            // 
            this.cmdSearch.Location = new System.Drawing.Point(406, 1);
            this.cmdSearch.Name = "cmdSearch";
            this.cmdSearch.Size = new System.Drawing.Size(31, 23);
            this.cmdSearch.TabIndex = 7;
            this.cmdSearch.Text = "Go";
            this.cmdSearch.UseVisualStyleBackColor = true;
            this.cmdSearch.Click += new System.EventHandler(this.CmdSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(39, 3);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(361, 20);
            this.txtSearch.TabIndex = 6;
            this.txtSearch.KeyUp += new System.Windows.Forms.KeyEventHandler(this.TxtSearch_KeyUp);
            // 
            // tvMain
            // 
            this.tvMain.AllowDrop = true;
            this.tvMain.Location = new System.Drawing.Point(4, 30);
            this.tvMain.Name = "tvMain";
            this.tvMain.Size = new System.Drawing.Size(493, 490);
            this.tvMain.TabIndex = 5;
            this.tvMain.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.node_AfterCheck);
            this.tvMain.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.tvMain_ItemDrag);
            this.tvMain.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.TvMain_NodeMouseDoubleClick);
            this.tvMain.DragDrop += new System.Windows.Forms.DragEventHandler(this.tvMain_DragDrop);
            this.tvMain.DragOver += new System.Windows.Forms.DragEventHandler(this.tvMain_DragOver);
            this.tvMain.KeyUp += new System.Windows.Forms.KeyEventHandler(this.TvMain_KeyUp);
            this.tvMain.MouseUp += new System.Windows.Forms.MouseEventHandler(this.TvMain_MouseUp);
            // 
            // cmdReDefine
            // 
            this.cmdReDefine.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("cmdReDefine.BackgroundImage")));
            this.cmdReDefine.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdReDefine.Location = new System.Drawing.Point(4, 1);
            this.cmdReDefine.Name = "cmdReDefine";
            this.cmdReDefine.Size = new System.Drawing.Size(31, 23);
            this.cmdReDefine.TabIndex = 9;
            this.cmdReDefine.UseVisualStyleBackColor = true;
            this.cmdReDefine.Click += new System.EventHandler(this.BtnReDefine_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(182, 6);
            // 
            // highlightToolStripMenuItem
            // 
            this.highlightToolStripMenuItem.Name = "highlightToolStripMenuItem";
            this.highlightToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.highlightToolStripMenuItem.Text = "Highlight";
            this.highlightToolStripMenuItem.Click += new System.EventHandler(this.HighlightToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(182, 6);
            // 
            // changeToolStripMenuItem
            // 
            this.changeToolStripMenuItem.Name = "changeToolStripMenuItem";
            this.changeToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.changeToolStripMenuItem.Text = "Change";
            this.changeToolStripMenuItem.Click += new System.EventHandler(this.ChangeToolStripMenuItem_Click);
            // 
            // cmsElementOptions
            // 
            this.cmsElementOptions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSeparator5,
            this.InsertToolStripMenuItem,
            this.changeToolStripMenuItem,
            this.toolStripSeparator2,
            this.tsmElement_Copy,
            this.tsmElement_Paste,
            this.toolStripSeparator6,
            this.unselectChildrenToolStripMenuItem,
            this.highlightToolStripMenuItem,
            this.toolStripSeparator1,
            this.setAsTargetToolStripMenuItem,
            this.showAllChildrenToolStripMenuItem});
            this.cmsElementOptions.Name = "cmsElementOptions";
            this.cmsElementOptions.Size = new System.Drawing.Size(186, 226);
            // 
            // tsmElement_Copy
            // 
            this.tsmElement_Copy.Name = "tsmElement_Copy";
            this.tsmElement_Copy.Size = new System.Drawing.Size(185, 22);
            this.tsmElement_Copy.Text = "Copy";
            this.tsmElement_Copy.Click += new System.EventHandler(this.TsmElement_Copy_Click);
            // 
            // tsmElement_Paste
            // 
            this.tsmElement_Paste.Name = "tsmElement_Paste";
            this.tsmElement_Paste.Size = new System.Drawing.Size(185, 22);
            this.tsmElement_Paste.Text = "Paste";
            this.tsmElement_Paste.Click += new System.EventHandler(this.TsmElement_Paste_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(182, 6);
            // 
            // unselectChildrenToolStripMenuItem
            // 
            this.unselectChildrenToolStripMenuItem.Name = "unselectChildrenToolStripMenuItem";
            this.unselectChildrenToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.unselectChildrenToolStripMenuItem.Text = "Unselect my children";
            this.unselectChildrenToolStripMenuItem.Click += new System.EventHandler(this.UnselectChildrenToolStripMenuItem_Click);
            // 
            // setAsTargetToolStripMenuItem
            // 
            this.setAsTargetToolStripMenuItem.Name = "setAsTargetToolStripMenuItem";
            this.setAsTargetToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.setAsTargetToolStripMenuItem.Text = "Set AsTarget";
            this.setAsTargetToolStripMenuItem.Click += new System.EventHandler(this.SetAsTargetToolStripMenuItem_Click);
            // 
            // showAllChildrenToolStripMenuItem
            // 
            this.showAllChildrenToolStripMenuItem.Name = "showAllChildrenToolStripMenuItem";
            this.showAllChildrenToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.showAllChildrenToolStripMenuItem.Text = "Show all children";
            this.showAllChildrenToolStripMenuItem.Click += new System.EventHandler(this.showAllChildrenToolStripMenuItem_Click);
            // 
            // InsertToolStripMenuItem
            // 
            this.InsertToolStripMenuItem.Name = "InsertToolStripMenuItem";
            this.InsertToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.InsertToolStripMenuItem.Text = "Insert";
            this.InsertToolStripMenuItem.Click += new System.EventHandler(this.InsertToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(182, 6);
            // 
            // ccCustomTreeView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cmdReDefine);
            this.Controls.Add(this.cmdReset);
            this.Controls.Add(this.cmdSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.tvMain);
            this.Name = "ccCustomTreeView";
            this.Size = new System.Drawing.Size(498, 529);
            this.cmsElementOptions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button cmdReset;
        private System.Windows.Forms.Button cmdSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.TreeView tvMain;
        private System.Windows.Forms.Button cmdReDefine;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem highlightToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem changeToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip cmsElementOptions;
        private System.Windows.Forms.ToolStripMenuItem tsmElement_Copy;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripMenuItem tsmElement_Paste;
        private System.Windows.Forms.ToolStripMenuItem setAsTargetToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem unselectChildrenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showAllChildrenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem InsertToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    }
}
