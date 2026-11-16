using System.Data.SQLite;

namespace Home_Inventory_Manager
{
    /// <summary>
    /// One window for editing either the Locations list or the Categories list.
    /// Renaming also updates every item that uses the old name; deleting clears it
    /// from those items (the items themselves are kept).
    /// </summary>
    public partial class ListEditorForm : Form
    {
        // Table and column names are fixed here - never typed in by the user.
        private readonly string table;       // "Locations" or "Categories"
        private readonly string column;      // "Location"  or "Category" (same name in the Inventory table)
        private readonly string thing;       // "location"  or "category" (for messages)

        public static ListEditorForm ForLocations() => new ListEditorForm("Locations", "Location", "location");
        public static ListEditorForm ForCategories() => new ListEditorForm("Categories", "Category", "category");

        // Needed by the Visual Studio designer.
        public ListEditorForm() : this("Locations", "Location", "location") { }

        private ListEditorForm(string table, string column, string thing)
        {
            InitializeComponent();
            this.table = table;
            this.column = column;
            this.thing = thing;
            Text = $"Edit {table}";
            Load += (s, e) => Reload();
        }

        /// <summary>Fills the list with every name and how many items use it.</summary>
        private void Reload(string? select = null)
        {
            NameList.BeginUpdate();
            NameList.Items.Clear();
            using (var conn = Database.Open())
            using (var cmd = new SQLiteCommand(
                $"SELECT t.{column}, (SELECT COUNT(*) FROM Inventory i WHERE i.{column} = t.{column}) " +
                $"FROM {table} t ORDER BY t.{column} COLLATE NOCASE", conn))
            using (var dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    string name = dr.GetString(0);
                    var row = new ListViewItem(new[] { name, dr.GetInt64(1).ToString() }) { Tag = name };
                    NameList.Items.Add(row);
                    if (name == select) row.Selected = true;
                }
            }
            NameList.EndUpdate();
            NameList.SelectedItems.Cast<ListViewItem>().FirstOrDefault()?.EnsureVisible();
            UpdateButtons();
        }

        private string? SelectedName => NameList.SelectedItems.Count > 0 ? NameList.SelectedItems[0].Tag as string : null;

        private int SelectedCount => NameList.SelectedItems.Count > 0 ? int.Parse(NameList.SelectedItems[0].SubItems[1].Text) : 0;

        private void UpdateButtons() => RenameBtn.Enabled = DeleteBtn.Enabled = SelectedName != null;

        private void NameList_SelectedIndexChanged(object? sender, EventArgs e) => UpdateButtons();

        private bool NameExists(SQLiteConnection conn, string name, string? except = null)
        {
            using var cmd = new SQLiteCommand(
                $"SELECT COUNT(*) FROM {table} WHERE {column} = @n COLLATE NOCASE AND {column} <> @except", conn);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@except", except ?? "");
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }

        private void AddBtn_Click(object? sender, EventArgs e)
        {
            string? name = InputBox.Ask(this, $"Add {thing}", $"Name of the new {thing}:", "");
            if (name == null) return;

            using (var conn = Database.Open())
            {
                if (NameExists(conn, name))
                {
                    MessageBox.Show($"There's already a {thing} called \"{name}\".", Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                using var cmd = new SQLiteCommand($"INSERT INTO {table} ({column}) VALUES (@n)", conn);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.ExecuteNonQuery();
            }
            Reload(name);
        }

        private void RenameBtn_Click(object? sender, EventArgs e)
        {
            string? oldName = SelectedName;
            if (oldName == null) return;
            string? newName = InputBox.Ask(this, $"Rename {thing}", $"New name for \"{oldName}\":", oldName);
            if (newName == null || newName == oldName) return;

            using var conn = Database.Open();
            if (NameExists(conn, newName, except: oldName))
            {
                MessageBox.Show($"There's already a {thing} called \"{newName}\".", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Rename in the list AND in every item that uses it, all or nothing.
            using (var tx = conn.BeginTransaction())
            {
                using (var cmd = new SQLiteCommand($"UPDATE {table} SET {column} = @new WHERE {column} = @old", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@new", newName);
                    cmd.Parameters.AddWithValue("@old", oldName);
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = new SQLiteCommand($"UPDATE Inventory SET {column} = @new WHERE {column} = @old", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@new", newName);
                    cmd.Parameters.AddWithValue("@old", oldName);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
            Reload(newName);
        }

        private void DeleteBtn_Click(object? sender, EventArgs e)
        {
            string? name = SelectedName;
            if (name == null) return;

            int count = SelectedCount;
            string question = count == 0
                ? $"Delete the {thing} \"{name}\"?"
                : $"{count} item{(count == 1 ? " is" : "s are")} set to \"{name}\".\n\n" +
                  $"Delete it anyway? Those items will be kept, with their {thing} left blank.";
            if (MessageBox.Show(question, $"Delete {thing}", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            using (var conn = Database.Open())
            using (var tx = conn.BeginTransaction())
            {
                using (var cmd = new SQLiteCommand($"UPDATE Inventory SET {column} = '' WHERE {column} = @n", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = new SQLiteCommand($"DELETE FROM {table} WHERE {column} = @n", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
            Reload();
        }
    }

    /// <summary>A small "type a name" window. Returns null if cancelled or left blank.</summary>
    internal static class InputBox
    {
        public static string? Ask(IWin32Window owner, string title, string prompt, string startText)
        {
            using var form = new Form
            {
                Text = title,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(340, 110),
            };
            var label = new Label { Text = prompt, Location = new Point(12, 12), Size = new Size(316, 20) };
            var box = new TextBox { Text = startText, Location = new Point(12, 36), Size = new Size(316, 23), Name = "InputText" };
            var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(172, 72), Size = new Size(75, 28) };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(253, 72), Size = new Size(75, 28) };
            form.Controls.AddRange(new Control[] { label, box, ok, cancel });
            form.AcceptButton = ok;
            form.CancelButton = cancel;

            if (form.ShowDialog(owner) != DialogResult.OK) return null;
            string text = box.Text.Trim();
            return text == "" ? null : text;
        }

        /// <summary>A small "pick one from this list" window. Returns the chosen item, or null if cancelled.</summary>
        public static T? Choose<T>(IWin32Window owner, string title, string prompt, IList<T> choices, string displayMember)
            where T : class
        {
            using var form = new Form
            {
                Text = title,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(340, 110),
            };
            var label = new Label { Text = prompt, Location = new Point(12, 12), Size = new Size(316, 20) };
            var list = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(12, 36),
                Size = new Size(316, 23),
                Name = "ChoiceList",
                DisplayMember = displayMember,
            };
            foreach (var c in choices) list.Items.Add(c);
            if (list.Items.Count > 0) list.SelectedIndex = 0;
            var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(172, 72), Size = new Size(75, 28) };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(253, 72), Size = new Size(75, 28) };
            form.Controls.AddRange(new Control[] { label, list, ok, cancel });
            form.AcceptButton = ok;
            form.CancelButton = cancel;

            return form.ShowDialog(owner) == DialogResult.OK ? list.SelectedItem as T : null;
        }
    }
}
