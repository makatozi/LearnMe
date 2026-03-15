
namespace LearnMe.User_Controls
{
    partial class ucElementInteractionSequence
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
            uceiInteractionDetail = new ucElementInteraction();
            pnlSequence = new Panel();
            label1 = new Label();
            tvwSequence = new TreeView();
            pnlInteraction = new Panel();
            cxmStepOptions = new ContextMenuStrip(components);
            mniAddToolStrip = new ToolStripMenuItem();
            mniRemoveToolStrip = new ToolStripMenuItem();
            pnlSequence.SuspendLayout();
            pnlInteraction.SuspendLayout();
            cxmStepOptions.SuspendLayout();
            SuspendLayout();
            // 
            // uceiInteractionDetail
            // 
            uceiInteractionDetail.Location = new Point(5, 8);
            uceiInteractionDetail.Margin = new Padding(8, 12, 8, 12);
            uceiInteractionDetail.Name = "uceiInteractionDetail";
            uceiInteractionDetail.Size = new Size(1289, 1253);
            uceiInteractionDetail.TabIndex = 0;
            // 
            // pnlSequence
            // 
            pnlSequence.Controls.Add(label1);
            pnlSequence.Controls.Add(tvwSequence);
            pnlSequence.Location = new Point(5, 6);
            pnlSequence.Margin = new Padding(5, 6, 5, 6);
            pnlSequence.Name = "pnlSequence";
            pnlSequence.Size = new Size(1302, 194);
            pnlSequence.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 8);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(92, 25);
            label1.TabIndex = 1;
            label1.Text = "Sequence:";
            // 
            // tvwSequence
            // 
            tvwSequence.Location = new Point(5, 37);
            tvwSequence.Margin = new Padding(5, 6, 5, 6);
            tvwSequence.Name = "tvwSequence";
            tvwSequence.Size = new Size(1289, 148);
            tvwSequence.TabIndex = 0;
            tvwSequence.DoubleClick += tvwSequence_DoubleClick;
            tvwSequence.MouseUp += tvwSequence_MouseUp;
            // 
            // pnlInteraction
            // 
            pnlInteraction.Controls.Add(uceiInteractionDetail);
            pnlInteraction.Location = new Point(5, 212);
            pnlInteraction.Margin = new Padding(5, 6, 5, 6);
            pnlInteraction.Name = "pnlInteraction";
            pnlInteraction.Size = new Size(1302, 1273);
            pnlInteraction.TabIndex = 2;
            // 
            // cxmStepOptions
            // 
            cxmStepOptions.ImageScalingSize = new Size(24, 24);
            cxmStepOptions.Items.AddRange(new ToolStripItem[] { mniAddToolStrip, mniRemoveToolStrip });
            cxmStepOptions.Name = "cxmStepOptions";
            cxmStepOptions.Size = new Size(149, 68);
            // 
            // mniAddToolStrip
            // 
            mniAddToolStrip.Name = "mniAddToolStrip";
            mniAddToolStrip.Size = new Size(148, 32);
            mniAddToolStrip.Text = "Add";
            mniAddToolStrip.Click += mniAddToolStrip_Click;
            // 
            // mniRemoveToolStrip
            // 
            mniRemoveToolStrip.Name = "mniRemoveToolStrip";
            mniRemoveToolStrip.Size = new Size(148, 32);
            mniRemoveToolStrip.Text = "Remove";
            mniRemoveToolStrip.Click += mniRemoveToolStrip_Click;
            // 
            // ucElementInteractionSequence
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlInteraction);
            Controls.Add(pnlSequence);
            Margin = new Padding(5, 6, 5, 6);
            Name = "ucElementInteractionSequence";
            Size = new Size(1315, 1502);
            pnlSequence.ResumeLayout(false);
            pnlSequence.PerformLayout();
            pnlInteraction.ResumeLayout(false);
            cxmStepOptions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ucElementInteraction uceiInteractionDetail;
        private System.Windows.Forms.Panel pnlSequence;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TreeView tvwSequence;
        private System.Windows.Forms.Panel pnlInteraction;
        private System.Windows.Forms.ContextMenuStrip cxmStepOptions;
        private System.Windows.Forms.ToolStripMenuItem mniAddToolStrip;
        private System.Windows.Forms.ToolStripMenuItem mniRemoveToolStrip;
    }
}
