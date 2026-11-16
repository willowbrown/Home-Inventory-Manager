using System.ComponentModel;

namespace Home_Inventory_Manager
{
    /// <summary>
    /// The list of attached files on the Inventory > File Attachments tab.
    /// You can open this in the Visual Studio designer to move things around.
    /// </summary>
    public partial class AttachmentsPanel : UserControl
    {
        private long? itemId;    // the item whose files are shown (null = none / not saved yet)

        /// <summary>
        /// Set by the main form. Called when you attach a file to an item that isn't saved
        /// yet; it should save the item and return its ID (or null if it couldn't).
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<long?>? SaveItemFirst { get; set; }

        public AttachmentsPanel()
        {
            InitializeComponent();
            UpdateButtons();
        }

        /// <summary>Shows the files for an item (null clears the list).</summary>
        public void ShowItem(long? itemId)
        {
            this.itemId = itemId;
            Reload();
        }

        private void Reload(long? selectId = null)
        {
            FileList.BeginUpdate();
            FileList.Items.Clear();
            if (itemId != null)
            {
                foreach (var f in ItemFiles.ForItem(itemId.Value))
                {
                    string type = Path.GetExtension(f.FileName).TrimStart('.').ToUpperInvariant();
                    var row = new ListViewItem(new[]
                    {
                        f.FileName, type, ItemFiles.SizeText(f.Size), f.Added?.ToString("g") ?? ""
                    }) { Tag = f };
                    FileList.Items.Add(row);
                    if (f.ID == selectId) row.Selected = true;
                }
            }
            FileList.EndUpdate();
            UpdateButtons();
        }

        private ItemFiles.FileInfoRow? SelectedFile =>
            FileList.SelectedItems.Count > 0 ? FileList.SelectedItems[0].Tag as ItemFiles.FileInfoRow : null;

        private void UpdateButtons()
        {
            bool any = SelectedFile != null;
            OpenFileBtn.Enabled = SaveCopyBtn.Enabled = DeleteFileBtn.Enabled = any;
        }

        private void FileList_SelectedIndexChanged(object? sender, EventArgs e) => UpdateButtons();

        private void AddFilesBtn_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Pick files to attach (receipts, manuals, warranty papers...)",
                Filter = "All files|*.*|PDF documents|*.pdf|Pictures|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Documents|*.doc;*.docx;*.txt;*.rtf",
                Multiselect = true,
            };
            if (dlg.ShowDialog(this) == DialogResult.OK)
                AttachFiles(dlg.FileNames);
        }

        private void AttachFiles(string[] paths)
        {
            if (paths.Length == 0) return;
            if (itemId == null)
            {
                itemId = SaveItemFirst?.Invoke();
                if (itemId == null) return;     // item couldn't be saved (e.g. no description yet)
            }

            long lastAdded = -1;
            var problems = new List<string>();
            Cursor = Cursors.WaitCursor;
            try
            {
                foreach (string path in paths)
                {
                    if (Directory.Exists(path))
                    {
                        problems.Add($"{Path.GetFileName(path)}: folders can't be attached, only files.");
                        continue;
                    }
                    try
                    {
                        lastAdded = ItemFiles.Add(itemId.Value, path);
                    }
                    catch (Exception ex)
                    {
                        problems.Add(ex is InvalidOperationException ? ex.Message : $"{Path.GetFileName(path)}: {ex.Message}");
                    }
                }
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            Reload(lastAdded);
            if (problems.Count > 0)
                MessageBox.Show("Some files weren't attached:\n\n" + string.Join("\n", problems),
                    "Attach Files", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Drag and drop from File Explorer
        private void FileList_DragEnter(object? sender, DragEventArgs e)
        {
            e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private void FileList_DragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] paths)
                AttachFiles(paths);
        }

        private void OpenFileBtn_Click(object? sender, EventArgs e) => OpenSelected();

        private void FileList_DoubleClick(object? sender, EventArgs e) => OpenSelected();

        private void OpenSelected()
        {
            var f = SelectedFile;
            if (f == null) return;
            try
            {
                ItemFiles.Open(f.ID, f.FileName);
            }
            catch (Win32Exception)
            {
                MessageBox.Show($"Windows doesn't have a program set up to open {Path.GetExtension(f.FileName)} files.\n\n" +
                    "Use \"Save a Copy...\" to save it somewhere instead.", "Open File",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void SaveCopyBtn_Click(object? sender, EventArgs e)
        {
            var f = SelectedFile;
            if (f == null) return;
            using var dlg = new SaveFileDialog
            {
                Title = "Save a copy of the attached file",
                FileName = f.FileName,
                Filter = "All files|*.*",
            };
            if (dlg.ShowDialog(this) == DialogResult.OK)
                ItemFiles.SaveCopy(f.ID, dlg.FileName);
        }

        private void DeleteFileBtn_Click(object? sender, EventArgs e)
        {
            var f = SelectedFile;
            if (f == null) return;
            if (MessageBox.Show($"Remove \"{f.FileName}\" from this item?\n\n" +
                    "This deletes the copy stored in Home Inventory Manager. The original file on your computer (if you still have it) isn't touched.",
                    "Delete Attachment", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            ItemFiles.Delete(f.ID);
            Reload();
        }
    }
}
