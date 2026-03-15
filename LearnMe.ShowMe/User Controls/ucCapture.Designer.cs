
namespace LearnMe.User_Controls
{
    partial class ucCapture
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
            this.label1 = new System.Windows.Forms.Label();
            this.cmbProject = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmdSearch = new System.Windows.Forms.Button();
            this.cmdProject_Refresh = new System.Windows.Forms.Button();
            this.dgvLookupResults = new System.Windows.Forms.DataGridView();
            this.tbcCaptureMain = new System.Windows.Forms.TabControl();
            this.tbpMaster = new System.Windows.Forms.TabPage();
            this.tbpDetail = new System.Windows.Forms.TabPage();
            this.cmdProcess = new System.Windows.Forms.Button();
            this.cmdPlayback = new System.Windows.Forms.Button();
            this.dgvCaptureDetail = new System.Windows.Forms.DataGridView();
            this.lblCaptureDate = new System.Windows.Forms.Label();
            this.lblCaptureID = new System.Windows.Forms.Label();
            this.lblCapturetTitle = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlMasterMessages = new System.Windows.Forms.Panel();
            this.lblMasterMessage = new System.Windows.Forms.Label();
            this.pnlDetailMessages = new System.Windows.Forms.Panel();
            this.lblDetailMessage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLookupResults)).BeginInit();
            this.tbcCaptureMain.SuspendLayout();
            this.tbpMaster.SuspendLayout();
            this.tbpDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCaptureDetail)).BeginInit();
            this.pnlMasterMessages.SuspendLayout();
            this.pnlDetailMessages.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select Project: ";
            // 
            // cmbProject
            // 
            this.cmbProject.FormattingEnabled = true;
            this.cmbProject.Location = new System.Drawing.Point(100, 6);
            this.cmbProject.Name = "cmbProject";
            this.cmbProject.Size = new System.Drawing.Size(599, 21);
            this.cmbProject.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(47, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Search: ";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(100, 41);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(598, 20);
            this.txtSearch.TabIndex = 10;
            // 
            // cmdSearch
            // 
            this.cmdSearch.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.search_icon;
            this.cmdSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdSearch.Location = new System.Drawing.Point(703, 40);
            this.cmdSearch.Name = "cmdSearch";
            this.cmdSearch.Size = new System.Drawing.Size(24, 23);
            this.cmdSearch.TabIndex = 11;
            this.cmdSearch.UseVisualStyleBackColor = true;
            this.cmdSearch.Click += new System.EventHandler(this.cmdSearch_Click);
            // 
            // cmdProject_Refresh
            // 
            this.cmdProject_Refresh.BackgroundImage = global::LearnMe.ShowMe.Properties.Resources.reload;
            this.cmdProject_Refresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdProject_Refresh.Location = new System.Drawing.Point(704, 5);
            this.cmdProject_Refresh.Name = "cmdProject_Refresh";
            this.cmdProject_Refresh.Size = new System.Drawing.Size(24, 23);
            this.cmdProject_Refresh.TabIndex = 8;
            this.cmdProject_Refresh.UseVisualStyleBackColor = true;
            this.cmdProject_Refresh.Click += new System.EventHandler(this.cmdProject_Refresh_Click);
            // 
            // dgvLookupResults
            // 
            this.dgvLookupResults.AllowDrop = true;
            this.dgvLookupResults.AllowUserToAddRows = false;
            this.dgvLookupResults.AllowUserToDeleteRows = false;
            this.dgvLookupResults.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvLookupResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLookupResults.Location = new System.Drawing.Point(18, 89);
            this.dgvLookupResults.Name = "dgvLookupResults";
            this.dgvLookupResults.RowHeadersVisible = false;
            this.dgvLookupResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLookupResults.ShowEditingIcon = false;
            this.dgvLookupResults.Size = new System.Drawing.Size(199, 199);
            this.dgvLookupResults.TabIndex = 28;
            this.dgvLookupResults.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLookupResults_CellContentClick);
            // 
            // tbcCaptureMain
            // 
            this.tbcCaptureMain.Controls.Add(this.tbpMaster);
            this.tbcCaptureMain.Controls.Add(this.tbpDetail);
            this.tbcCaptureMain.Location = new System.Drawing.Point(3, 0);
            this.tbcCaptureMain.Name = "tbcCaptureMain";
            this.tbcCaptureMain.SelectedIndex = 0;
            this.tbcCaptureMain.Size = new System.Drawing.Size(1303, 805);
            this.tbcCaptureMain.TabIndex = 29;
            // 
            // tbpMaster
            // 
            this.tbpMaster.Controls.Add(this.pnlMasterMessages);
            this.tbpMaster.Controls.Add(this.cmbProject);
            this.tbpMaster.Controls.Add(this.dgvLookupResults);
            this.tbpMaster.Controls.Add(this.label1);
            this.tbpMaster.Controls.Add(this.cmdSearch);
            this.tbpMaster.Controls.Add(this.cmdProject_Refresh);
            this.tbpMaster.Controls.Add(this.txtSearch);
            this.tbpMaster.Controls.Add(this.label2);
            this.tbpMaster.Location = new System.Drawing.Point(4, 22);
            this.tbpMaster.Name = "tbpMaster";
            this.tbpMaster.Padding = new System.Windows.Forms.Padding(3);
            this.tbpMaster.Size = new System.Drawing.Size(1295, 779);
            this.tbpMaster.TabIndex = 0;
            this.tbpMaster.Text = "Lookup";
            this.tbpMaster.UseVisualStyleBackColor = true;
            // 
            // tbpDetail
            // 
            this.tbpDetail.Controls.Add(this.pnlDetailMessages);
            this.tbpDetail.Controls.Add(this.cmdProcess);
            this.tbpDetail.Controls.Add(this.cmdPlayback);
            this.tbpDetail.Controls.Add(this.dgvCaptureDetail);
            this.tbpDetail.Controls.Add(this.lblCaptureDate);
            this.tbpDetail.Controls.Add(this.lblCaptureID);
            this.tbpDetail.Controls.Add(this.lblCapturetTitle);
            this.tbpDetail.Controls.Add(this.label5);
            this.tbpDetail.Controls.Add(this.label4);
            this.tbpDetail.Controls.Add(this.label3);
            this.tbpDetail.Location = new System.Drawing.Point(4, 22);
            this.tbpDetail.Name = "tbpDetail";
            this.tbpDetail.Padding = new System.Windows.Forms.Padding(3);
            this.tbpDetail.Size = new System.Drawing.Size(1295, 779);
            this.tbpDetail.TabIndex = 1;
            this.tbpDetail.Text = "Detail";
            this.tbpDetail.UseVisualStyleBackColor = true;
            // 
            // cmdProcess
            // 
            this.cmdProcess.Location = new System.Drawing.Point(638, 335);
            this.cmdProcess.Name = "cmdProcess";
            this.cmdProcess.Size = new System.Drawing.Size(75, 23);
            this.cmdProcess.TabIndex = 31;
            this.cmdProcess.Text = "Process";
            this.cmdProcess.UseVisualStyleBackColor = true;
            this.cmdProcess.Click += new System.EventHandler(this.cmdProcess_Click);
            // 
            // cmdPlayback
            // 
            this.cmdPlayback.Location = new System.Drawing.Point(557, 335);
            this.cmdPlayback.Name = "cmdPlayback";
            this.cmdPlayback.Size = new System.Drawing.Size(75, 23);
            this.cmdPlayback.TabIndex = 30;
            this.cmdPlayback.Text = "Playback";
            this.cmdPlayback.UseVisualStyleBackColor = true;
            // 
            // dgvCaptureDetail
            // 
            this.dgvCaptureDetail.AllowDrop = true;
            this.dgvCaptureDetail.AllowUserToAddRows = false;
            this.dgvCaptureDetail.AllowUserToDeleteRows = false;
            this.dgvCaptureDetail.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvCaptureDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCaptureDetail.Location = new System.Drawing.Point(26, 96);
            this.dgvCaptureDetail.Name = "dgvCaptureDetail";
            this.dgvCaptureDetail.RowHeadersVisible = false;
            this.dgvCaptureDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCaptureDetail.ShowEditingIcon = false;
            this.dgvCaptureDetail.Size = new System.Drawing.Size(687, 233);
            this.dgvCaptureDetail.TabIndex = 29;
            // 
            // lblCaptureDate
            // 
            this.lblCaptureDate.AutoSize = true;
            this.lblCaptureDate.Location = new System.Drawing.Point(105, 63);
            this.lblCaptureDate.Name = "lblCaptureDate";
            this.lblCaptureDate.Size = new System.Drawing.Size(77, 13);
            this.lblCaptureDate.TabIndex = 5;
            this.lblCaptureDate.Text = "lblCaptureDate";
            // 
            // lblCaptureID
            // 
            this.lblCaptureID.AutoSize = true;
            this.lblCaptureID.Location = new System.Drawing.Point(105, 39);
            this.lblCaptureID.Name = "lblCaptureID";
            this.lblCaptureID.Size = new System.Drawing.Size(65, 13);
            this.lblCaptureID.TabIndex = 4;
            this.lblCaptureID.Text = "lblCaptureID";
            // 
            // lblCapturetTitle
            // 
            this.lblCapturetTitle.AutoSize = true;
            this.lblCapturetTitle.Location = new System.Drawing.Point(105, 16);
            this.lblCapturetTitle.Name = "lblCapturetTitle";
            this.lblCapturetTitle.Size = new System.Drawing.Size(77, 13);
            this.lblCapturetTitle.TabIndex = 3;
            this.lblCapturetTitle.Text = "lblCapturetTitle";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(35, 39);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 13);
            this.label5.TabIndex = 2;
            this.label5.Text = "Capture ID :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(23, 63);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Capture Date :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Capture Title :";
            // 
            // pnlMasterMessages
            // 
            this.pnlMasterMessages.Controls.Add(this.lblMasterMessage);
            this.pnlMasterMessages.Location = new System.Drawing.Point(18, 294);
            this.pnlMasterMessages.Name = "pnlMasterMessages";
            this.pnlMasterMessages.Size = new System.Drawing.Size(732, 41);
            this.pnlMasterMessages.TabIndex = 29;
            // 
            // lblMasterMessage
            // 
            this.lblMasterMessage.AutoSize = true;
            this.lblMasterMessage.Location = new System.Drawing.Point(4, 4);
            this.lblMasterMessage.Name = "lblMasterMessage";
            this.lblMasterMessage.Size = new System.Drawing.Size(60, 13);
            this.lblMasterMessage.TabIndex = 0;
            this.lblMasterMessage.Text = "lblMessage";
            // 
            // pnlDetailMessages
            // 
            this.pnlDetailMessages.Controls.Add(this.lblDetailMessage);
            this.pnlDetailMessages.Location = new System.Drawing.Point(26, 364);
            this.pnlDetailMessages.Name = "pnlDetailMessages";
            this.pnlDetailMessages.Size = new System.Drawing.Size(732, 41);
            this.pnlDetailMessages.TabIndex = 32;
            // 
            // lblDetailMessage
            // 
            this.lblDetailMessage.AutoSize = true;
            this.lblDetailMessage.Location = new System.Drawing.Point(4, 4);
            this.lblDetailMessage.Name = "lblDetailMessage";
            this.lblDetailMessage.Size = new System.Drawing.Size(87, 13);
            this.lblDetailMessage.TabIndex = 0;
            this.lblDetailMessage.Text = "lblDetailMessage";
            // 
            // ucCapture
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tbcCaptureMain);
            this.Name = "ucCapture";
            this.Size = new System.Drawing.Size(1433, 967);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLookupResults)).EndInit();
            this.tbcCaptureMain.ResumeLayout(false);
            this.tbpMaster.ResumeLayout(false);
            this.tbpMaster.PerformLayout();
            this.tbpDetail.ResumeLayout(false);
            this.tbpDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCaptureDetail)).EndInit();
            this.pnlMasterMessages.ResumeLayout(false);
            this.pnlMasterMessages.PerformLayout();
            this.pnlDetailMessages.ResumeLayout(false);
            this.pnlDetailMessages.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbProject;
        private System.Windows.Forms.Button cmdProject_Refresh;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button cmdSearch;
        private System.Windows.Forms.DataGridView dgvLookupResults;
        private System.Windows.Forms.TabControl tbcCaptureMain;
        private System.Windows.Forms.TabPage tbpMaster;
        private System.Windows.Forms.TabPage tbpDetail;
        private System.Windows.Forms.DataGridView dgvCaptureDetail;
        private System.Windows.Forms.Label lblCaptureDate;
        private System.Windows.Forms.Label lblCaptureID;
        private System.Windows.Forms.Label lblCapturetTitle;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button cmdProcess;
        private System.Windows.Forms.Button cmdPlayback;
        private System.Windows.Forms.Panel pnlMasterMessages;
        private System.Windows.Forms.Label lblMasterMessage;
        private System.Windows.Forms.Panel pnlDetailMessages;
        private System.Windows.Forms.Label lblDetailMessage;
    }
}
