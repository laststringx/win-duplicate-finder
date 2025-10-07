using System;
using System.Drawing;
using System.Windows.Forms;

namespace DuplicateFinder
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnSelectFolder = new Button();
            this.txtSelectedFolder = new TextBox();
            this.btnStartScan = new Button();
            this.btnCancelScan = new Button();
            this.progressBar = new ProgressBar();
            this.lblStatus = new Label();
            this.treeViewResults = new TreeView();
            this.btnDeleteSelected = new Button();
            this.lblResultsTitle = new Label();
            this.chkIncludeSubfolders = new CheckBox();
            this.lblSelectedFolder = new Label();
            this.lblWatermark = new Label();
            this.btnAutoDelete = new Button();
            this.splitContainer = new SplitContainer();
            this.picPreview = new PictureBox();
            this.lblPreview = new Label();
            this.SuspendLayout();
            
            // 
            // lblSelectedFolder
            // 
            this.lblSelectedFolder.AutoSize = true;
            this.lblSelectedFolder.Location = new Point(12, 15);
            this.lblSelectedFolder.Name = "lblSelectedFolder";
            this.lblSelectedFolder.Size = new Size(93, 15);
            this.lblSelectedFolder.TabIndex = 0;
            this.lblSelectedFolder.Text = "Selected Folder:";
            
            // 
            // txtSelectedFolder
            // 
            this.txtSelectedFolder.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtSelectedFolder.Location = new Point(12, 33);
            this.txtSelectedFolder.Name = "txtSelectedFolder";
            this.txtSelectedFolder.ReadOnly = true;
            this.txtSelectedFolder.Size = new Size(560, 23);
            this.txtSelectedFolder.TabIndex = 1;
            
            // 
            // btnSelectFolder
            // 
            this.btnSelectFolder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSelectFolder.Location = new Point(578, 32);
            this.btnSelectFolder.Name = "btnSelectFolder";
            this.btnSelectFolder.Size = new Size(75, 23);
            this.btnSelectFolder.TabIndex = 2;
            this.btnSelectFolder.Text = "Browse...";
            this.btnSelectFolder.UseVisualStyleBackColor = true;
            this.btnSelectFolder.Click += this.btnSelectFolder_Click;
            
            // 
            // chkIncludeSubfolders
            // 
            this.chkIncludeSubfolders.AutoSize = true;
            this.chkIncludeSubfolders.Checked = true;
            this.chkIncludeSubfolders.CheckState = CheckState.Checked;
            this.chkIncludeSubfolders.Location = new Point(12, 62);
            this.chkIncludeSubfolders.Name = "chkIncludeSubfolders";
            this.chkIncludeSubfolders.Size = new Size(122, 19);
            this.chkIncludeSubfolders.TabIndex = 3;
            this.chkIncludeSubfolders.Text = "Include subfolders";
            this.chkIncludeSubfolders.UseVisualStyleBackColor = true;
            
            // 
            // btnStartScan
            // 
            this.btnStartScan.Location = new Point(12, 87);
            this.btnStartScan.Name = "btnStartScan";
            this.btnStartScan.Size = new Size(100, 30);
            this.btnStartScan.TabIndex = 4;
            this.btnStartScan.Text = "Start Scan";
            this.btnStartScan.UseVisualStyleBackColor = true;
            this.btnStartScan.Click += this.btnStartScan_Click;
            
            // 
            // btnCancelScan
            // 
            this.btnCancelScan.Enabled = false;
            this.btnCancelScan.Location = new Point(118, 87);
            this.btnCancelScan.Name = "btnCancelScan";
            this.btnCancelScan.Size = new Size(100, 30);
            this.btnCancelScan.TabIndex = 5;
            this.btnCancelScan.Text = "Cancel";
            this.btnCancelScan.UseVisualStyleBackColor = true;
            this.btnCancelScan.Click += this.btnCancelScan_Click;
            
            // 
            // progressBar
            // 
            this.progressBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.progressBar.Location = new Point(12, 123);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new Size(641, 23);
            this.progressBar.TabIndex = 6;
            
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new Point(12, 149);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new Size(39, 15);
            this.lblStatus.TabIndex = 7;
            this.lblStatus.Text = "Ready";
            
            // 
            // lblResultsTitle
            // 
            this.lblResultsTitle.AutoSize = true;
            this.lblResultsTitle.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            this.lblResultsTitle.Location = new Point(12, 174);
            this.lblResultsTitle.Name = "lblResultsTitle";
            this.lblResultsTitle.Size = new Size(108, 15);
            this.lblResultsTitle.TabIndex = 8;
            this.lblResultsTitle.Text = "Duplicate Files:";
            
            // 
            // splitContainer
            // 
            this.splitContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.splitContainer.Location = new Point(12, 192);
            this.splitContainer.Name = "splitContainer";
            this.splitContainer.Size = new Size(641, 300);
            this.splitContainer.SplitterDistance = 400;
            this.splitContainer.TabIndex = 9;
            
            // 
            // treeViewResults
            // 
            this.treeViewResults.CheckBoxes = true;
            this.treeViewResults.Dock = DockStyle.Fill;
            this.treeViewResults.Name = "treeViewResults";
            this.treeViewResults.TabIndex = 0;
            this.treeViewResults.AfterSelect += this.treeViewResults_AfterSelect;
            this.splitContainer.Panel1.Controls.Add(this.treeViewResults);
            
            // 
            // lblPreview
            // 
            this.lblPreview.Dock = DockStyle.Top;
            this.lblPreview.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            this.lblPreview.Location = new Point(0, 0);
            this.lblPreview.Name = "lblPreview";
            this.lblPreview.Size = new Size(237, 23);
            this.lblPreview.TabIndex = 0;
            this.lblPreview.Text = "File Preview";
            this.lblPreview.TextAlign = ContentAlignment.MiddleCenter;
            
            // 
            // picPreview
            // 
            this.picPreview.BackColor = SystemColors.Control;
            this.picPreview.BorderStyle = BorderStyle.FixedSingle;
            this.picPreview.Dock = DockStyle.Fill;
            this.picPreview.Location = new Point(0, 23);
            this.picPreview.Name = "picPreview";
            this.picPreview.Size = new Size(237, 277);
            this.picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            this.picPreview.TabIndex = 1;
            this.picPreview.TabStop = false;
            this.splitContainer.Panel2.Controls.Add(this.picPreview);
            this.splitContainer.Panel2.Controls.Add(this.lblPreview);
            
            // 
            // btnAutoDelete
            // 
            this.btnAutoDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnAutoDelete.Enabled = false;
            this.btnAutoDelete.Location = new Point(447, 498);
            this.btnAutoDelete.Name = "btnAutoDelete";
            this.btnAutoDelete.Size = new Size(100, 30);
            this.btnAutoDelete.TabIndex = 10;
            this.btnAutoDelete.Text = "Auto Delete";
            this.btnAutoDelete.UseVisualStyleBackColor = true;
            this.btnAutoDelete.Click += this.btnAutoDelete_Click;
            
            // 
            // btnDeleteSelected
            // 
            this.btnDeleteSelected.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnDeleteSelected.Enabled = false;
            this.btnDeleteSelected.Location = new Point(553, 498);
            this.btnDeleteSelected.Name = "btnDeleteSelected";
            this.btnDeleteSelected.Size = new Size(100, 30);
            this.btnDeleteSelected.TabIndex = 11;
            this.btnDeleteSelected.Text = "Delete Selected";
            this.btnDeleteSelected.UseVisualStyleBackColor = true;
            this.btnDeleteSelected.Click += this.btnDeleteSelected_Click;
            
            // 
            // lblWatermark
            // 
            this.lblWatermark.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblWatermark.AutoSize = true;
            this.lblWatermark.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Italic);
            this.lblWatermark.ForeColor = SystemColors.GrayText;
            this.lblWatermark.Location = new Point(12, 507);
            this.lblWatermark.Name = "lblWatermark";
            this.lblWatermark.Size = new Size(139, 13);
            this.lblWatermark.TabIndex = 12;
            this.lblWatermark.Text = "Created with ❤ by Laststringx";
            
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(665, 540);
            this.Controls.Add(this.lblWatermark);
            this.Controls.Add(this.btnDeleteSelected);
            this.Controls.Add(this.btnAutoDelete);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.lblResultsTitle);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.btnCancelScan);
            this.Controls.Add(this.btnStartScan);
            this.Controls.Add(this.chkIncludeSubfolders);
            this.Controls.Add(this.btnSelectFolder);
            this.Controls.Add(this.txtSelectedFolder);
            this.Controls.Add(this.lblSelectedFolder);
            this.MinimumSize = new Size(700, 500);
            this.Name = "MainForm";
            this.Text = "Duplicate File Finder - Created with ❤ by Laststringx";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Button btnSelectFolder;
        private TextBox txtSelectedFolder;
        private Button btnStartScan;
        private Button btnCancelScan;
        private ProgressBar progressBar;
        private Label lblStatus;
        private TreeView treeViewResults;
        private Button btnDeleteSelected;
        private Label lblResultsTitle;
        private CheckBox chkIncludeSubfolders;
        private Label lblSelectedFolder;
        private Label lblWatermark;
        private Button btnAutoDelete;
        private SplitContainer splitContainer;
        private PictureBox picPreview;
        private Label lblPreview;
    }
}