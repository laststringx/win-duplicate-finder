using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DuplicateFinder
{
    public partial class MainForm : Form
    {
        private DuplicateFinderService _duplicateFinderService;
        private CancellationTokenSource? _cancellationTokenSource;

        public MainForm()
        {
            InitializeComponent();
            _duplicateFinderService = new DuplicateFinderService();
        }

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Select folder to scan for duplicate files";
                folderDialog.UseDescriptionForTitle = true;

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    txtSelectedFolder.Text = folderDialog.SelectedPath;
                    btnStartScan.Enabled = true;
                    treeViewResults.Nodes.Clear();
                    btnDeleteSelected.Enabled = false;
                }
            }
        }

        private async void btnStartScan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSelectedFolder.Text) || !Directory.Exists(txtSelectedFolder.Text))
            {
                MessageBox.Show("Please select a valid folder first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _cancellationTokenSource = new CancellationTokenSource();
                SetUIForScanning(true);

            var progress = new Progress<ScanProgress>(UpdateProgress);
            var duplicateGroups = await _duplicateFinderService.FindDuplicatesAsync(
                txtSelectedFolder.Text, 
                chkIncludeSubfolders.Checked, 
                progress, 
                _cancellationTokenSource?.Token ?? CancellationToken.None);                DisplayResults(duplicateGroups);
                lblStatus.Text = $"Scan completed. Found {duplicateGroups.Count} duplicate groups.";
                
                if (duplicateGroups.Count > 0)
                {
                    btnDeleteSelected.Enabled = true;
                    btnAutoDelete.Enabled = true;
                }
            }
            catch (OperationCanceledException)
            {
                lblStatus.Text = "Scan cancelled.";
                treeViewResults.Nodes.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during scan: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Scan failed.";
            }
            finally
            {
                SetUIForScanning(false);
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
            }
        }

        private void btnCancelScan_Click(object sender, EventArgs e)
        {
            _cancellationTokenSource?.Cancel();
        }

        private void btnAutoDelete_Click(object sender, EventArgs e)
        {
            var filesToDelete = new List<string>();
            
            // For each duplicate group, select all files except the first one for deletion
            foreach (TreeNode groupNode in treeViewResults.Nodes)
            {
                if (groupNode.Nodes.Count > 1)
                {
                    // Skip the first file (keep it), mark others for deletion
                    for (int i = 1; i < groupNode.Nodes.Count; i++)
                    {
                        var fileNode = groupNode.Nodes[i];
                        if (fileNode.Tag is FileInfo fileInfo)
                        {
                            filesToDelete.Add(fileInfo.FullName);
                            fileNode.Checked = true; // Visual feedback
                        }
                    }
                }
            }

            if (filesToDelete.Count == 0)
            {
                MessageBox.Show("No duplicate files found to auto-delete.", "No Duplicates", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Auto-delete will remove {filesToDelete.Count} duplicate files, keeping the first file from each group.\n\nThis action cannot be undone.\n\nContinue?",
                "Auto-Delete Duplicates",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                DeleteSelectedFiles(filesToDelete);
            }
        }

        private void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            var checkedFiles = new List<string>();
            CollectCheckedFiles(treeViewResults.Nodes, checkedFiles);

            if (checkedFiles.Count == 0)
            {
                MessageBox.Show("Please select files to delete by checking the checkboxes.", "No Files Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete {checkedFiles.Count} selected files?\n\nThis action cannot be undone.",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                DeleteSelectedFiles(checkedFiles);
            }
        }

        private void CollectCheckedFiles(TreeNodeCollection nodes, List<string> checkedFiles)
        {
            foreach (TreeNode node in nodes)
            {
                if (node.Checked && node.Tag is FileInfo fileInfo)
                {
                    checkedFiles.Add(fileInfo.FullName);
                }
                CollectCheckedFiles(node.Nodes, checkedFiles);
            }
        }

        private void DeleteSelectedFiles(List<string> filesToDelete)
        {
            int successCount = 0;
            int errorCount = 0;
            var errors = new List<string>();

            foreach (var filePath in filesToDelete)
            {
                try
                {
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                        successCount++;
                    }
                }
                catch (Exception ex)
                {
                    errorCount++;
                    errors.Add($"{Path.GetFileName(filePath)}: {ex.Message}");
                }
            }

            var message = $"Deletion completed.\nSuccessfully deleted: {successCount} files";
            if (errorCount > 0)
            {
                message += $"\nFailed to delete: {errorCount} files";
                if (errors.Count <= 10) // Show first 10 errors
                {
                    message += "\n\nErrors:\n" + string.Join("\n", errors.Take(10));
                    if (errors.Count > 10)
                        message += $"\n... and {errors.Count - 10} more errors";
                }
            }

            MessageBox.Show(message, "Deletion Results", MessageBoxButtons.OK, 
                errorCount == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            // Refresh the results by removing deleted files from the tree
            RemoveDeletedFilesFromTree();
        }

        private void RemoveDeletedFilesFromTree()
        {
            var nodesToRemove = new List<TreeNode>();
            RemoveDeletedNodesRecursive(treeViewResults.Nodes, nodesToRemove);

            foreach (var node in nodesToRemove)
            {
                if (node.Parent != null)
                {
                    node.Parent.Nodes.Remove(node);
                }
                else
                {
                    treeViewResults.Nodes.Remove(node);
                }
            }

            // Remove empty duplicate groups
            var emptyGroupNodes = treeViewResults.Nodes.Cast<TreeNode>()
                .Where(n => n.Nodes.Count == 0)
                .ToList();

            foreach (var emptyNode in emptyGroupNodes)
            {
                treeViewResults.Nodes.Remove(emptyNode);
            }

            if (treeViewResults.Nodes.Count == 0)
            {
                btnDeleteSelected.Enabled = false;
                btnAutoDelete.Enabled = false;
                lblStatus.Text = "No more duplicates found.";
            }
        }

        private void RemoveDeletedNodesRecursive(TreeNodeCollection nodes, List<TreeNode> nodesToRemove)
        {
            foreach (TreeNode node in nodes)
            {
                if (node.Tag is FileInfo fileInfo && !File.Exists(fileInfo.FullName))
                {
                    nodesToRemove.Add(node);
                }
                else
                {
                    RemoveDeletedNodesRecursive(node.Nodes, nodesToRemove);
                }
            }
        }

        private void SetUIForScanning(bool isScanning)
        {
            btnStartScan.Enabled = !isScanning;
            btnCancelScan.Enabled = isScanning;
            btnSelectFolder.Enabled = !isScanning;
            chkIncludeSubfolders.Enabled = !isScanning;
            btnDeleteSelected.Enabled = !isScanning && treeViewResults.Nodes.Count > 0;
            btnAutoDelete.Enabled = !isScanning && treeViewResults.Nodes.Count > 0;
            
            if (!isScanning)
            {
                progressBar.Value = 0;
            }
        }

        private void UpdateProgress(ScanProgress progress)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<ScanProgress>(UpdateProgress), progress);
                return;
            }

            progressBar.Maximum = progress.TotalFiles;
            progressBar.Value = progress.ProcessedFiles;
            lblStatus.Text = progress.CurrentFile ?? $"Processing... {progress.ProcessedFiles}/{progress.TotalFiles}";
        }

        private void DisplayResults(List<List<FileInfo>> duplicateGroups)
        {
            treeViewResults.Nodes.Clear();

            if (duplicateGroups.Count == 0)
            {
                var noResultsNode = new TreeNode("No duplicate files found.");
                treeViewResults.Nodes.Add(noResultsNode);
                return;
            }

            for (int i = 0; i < duplicateGroups.Count; i++)
            {
                var group = duplicateGroups[i];
                var groupNode = new TreeNode($"Duplicate Group {i + 1} ({group.Count} files) - {FormatFileSize(group[0].Length)}")
                {
                    ImageIndex = 0
                };

                foreach (var file in group.OrderBy(f => f.FullName))
                {
                    var fileNode = new TreeNode($"{file.Name} ({file.DirectoryName})")
                    {
                        Tag = file,
                        ImageIndex = 1
                    };
                    groupNode.Nodes.Add(fileNode);
                }

                treeViewResults.Nodes.Add(groupNode);
                groupNode.Expand();
            }
        }

        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            int order = 0;
            double size = bytes;

            while (size >= 1024 && order < sizes.Length - 1)
            {
                order++;
                size /= 1024;
            }

            return $"{size:0.##} {sizes[order]}";
        }

        private void treeViewResults_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is FileInfo fileInfo)
            {
                ShowFilePreview(fileInfo);
            }
            else
            {
                ClearPreview();
            }
        }

        private void ShowFilePreview(FileInfo fileInfo)
        {
            try
            {
                // Clear previous preview
                picPreview.Image?.Dispose();
                picPreview.Image = null;

                // Check if file is an image
                var imageExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".tif", ".ico", ".webp"
                };

                if (imageExtensions.Contains(fileInfo.Extension))
                {
                    // Load and display image
                    using (var stream = new FileStream(fileInfo.FullName, FileMode.Open, FileAccess.Read))
                    {
                        var image = Image.FromStream(stream);
                        picPreview.Image = new Bitmap(image); // Create a copy to avoid file locking
                    }
                    lblPreview.Text = $"Image Preview - {fileInfo.Name}";
                }
                else
                {
                    // Show file info for non-image files
                    ShowFileInfo(fileInfo);
                }
            }
            catch (Exception ex)
            {
                lblPreview.Text = $"Preview Error - {fileInfo.Name}";
                picPreview.Image = null;
                
                // Create a simple text display for the error
                var errorBitmap = new Bitmap(picPreview.Width, picPreview.Height);
                using (var g = Graphics.FromImage(errorBitmap))
                {
                    g.Clear(Color.White);
                    g.DrawString($"Cannot preview file\n{ex.Message}", 
                        SystemFonts.DefaultFont, Brushes.Red, 10, 10);
                }
                picPreview.Image = errorBitmap;
            }
        }

        private void ShowFileInfo(FileInfo fileInfo)
        {
            lblPreview.Text = $"File Info - {fileInfo.Name}";
            
            // Create a bitmap with file information
            var infoBitmap = new Bitmap(picPreview.Width, picPreview.Height);
            using (var g = Graphics.FromImage(infoBitmap))
            {
                g.Clear(Color.White);
                var font = SystemFonts.DefaultFont;
                var brush = Brushes.Black;
                
                var info = new[]
                {
                    $"Name: {fileInfo.Name}",
                    $"Size: {FormatFileSize(fileInfo.Length)}",
                    $"Created: {fileInfo.CreationTime:yyyy-MM-dd HH:mm}",
                    $"Modified: {fileInfo.LastWriteTime:yyyy-MM-dd HH:mm}",
                    $"Extension: {fileInfo.Extension}",
                    $"Directory: {fileInfo.DirectoryName}"
                };
                
                for (int i = 0; i < info.Length; i++)
                {
                    g.DrawString(info[i], font, brush, 10, 10 + (i * 20));
                }
            }
            picPreview.Image = infoBitmap;
        }

        private void ClearPreview()
        {
            picPreview.Image?.Dispose();
            picPreview.Image = null;
            lblPreview.Text = "File Preview";
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // Clean up resources
            picPreview.Image?.Dispose();
            base.OnFormClosed(e);
        }
    }

    public class ScanProgress
    {
        public int TotalFiles { get; set; }
        public int ProcessedFiles { get; set; }
        public string? CurrentFile { get; set; }
    }
}