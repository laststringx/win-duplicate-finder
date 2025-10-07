using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace DuplicateFinder
{
    public class DuplicateFinderService
    {
        private readonly HashSet<string> _supportedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            // Common file types to scan (you can modify this list)
            ".txt", ".doc", ".docx", ".pdf", ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff",
            ".mp3", ".mp4", ".avi", ".mov", ".wmv", ".flv", ".zip", ".rar", ".7z",
            ".exe", ".dll", ".bin", ".iso", ".xls", ".xlsx", ".ppt", ".pptx",
            ".html", ".htm", ".css", ".js", ".xml", ".json", ".csv"
        };

        public async Task<List<List<FileInfo>>> FindDuplicatesAsync(
            string rootPath, 
            bool includeSubdirectories, 
            IProgress<ScanProgress> progress, 
            CancellationToken cancellationToken)
        {
            // Step 1: Get all files to process
            var allFiles = GetFilesToProcess(rootPath, includeSubdirectories);
            var fileHashes = new Dictionary<string, List<FileInfo>>();

            var scanProgress = new ScanProgress
            {
                TotalFiles = allFiles.Count,
                ProcessedFiles = 0
            };

            // Step 2: Calculate hashes for all files
            for (int i = 0; i < allFiles.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var file = allFiles[i];
                scanProgress.ProcessedFiles = i;
                scanProgress.CurrentFile = $"Processing: {file.Name}";
                progress?.Report(scanProgress);

                try
                {
                    // Skip files that are too large (> 2GB) or too small (0 bytes)
                    if (file.Length == 0 || file.Length > 2147483648) // 2GB limit
                        continue;

                    // Skip files that are currently in use
                    if (IsFileLocked(file))
                        continue;

                    var hash = await CalculateFileHashAsync(file.FullName, cancellationToken);
                    
                    if (!fileHashes.ContainsKey(hash))
                    {
                        fileHashes[hash] = new List<FileInfo>();
                    }
                    fileHashes[hash].Add(file);
                }
                catch (Exception ex)
                {
                    // Log error but continue processing other files
                    Console.WriteLine($"Error processing file {file.FullName}: {ex.Message}");
                }
            }

            // Final progress update
            scanProgress.ProcessedFiles = allFiles.Count;
            scanProgress.CurrentFile = "Analyzing results...";
            progress?.Report(scanProgress);

            // Step 3: Filter out files that don't have duplicates
            var duplicateGroups = fileHashes
                .Where(kvp => kvp.Value.Count > 1)
                .Select(kvp => kvp.Value)
                .OrderByDescending(group => group.Count)
                .ThenByDescending(group => group[0].Length)
                .ToList();

            return duplicateGroups;
        }

        private List<FileInfo> GetFilesToProcess(string rootPath, bool includeSubdirectories)
        {
            var files = new List<FileInfo>();
            var searchOption = includeSubdirectories ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;

            try
            {
                var directoryInfo = new DirectoryInfo(rootPath);
                var allFiles = directoryInfo.GetFiles("*", searchOption);

                foreach (var file in allFiles)
                {
                    try
                    {
                        // Skip system files and hidden files
                        if ((file.Attributes & FileAttributes.Hidden) != 0 ||
                            (file.Attributes & FileAttributes.System) != 0)
                            continue;

                        // Skip temporary files
                        if (file.Name.StartsWith("~") || file.Extension.Equals(".tmp", StringComparison.OrdinalIgnoreCase))
                            continue;

                        // Only include supported file extensions (optional filter)
                        // Comment out the next 3 lines if you want to scan all file types
                        if (!string.IsNullOrEmpty(file.Extension) && 
                            !_supportedExtensions.Contains(file.Extension))
                            continue;

                        files.Add(file);
                    }
                    catch (Exception)
                    {
                        // Skip files that cause access issues
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DirectoryNotFoundException($"Error accessing directory: {ex.Message}");
            }

            return files;
        }

        private async Task<string> CalculateFileHashAsync(string filePath, CancellationToken cancellationToken)
        {
            using var sha256 = SHA256.Create();
            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 8192, useAsync: true);
            
            var buffer = new byte[8192];
            int bytesRead;
            
            while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
            {
                sha256.TransformBlock(buffer, 0, bytesRead, null, 0);
                cancellationToken.ThrowIfCancellationRequested();
            }
            
            sha256.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
            
            var hashBytes = sha256.Hash ?? throw new InvalidOperationException("Hash calculation failed");
            return Convert.ToHexString(hashBytes);
        }

        private bool IsFileLocked(FileInfo file)
        {
            try
            {
                using var stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.None);
                return false;
            }
            catch (IOException)
            {
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                return true;
            }
        }

        public async Task<string> CalculateFileHashForDisplayAsync(string filePath)
        {
            try
            {
                return await CalculateFileHashAsync(filePath, CancellationToken.None);
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
    }
}