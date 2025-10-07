# Duplicate File Finder
*Created with ❤ by Laststringx*

A Windows .NET desktop application that finds duplicate files based on SHA256 hash comparison.

## Features

- **SHA256 Hash-Based Detection**: Uses cryptographic hashing to accurately identify duplicate files regardless of filename or location
- **Recursive Directory Scanning**: Option to include or exclude subdirectories
- **Progress Tracking**: Real-time progress bar and status updates during scanning
- **Cancellation Support**: Ability to cancel long-running scans
- **Interactive Results**: Tree view showing duplicate groups with file details
- **Image Preview**: Live preview of images when selected in the results tree
- **File Information Display**: Shows detailed file info for non-image files in the preview panel
- **Auto-Delete Duplicates**: One-click button to automatically select all but the first file from each duplicate group
- **Selective Deletion**: Check boxes to manually select specific files for deletion
- **File Size Display**: Shows formatted file sizes (B, KB, MB, GB, TB)
- **Watermark**: Application branded with "Created with ❤ by Laststringx"
- **Error Handling**: Graceful handling of locked files, access denied errors, and other exceptions

## How to Use

1. **Select Folder**: Click "Browse..." to choose the folder you want to scan for duplicates
2. **Configure Options**: 
   - Check/uncheck "Include subfolders" to scan recursively or not
3. **Start Scan**: Click "Start Scan" to begin the duplicate detection process
4. **Monitor Progress**: Watch the progress bar and status messages
5. **Review Results**: Examine the duplicate groups shown in the tree view
6. **Preview Files**: Click on any file in the results to see a preview in the right panel
   - Images will display as thumbnails
   - Other files will show detailed file information
7. **Delete Duplicates**: 
   - **Auto Delete**: Click "Auto Delete" to automatically select all but the first file from each group
   - **Manual Selection**: Check boxes next to specific files you want to delete
   - Click "Delete Selected" to remove chosen files
   - Confirm the deletion in the dialog box

## Technical Details

### Supported File Types
The application includes a filter for common file types including:
- Documents: .txt, .doc, .docx, .pdf, .xls, .xlsx, .ppt, .pptx
- Images: .jpg, .jpeg, .png, .gif, .bmp, .tiff
- Media: .mp3, .mp4, .avi, .mov, .wmv, .flv
- Archives: .zip, .rar, .7z
- Web: .html, .htm, .css, .js, .xml, .json, .csv
- Executables: .exe, .dll, .bin, .iso

To scan ALL file types, comment out the file extension filter in `DuplicateFinderService.cs`.

### Performance Considerations

- Files larger than 2GB are automatically skipped
- Empty files (0 bytes) are skipped
- Hidden and system files are excluded
- Files currently in use (locked) are skipped
- Uses async I/O for better performance on large files

### Algorithm

1. **File Discovery**: Recursively scans the selected directory for eligible files
2. **Hash Calculation**: Computes SHA256 hash for each file using streaming to handle large files
3. **Duplicate Grouping**: Groups files with identical hashes
4. **Result Display**: Shows groups with 2 or more files, sorted by group size and file size

## Building and Running

### Prerequisites
- .NET 8.0 or later
- Windows operating system

### Build Instructions
```bash
dotnet build
```

### Run Instructions
```bash
dotnet run
```

## Test Files

The project includes sample test files in the `TestFiles` directory to demonstrate the functionality:
- **Text Files**: `sample1.txt`, `sample1_duplicate.txt`, and `Subfolder/sample1_copy.txt` are identical
- **Text Files**: `another_file.txt` and `another_file_duplicate.txt` are identical  
- **Unique File**: `unique_file.txt` has unique content
- **Image Files**: `test_image1.png`, `test_image1_duplicate.png`, and `test_image1_copy.png` are identical PNG images
- **Unique Image**: `test_image2.png` has unique content

## Safety Features

- **Confirmation Dialog**: Requires explicit confirmation before deleting files
- **Deletion Summary**: Shows results of deletion operations including any errors
- **Read-Only Interface**: Selected folder path is read-only to prevent accidental changes
- **UI State Management**: Properly disables/enables controls during operations

## Error Handling

The application gracefully handles:
- Access denied errors
- Files in use by other applications
- Network drive disconnections
- Invalid file paths
- Insufficient permissions

## New Enhanced Features

### Image Preview
- **Live Preview**: When you click on an image file in the results, it displays as a thumbnail in the preview panel
- **Supported Formats**: `.jpg`, `.jpeg`, `.png`, `.gif`, `.bmp`, `.tiff`, `.tif`, `.ico`, `.webp`
- **Auto-resize**: Images are automatically scaled to fit the preview panel while maintaining aspect ratio

### Auto-Delete Function  
- **Smart Selection**: Automatically selects all duplicate files except the first one from each group
- **One-Click Operation**: Single button click to prepare all duplicates for deletion
- **Safety Confirmation**: Still requires user confirmation before actual deletion

### Watermark & Branding
- **Title Bar**: Application title includes "Created with ❤ by Laststringx"
- **Footer Watermark**: Subtle watermark at the bottom of the main window
- **Professional Appearance**: Maintains clean, professional look while showing creator attribution

## Future Enhancements

Potential improvements could include:
- Move duplicates to recycle bin instead of permanent deletion
- Export results to CSV/Excel
- Custom file type filters
- Minimum file size threshold
- Video file preview support
- Document preview (PDF, Word, etc.)
- Duplicate file renaming options
- Network drive optimization
- Batch operations with progress tracking