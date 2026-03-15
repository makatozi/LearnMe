
namespace LearnMe.Custom_Controls
{
    partial class ccActivityActionList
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
            components = new System.ComponentModel.Container();
            pnlMain = new Panel();
            ctxmContextMenu = new ContextMenuStrip(components);
            insertToolStripMenuItem = new ToolStripMenuItem();
            tsmiInsert_ScalarAction = new ToolStripMenuItem();
            tsmiInsert_ActivityAction = new ToolStripMenuItem();
            tsmiDelete = new ToolStripMenuItem();
            moveToolStripMenuItem = new ToolStripMenuItem();
            tsmiMove_Top = new ToolStripMenuItem();
            tsmiMove_Bottom = new ToolStripMenuItem();
            positionToolStripMenuItem = new ToolStripMenuItem();
            tsmiMove_Position = new ToolStripComboBox();
            toolStripSeparator1 = new ToolStripSeparator();
            tsmiReload = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            tsmiClear = new ToolStripMenuItem();
            mnsMain = new MenuStrip();
            actionListToolStripMenuItem = new ToolStripMenuItem();
            addToolStripMenuItem = new ToolStripMenuItem();
            tsmiActionList_Add_ScalarAction = new ToolStripMenuItem();
            tsmiActionList_Add_ActivityAction = new ToolStripMenuItem();
            tsmiInsert_TabularAction = new ToolStripMenuItem();
            ctxmContextMenu.SuspendLayout();
            mnsMain.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.AutoScroll = true;
            pnlMain.BackColor = SystemColors.Control;
            pnlMain.Location = new Point(7, 52);
            pnlMain.Margin = new Padding(5, 6, 5, 6);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1125, 312);
            pnlMain.TabIndex = 0;
            // 
            // ctxmContextMenu
            // 
            ctxmContextMenu.ImageScalingSize = new Size(24, 24);
            ctxmContextMenu.Items.AddRange(new ToolStripItem[] { insertToolStripMenuItem, tsmiDelete, moveToolStripMenuItem, toolStripSeparator1, tsmiReload, toolStripSeparator2, tsmiClear });
            ctxmContextMenu.Name = "ctxmContextMenu";
            ctxmContextMenu.Size = new Size(241, 209);
            ctxmContextMenu.Opening += ctxmContextMenu_Opening;
            // 
            // insertToolStripMenuItem
            // 
            insertToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tsmiInsert_ScalarAction, tsmiInsert_TabularAction, tsmiInsert_ActivityAction });
            insertToolStripMenuItem.Name = "insertToolStripMenuItem";
            insertToolStripMenuItem.Size = new Size(240, 32);
            insertToolStripMenuItem.Text = "Insert";
            // 
            // tsmiInsert_ScalarAction
            // 
            tsmiInsert_ScalarAction.Name = "tsmiInsert_ScalarAction";
            tsmiInsert_ScalarAction.Size = new Size(270, 34);
            tsmiInsert_ScalarAction.Text = "Scalar Action";
            tsmiInsert_ScalarAction.Click += tsmiInsert_ScalarAction_Click;
            // 
            // tsmiInsert_ActivityAction
            // 
            tsmiInsert_ActivityAction.Name = "tsmiInsert_ActivityAction";
            tsmiInsert_ActivityAction.Size = new Size(270, 34);
            tsmiInsert_ActivityAction.Text = "Activity Action";
            tsmiInsert_ActivityAction.Click += tsmiInsert_ActivityAction_Click;
            // 
            // tsmiDelete
            // 
            tsmiDelete.Name = "tsmiDelete";
            tsmiDelete.Size = new Size(240, 32);
            tsmiDelete.Text = "Delete";
            tsmiDelete.Click += tsmiDelete_Click;
            // 
            // moveToolStripMenuItem
            // 
            moveToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tsmiMove_Top, tsmiMove_Bottom, positionToolStripMenuItem });
            moveToolStripMenuItem.Name = "moveToolStripMenuItem";
            moveToolStripMenuItem.Size = new Size(240, 32);
            moveToolStripMenuItem.Text = "Move";
            // 
            // tsmiMove_Top
            // 
            tsmiMove_Top.Name = "tsmiMove_Top";
            tsmiMove_Top.Size = new Size(177, 34);
            tsmiMove_Top.Text = "Top";
            tsmiMove_Top.Click += tsmiMove_Top_Click;
            // 
            // tsmiMove_Bottom
            // 
            tsmiMove_Bottom.Name = "tsmiMove_Bottom";
            tsmiMove_Bottom.Size = new Size(177, 34);
            tsmiMove_Bottom.Text = "Bottom";
            tsmiMove_Bottom.Click += tsmiMove_Bottom_Click;
            // 
            // positionToolStripMenuItem
            // 
            positionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tsmiMove_Position });
            positionToolStripMenuItem.Name = "positionToolStripMenuItem";
            positionToolStripMenuItem.Size = new Size(177, 34);
            positionToolStripMenuItem.Text = "Position";
            // 
            // tsmiMove_Position
            // 
            tsmiMove_Position.Name = "tsmiMove_Position";
            tsmiMove_Position.Size = new Size(121, 33);
            tsmiMove_Position.SelectedIndexChanged += tsmiMove_Position_SelectedIndexChanged;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(237, 6);
            // 
            // tsmiReload
            // 
            tsmiReload.Name = "tsmiReload";
            tsmiReload.Size = new Size(240, 32);
            tsmiReload.Text = "Reload";
            tsmiReload.Click += tsmiReload_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(237, 6);
            // 
            // tsmiClear
            // 
            tsmiClear.Name = "tsmiClear";
            tsmiClear.Size = new Size(240, 32);
            tsmiClear.Text = "Clear";
            tsmiClear.Click += tsmiClear_Click;
            // 
            // mnsMain
            // 
            mnsMain.BackColor = Color.LightCyan;
            mnsMain.ImageScalingSize = new Size(24, 24);
            mnsMain.Items.AddRange(new ToolStripItem[] { actionListToolStripMenuItem });
            mnsMain.Location = new Point(0, 0);
            mnsMain.Name = "mnsMain";
            mnsMain.Padding = new Padding(10, 4, 0, 4);
            mnsMain.Size = new Size(1135, 37);
            mnsMain.TabIndex = 1;
            mnsMain.Text = "menuStrip1";
            // 
            // actionListToolStripMenuItem
            // 
            actionListToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addToolStripMenuItem });
            actionListToolStripMenuItem.Name = "actionListToolStripMenuItem";
            actionListToolStripMenuItem.Size = new Size(110, 29);
            actionListToolStripMenuItem.Text = "Action List";
            // 
            // addToolStripMenuItem
            // 
            addToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tsmiActionList_Add_ScalarAction, tsmiActionList_Add_ActivityAction });
            addToolStripMenuItem.Name = "addToolStripMenuItem";
            addToolStripMenuItem.Size = new Size(148, 34);
            addToolStripMenuItem.Text = "Add";
            // 
            // tsmiActionList_Add_ScalarAction
            // 
            tsmiActionList_Add_ScalarAction.Name = "tsmiActionList_Add_ScalarAction";
            tsmiActionList_Add_ScalarAction.Size = new Size(228, 34);
            tsmiActionList_Add_ScalarAction.Text = "ScalarAction";
            tsmiActionList_Add_ScalarAction.Click += tsmiActionList_Add_ScalarAction_Click;
            // 
            // tsmiActionList_Add_ActivityAction
            // 
            tsmiActionList_Add_ActivityAction.Name = "tsmiActionList_Add_ActivityAction";
            tsmiActionList_Add_ActivityAction.Size = new Size(228, 34);
            tsmiActionList_Add_ActivityAction.Text = "Activity Action";
            tsmiActionList_Add_ActivityAction.Click += tsmiActionList_Add_ActivityAction_Click;
            // 
            // tsmiInsert_TabularAction
            // 
            tsmiInsert_TabularAction.Name = "tsmiInsert_TabularAction";
            tsmiInsert_TabularAction.Size = new Size(270, 34);
            tsmiInsert_TabularAction.Text = "Tabular Action";
            tsmiInsert_TabularAction.Click += tsmiInsert_TabularAction_Click;
            // 
            // ccActivityActionList
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(mnsMain);
            Controls.Add(pnlMain);
            Margin = new Padding(5, 6, 5, 6);
            Name = "ccActivityActionList";
            Size = new Size(1135, 423);
            Resize += ccActivityActionList_Resize;
            ctxmContextMenu.ResumeLayout(false);
            mnsMain.ResumeLayout(false);
            mnsMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.ContextMenuStrip ctxmContextMenu;
        private System.Windows.Forms.ToolStripMenuItem insertToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmiInsert_ScalarAction;
        private System.Windows.Forms.ToolStripMenuItem tsmiInsert_ActivityAction;
        private System.Windows.Forms.ToolStripMenuItem moveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmiMove_Top;
        private System.Windows.Forms.ToolStripMenuItem tsmiMove_Bottom;
        private System.Windows.Forms.ToolStripMenuItem positionToolStripMenuItem;
        private System.Windows.Forms.ToolStripComboBox tsmiMove_Position;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem tsmiReload;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem tsmiClear;
        private System.Windows.Forms.MenuStrip mnsMain;
        private System.Windows.Forms.ToolStripMenuItem actionListToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmiActionList_Add_ScalarAction;
        private System.Windows.Forms.ToolStripMenuItem tsmiActionList_Add_ActivityAction;
        private System.Windows.Forms.ToolStripMenuItem tsmiDelete;
        private ToolStripMenuItem tsmiInsert_TabularAction;
    }
}
