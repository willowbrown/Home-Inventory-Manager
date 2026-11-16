using System.Data;
using System.Data.SQLite;
using System.Windows.Forms.DataVisualization.Charting;

namespace Home_Inventory_Manager
{
    public partial class Form1 : Form
    {

        static string ds = Database.ConnectionString;
        public string nameofitem = "";
        private int imageid = 0;

        public Form1()
        {
            InitializeComponent();
            pictureBox1.Click += Image1_Click;   // click the photo to see it full size
            SetUpInventoryTab();
            SetUpBackupMenu();
            SetUpResidenceTab();
            SetUpPropertyBar();
            // The database is created/checked once at startup in Program.cs (Database.EnsureCreated).
            RefreshPropertyList(Residences.LastUsed());
            GetResidenceInfo();
        }

        //**********************************************************************************************************
        // PROPERTIES  (the bar at the top: pick which home you're looking at, add/rename/delete homes)
        //
        // Everything on the Residence and Inventory tabs belongs to the property picked here.
        //**********************************************************************************************************

        private long currentResidenceId;                      // the property being shown
        private ToolStripComboBox propertyPicker = new();
        private bool loadingProperties;                       // stops the picker reacting while it's being filled

        private void SetUpPropertyBar()
        {
            var bar = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden, Dock = DockStyle.Top, Padding = new Padding(6, 2, 6, 2) };
            bar.Items.Add(new ToolStripLabel("Property:") { Font = new Font(Font, FontStyle.Bold) });

            propertyPicker.DropDownStyle = ComboBoxStyle.DropDownList;
            propertyPicker.AutoSize = false;
            propertyPicker.Width = 400;
            propertyPicker.ToolTipText = "Pick which home to show";
            propertyPicker.SelectedIndexChanged += (s, e) => PropertyPicked();
            bar.Items.Add(propertyPicker);

            bar.Items.Add(new ToolStripSeparator());
            bar.Items.Add("Add Property...", null, (s, e) => AddProperty());
            bar.Items.Add("Rename...", null, (s, e) => RenameProperty());
            bar.Items.Add("Delete Property...", null, (s, e) => DeleteProperty());

            Controls.Add(bar);      // added last, so it docks above the tabs
        }

        /// <summary>Refills the picker and selects a property (the given one if it still exists, else the first).</summary>
        private void RefreshPropertyList(long? select)
        {
            using (var conn = Database.Open())
                Residences.EnsureAtLeastOne(conn);      // e.g. after "New File" emptied everything

            var all = Residences.All();
            var pick = all.FirstOrDefault(p => p.ID == select) ?? all[0];

            loadingProperties = true;
            try
            {
                propertyPicker.Items.Clear();
                foreach (var p in all) propertyPicker.Items.Add(p);
                propertyPicker.ComboBox.DisplayMember = "Name";
                propertyPicker.SelectedItem = pick;
            }
            finally
            {
                loadingProperties = false;
            }
            currentResidenceId = pick.ID;
            Residences.SetLastUsed(pick.ID);
        }

        private Residences.Property? PickedProperty => propertyPicker.SelectedItem as Residences.Property;

        /// <summary>The user picked a different property in the drop-down.</summary>
        private void PropertyPicked()
        {
            if (loadingProperties || PickedProperty == null || PickedProperty.ID == currentResidenceId) return;

            if (!ConfirmLeaveResidence() || !ConfirmLeaveItem(out _))
            {
                // Cancel: put the picker back on the property being edited.
                loadingProperties = true;
                propertyPicker.SelectedItem = propertyPicker.Items.Cast<Residences.Property>().First(p => p.ID == currentResidenceId);
                loadingProperties = false;
                return;
            }
            currentResidenceId = PickedProperty.ID;
            Residences.SetLastUsed(currentResidenceId);
            ShowCurrentProperty();
        }

        /// <summary>Loads the Residence and Inventory tabs for the current property.</summary>
        private void ShowCurrentProperty()
        {
            currentItemId = null;
            GetResidenceInfo();
            LoadInventoryGrid();
        }

        private void AddProperty()
        {
            if (!ConfirmLeaveResidence() || !ConfirmLeaveItem(out _)) return;

            string? name = InputBox.Ask(this, "Add Property",
                "Name for the new property (for example \"Lake cabin\" or \"Mum's flat\"):", "");
            if (name == null) return;
            if (Residences.NameExists(name))
            {
                MessageBox.Show($"There's already a property called \"{name}\".", "Add Property",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            long id = Residences.Add(name);
            RefreshPropertyList(id);
            ShowCurrentProperty();
            tabControl1.SelectedTab = tabPage1;      // ready to type the new address
            tabControl2.SelectedIndex = 0;
            StrtAddrBox.Focus();
        }

        private void RenameProperty()
        {
            var current = PickedProperty;
            if (current == null) return;
            string? name = InputBox.Ask(this, "Rename Property", $"New name for \"{current.Name}\":", current.Name);
            if (name == null || name == current.Name) return;
            if (Residences.NameExists(name, current.ID))
            {
                MessageBox.Show($"There's already a property called \"{name}\".", "Rename Property",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Residences.Rename(current.ID, name);
            RefreshPropertyList(current.ID);     // same property, so nothing else needs reloading
        }

        private void DeleteProperty()
        {
            var current = PickedProperty;
            if (current == null) return;
            if (propertyPicker.Items.Count == 1)
            {
                MessageBox.Show("This is your only property, so it can't be deleted.\n\n" +
                    "To clear everything and start again, use New File on the Residence tab.",
                    "Delete Property", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var (items, appraisals) = Residences.Counts(current.ID);
            if (MessageBox.Show($"Delete the property \"{current.Name}\"?\n\n" +
                    $"This also deletes its {items} item{(items == 1 ? "" : "s")} (with their photos, repairs and files) " +
                    $"and {appraisals} appraisal{(appraisals == 1 ? "" : "s")}.\n\n" +
                    "A backup of all your data is saved first, so you can get it back with Database > Restore from Backup.",
                    "Delete Property", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            // Safety backup first, then delete.
            Directory.CreateDirectory(DatabaseBackup.SafetyFolder);
            string safeName = string.Concat(current.Name.Split(Path.GetInvalidFileNameChars()));
            string backup = Path.Combine(DatabaseBackup.SafetyFolder,
                $"Before deleting {safeName} {DateTime.Now:yyyy-MM-dd HHmmss}.db");
            DatabaseBackup.BackupTo(backup);
            Residences.Delete(current.ID);

            residenceSnapshot = ResidenceSnapshot();   // its unsaved typing (if any) went with it
            RefreshPropertyList(null);
            ShowCurrentProperty();
            UpdateLastBackupLabel();
            MessageBox.Show($"\"{current.Name}\" was deleted.\n\nA backup from just before was saved to:\n{backup}",
                "Delete Property", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        //**********************************************************************************************************
        // RESIDENCE TAB  (address, specifications, features, mortgage, insurance, appraisals, home warranty)
        //
        // Everything on this tab is loaded once (at start-up, after a restore or a "New File") and
        // saved together with the Save button. The Save button lights up only when something changed.
        //**********************************************************************************************************

        private string residenceSnapshot = "";   // what the boxes held when last loaded/saved

        private Control[] ResidenceBoxes => new Control[]
        {
            StrtAddrBox, AptNoBox, CityBox, StateBox, ZipBox, PhoneNumBox, yrbltBox, IntAreaBox, LotAreaBox,
            BedRmBox, BathRmBox, GarageBox, MortgageBox, InsuranceBox, NotesBox, WarrantyBox
        };

        /// <summary>Hooks up change tracking on every Residence box (called once from the constructor).</summary>
        private void SetUpResidenceTab()
        {
            foreach (var box in ResidenceBoxes)
                box.TextChanged += (s, e) => SaveBtn.Enabled = IsResidenceChanged();

            SaveBtn.ToolTipText = "Save the residence details";
            NewFileBtn.ToolTipText = "Start a brand-new, empty inventory (your current data is backed up first)";

            // Ctrl+S saves whichever part of the app you're in.
            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.S)
                {
                    e.SuppressKeyPress = true;
                    if (tabControl1.SelectedTab == tabPage1) SaveResidence();
                    else SaveItem();
                }
            };
        }

        private string ResidenceSnapshot() => string.Join("\u0001", ResidenceBoxes.Select(b => b.Text));

        private bool IsResidenceChanged() => ResidenceSnapshot() != residenceSnapshot;

        private void GetResidenceInfo()
        {
            using (var conn = Database.Open())
            using (var cmd = new SQLiteCommand("SELECT * FROM Residence WHERE ID = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", currentResidenceId);
                using var dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    StrtAddrBox.Text = dr["StreetAddr"].ToString();
                    AptNoBox.Text = dr["ApartNum"].ToString();
                    CityBox.Text = dr["City"].ToString();
                    StateBox.Text = dr["State"].ToString();
                    ZipBox.Text = dr["ZipCode"].ToString();
                    PhoneNumBox.Text = dr["Phone"].ToString();
                    yrbltBox.Text = dr["YearBuilt"].ToString();
                    IntAreaBox.Text = dr["InteriorArea"].ToString();
                    LotAreaBox.Text = dr["LotArea"].ToString();
                    BedRmBox.Text = dr["Bedrooms"].ToString();
                    BathRmBox.Text = dr["Bathrooms"].ToString();
                    GarageBox.Text = dr["Garage"].ToString();
                    MortgageBox.Text = dr["Mortgage"].ToString();
                    InsuranceBox.Text = dr["Insurance"].ToString();
                    NotesBox.Text = dr["Notes"].ToString();
                    WarrantyBox.Text = dr["Warranty"].ToString();
                }
                else
                {
                    foreach (var box in ResidenceBoxes) box.Text = "";
                }
            }
            residenceSnapshot = ResidenceSnapshot();
            SaveBtn.Enabled = false;
            GetAppraisals();
        }

        /// <summary>Saves the Residence boxes. Returns false if something needs fixing first.</summary>
        private bool SaveResidence()
        {
            if (!CheckWholeNumber(yrbltBox, "Year built", 1600, DateTime.Today.Year + 2) ||
                !CheckNumber(BedRmBox, "Bedrooms") ||
                !CheckNumber(BathRmBox, "Bathrooms"))
            {
                tabControl1.SelectedTab = tabPage1;
                tabControl2.SelectedIndex = 0;
                return false;
            }

            using (var conn = Database.Open())
            using (var cmd = new SQLiteCommand(
                "UPDATE Residence SET StreetAddr = @straddr, ApartNum = @aptno, City = @city, State = @state, " +
                "ZipCode = @zip, Phone = @phon, YearBuilt = @yrblt, InteriorArea = @intarea, LotArea = @lotarea, " +
                "Bedrooms = @bedrms, Bathrooms = @bathrms, Garage = @garage, Mortgage = @mort, Insurance = @ins, " +
                "Notes = @notes, Warranty = @warrnty " +
                "WHERE ID = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", currentResidenceId);
                cmd.Parameters.AddWithValue("@straddr", StrtAddrBox.Text.Trim());
                cmd.Parameters.AddWithValue("@aptno", AptNoBox.Text.Trim());
                cmd.Parameters.AddWithValue("@city", CityBox.Text.Trim());
                cmd.Parameters.AddWithValue("@state", StateBox.Text.Trim());
                cmd.Parameters.AddWithValue("@zip", ZipBox.Text.Trim());
                cmd.Parameters.AddWithValue("@phon", PhoneNumBox.Text.Trim());
                cmd.Parameters.AddWithValue("@yrblt", yrbltBox.Text.Trim());
                cmd.Parameters.AddWithValue("@intarea", IntAreaBox.Text.Trim());
                cmd.Parameters.AddWithValue("@lotarea", LotAreaBox.Text.Trim());
                cmd.Parameters.AddWithValue("@bedrms", BedRmBox.Text.Trim());
                cmd.Parameters.AddWithValue("@bathrms", BathRmBox.Text.Trim());
                cmd.Parameters.AddWithValue("@garage", GarageBox.Text.Trim());
                cmd.Parameters.AddWithValue("@mort", MortgageBox.Text);
                cmd.Parameters.AddWithValue("@ins", InsuranceBox.Text);
                cmd.Parameters.AddWithValue("@notes", NotesBox.Text);
                cmd.Parameters.AddWithValue("@warrnty", WarrantyBox.Text);
                cmd.ExecuteNonQuery();
            }
            residenceSnapshot = ResidenceSnapshot();
            SaveBtn.Enabled = false;
            return true;
        }

        private static bool CheckNumber(TextBox box, string name)
        {
            string text = box.Text.Trim();
            if (text == "" || decimal.TryParse(text, out _)) return true;
            MessageBox.Show($"{name} should be a number, for example 3 (or 2.5 for bathrooms).", "Save",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            box.Focus();
            return false;
        }

        private static bool CheckWholeNumber(TextBox box, string name, int min, int max)
        {
            string text = box.Text.Trim();
            if (text == "" || (int.TryParse(text, out int n) && n >= min && n <= max)) return true;
            MessageBox.Show($"{name} should be a year between {min} and {max}.", "Save",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            box.Focus();
            return false;
        }

        /// <summary>
        /// If the Residence tab has unsaved changes, asks Save / Don't Save / Cancel.
        /// Returns false if the user wants to stay (Cancel, or the save didn't work).
        /// </summary>
        private bool ConfirmLeaveResidence()
        {
            if (!IsResidenceChanged()) return true;
            var answer = MessageBox.Show("Save your changes to the Residence details?\n\n" +
                    "Yes = save,  No = throw the changes away,  Cancel = go back.",
                "Unsaved Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Cancel) return false;
            if (answer == DialogResult.No) return true;
            return SaveResidence();
        }

        private void GetAppraisals()
        {
            var dt = new DataTable();
            using (var conn = Database.Open())
            using (var cmd = new SQLiteCommand(
                "SELECT ID, DateOfAppraisal, Amount FROM Appraisals WHERE ResidenceID = @res ORDER BY ID", conn))
            {
                cmd.Parameters.AddWithValue("@res", currentResidenceId);
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);
            }

            dataGridView1.DataSource = dt;
            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].Width = 80;
            dataGridView1.Columns[1].HeaderText = "Date";
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[2].Width = 100;

            chart1.Series.Clear();
            var series = new Series("Appraisals")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.Green,
                YValueType = ChartValueType.Double,
                IsXValueIndexed = true,          // space the bars evenly, one per appraisal
            };
            chart1.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.Gray;
            chart1.ChartAreas[0].AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            chart1.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            chart1.ChartAreas[0].AxisY.LabelStyle.Format = "C0";

            foreach (DataRow row in dt.Rows)
            {
                // Amounts are stored as typed (e.g. "$350,000"), so read them as money.
                string date = row["DateOfAppraisal"]?.ToString() ?? "";
                if (decimal.TryParse(row["Amount"]?.ToString(), System.Globalization.NumberStyles.Currency,
                        System.Globalization.CultureInfo.CurrentCulture, out decimal amount))
                {
                    // One bar per appraisal, labelled with its date. (Passing the date as the
                    // X value made every bar land in the same spot.)
                    int i = series.Points.AddY((double)amount);
                    series.Points[i].AxisLabel = date;
                }
            }
            chart1.Series.Add(series);
        }

        private void tabControl2_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            // Nothing to reload here any more: the boxes are loaded once and kept as you type.
            // (Reloading on every tab change used to wipe out unsaved typing.)
        }

        private void NewAppBtn_Click(object sender, System.EventArgs e)
        {
            using Form2 form2 = new Form2();
            form2.ResidenceId = currentResidenceId;
            form2.StartPosition = FormStartPosition.CenterParent;
            form2.ShowDialog(this);
            GetAppraisals();
        }

        private void DelAppBtn_Click(object sender, System.EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Pick an appraisal in the list first.", "Delete Appraisal",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = dataGridView1.CurrentRow;
            string text = $"{row.Cells[1].Value} - {row.Cells[2].Value}";
            if (MessageBox.Show($"Are you sure you want to delete the appraisal {text}?", "Delete Appraisal",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (var conn = Database.Open())
            using (var cmd = new SQLiteCommand("DELETE FROM Appraisals WHERE ID = @ID", conn))
            {
                cmd.Parameters.AddWithValue("@ID", row.Cells[0].Value);
                cmd.ExecuteNonQuery();
            }
            GetAppraisals();
        }

        private void SaveBtn_Click(object sender, EventArgs e) => SaveResidence();

        /// <summary>
        /// "New File": start a brand-new, empty inventory. Everything currently in the app is
        /// backed up first (it can be brought back with Database > Restore from Backup).
        /// </summary>
        private void NewFileBtn_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Start a new, empty inventory?\n\n" +
                    "This clears EVERYTHING, for ALL properties: the residence details, appraisals, and all items " +
                    "with their photos, repairs and attached files.\n\n" +
                    "(To remove just one home, use Delete Property at the top instead.)\n\n" +
                    "A backup of your current data is saved first, so you can get it back later with " +
                    "Database > Restore from Backup.",
                    "New File", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            // Any unsaved typing is thrown away on purpose here - the user asked to start over.
            string backupPath;
            Cursor = Cursors.WaitCursor;
            try
            {
                backupPath = DatabaseBackup.StartFresh();
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            ReloadEverything();
            tabControl1.SelectedTab = tabPage1;
            tabControl2.SelectedIndex = 0;
            UpdateLastBackupLabel();
            MessageBox.Show("You now have a new, empty inventory.\n\nYour previous data was backed up to:\n" + backupPath,
                "New File", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Loads every part of the window from the database again (after Restore or New File).</summary>
        private void ReloadEverything()
        {
            currentItemId = null;
            RefreshPropertyList(currentResidenceId);     // the list of homes may have changed too
            GetResidenceInfo();
            itemDetails.LoadLists();
            LoadFilterList();
            lastFilterIndex = listBox1.SelectedIndex;
            LoadInventoryGrid();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            itemDetails.LoadLists();
            LoadFilterList();
            LoadInventoryGrid();
        }

        //**********************************************************************************************************
        // INVENTORY ITEMS
        //**********************************************************************************************************

        private ItemDetails itemDetails = new ItemDetails();   // the boxes on the General tab
        private TextBox itemNotesBox = new TextBox();          // the box on the Notes tab
        private WarrantyDetails warrantyDetails = new WarrantyDetails();   // the Warranty/Insurance tab
        private RepairHistory repairHistory = new RepairHistory();         // the Maintenance/Repair History tab
        private AttachmentsPanel attachments = new AttachmentsPanel();     // the File Attachments tab
        private long? currentItemId;                           // item being shown (null = new, not saved)
        private bool loadingGrid;                              // stops the grid reloading itself in a loop
        private bool loadingFilter;
        private int lastFilterIndex;                           // so a cancelled filter click can be undone
        private string savedSnapshot = "";                     // what the boxes held when last loaded/saved

        /// <summary>Puts the item boxes on the General and Notes tabs and hooks up the buttons.</summary>
        private void SetUpInventoryTab()
        {
            itemDetails.Dock = DockStyle.Fill;
            tabPage8.Controls.Add(itemDetails);
            itemDetails.BringToFront();        // so it fills the space under the menu bar

            warrantyDetails.Dock = DockStyle.Fill;
            tabPage10.Controls.Add(warrantyDetails);

            repairHistory.Dock = DockStyle.Fill;
            tabPage9.Controls.Add(repairHistory);
            repairHistory.SaveItemFirst = () =>
            {
                SaveItem();
                return currentItemId;
            };

            FAttBox.Visible = false;            // the old placeholder list from the designer
            attachments.Dock = DockStyle.Fill;
            tabPage11.Controls.Add(attachments);
            attachments.BringToFront();
            attachments.SaveItemFirst = () =>
            {
                SaveItem();
                return currentItemId;
            };

            itemNotesBox.Multiline = true;
            itemNotesBox.ScrollBars = ScrollBars.Vertical;
            itemNotesBox.Dock = DockStyle.Fill;
            tabPage12.Controls.Add(itemNotesBox);

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;     // fit the photo without stretching it
            pictureBox1.Cursor = Cursors.Hand;
            toolStripMenuItem2.Click += (s, e) => DeletePhoto();
            toolStripMenuItem3.Click += (s, e) => { if (photoIndex > 0) ShowPhoto(photoIndex - 1); };
            toolStripMenuItem4.Click += (s, e) => { if (photoIndex < photoIds.Count - 1) ShowPhoto(photoIndex + 1); };
            toolStripMenuItem3.ToolTipText = "Previous photo";
            toolStripMenuItem4.ToolTipText = "Next photo";
            toolStripTextBox1.ReadOnly = true;

            var reportBtn = new ToolStripMenuItem("Inventory Report...") { Alignment = ToolStripItemAlignment.Right };
            reportBtn.Click += (s, e) => MakeReport();
            menuStrip3.Items.Add(reportBtn);

            var moveBtn = new ToolStripMenuItem("Move to Property...")
            {
                ToolTipText = "Move this item (with its photos, repairs and files) to another of your properties",
            };
            moveBtn.Click += (s, e) => MoveItemToProperty();
            menuStrip3.Items.Insert(menuStrip3.Items.IndexOf(delBtn) + 1, moveBtn);

            newInvItmBtn.Click += (s, e) => { if (ConfirmLeaveItem(out _)) NewItem(); };
            SaveInvBtn.Click += (s, e) => SaveItem();
            delBtn.Click += (s, e) => DeleteItem();

            dataGridView2.ColumnHeadersVisible = true;
            dataGridView2.RowHeadersVisible = false;
            dataGridView2.SelectionChanged += (s, e) => GridSelectionChanged();
            listBox1.SelectedIndexChanged += (s, e) => FilterChanged();

            // Closing the program with unsaved changes asks first too.
            FormClosing += (s, e) => { if (!ConfirmLeaveResidence() || !ConfirmLeaveItem(out _)) e.Cancel = true; };
        }

        //------------------------------------------------------------------------------------------
        // Unsaved-changes check
        //------------------------------------------------------------------------------------------

        private string CurrentSnapshot() =>
            itemDetails.Snapshot() + "\u0002" + warrantyDetails.Snapshot() + "\u0002" + itemNotesBox.Text;

        /// <summary>Call after loading or saving an item: "what's on screen now counts as saved".</summary>
        private void MarkItemSaved() => savedSnapshot = CurrentSnapshot();

        private bool IsItemChanged() => CurrentSnapshot() != savedSnapshot;

        /// <summary>
        /// Before moving away from the item on screen: if it has unsaved changes, asks
        /// Save / Don't Save / Cancel. Returns false if the user wants to stay (Cancel,
        /// or the save didn't work). "saved" tells the caller a save happened.
        /// </summary>
        private bool ConfirmLeaveItem(out bool saved)
        {
            saved = false;
            if (!IsItemChanged()) return true;

            string name = itemDetails.DescriptionText;
            string question = currentItemId == null
                ? (name == "" ? "Save the new item?" : $"Save the new item \"{name}\"?")
                : $"Save your changes to \"{name}\"?";

            var answer = MessageBox.Show(question + "\n\nYes = save,  No = throw the changes away,  Cancel = go back.",
                "Unsaved Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (answer == DialogResult.Cancel) return false;
            if (answer == DialogResult.No) return true;

            saved = SaveItem();
            return saved;           // if saving failed (e.g. no description), stay on the item
        }

        /// <summary>Highlights the row for an item without loading anything (null = no row).</summary>
        private void SelectGridRow(long? id)
        {
            loadingGrid = true;
            try
            {
                dataGridView2.ClearSelection();
                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    if (id != null && Convert.ToInt64(row.Cells["ID"].Value) == id)
                    {
                        dataGridView2.CurrentCell = row.Cells["Description"];
                        break;
                    }
                }
            }
            finally
            {
                loadingGrid = false;
            }
        }

        //------------------------------------------------------------------------------------------
        // Backup / restore  (the "Database" button in the status bar at the bottom of the window)
        //------------------------------------------------------------------------------------------

        private ToolStripStatusLabel lastBackupLabel = new ToolStripStatusLabel();

        private void SetUpBackupMenu()
        {
            var menu = new ToolStripDropDownButton("Database") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            menu.DropDownItems.Add("Back Up Now...", null, (s, e) => BackUpDatabase());
            menu.DropDownItems.Add("Restore from Backup...", null, (s, e) => RestoreDatabase());
            menu.DropDownItems.Add(new ToolStripSeparator());
            menu.DropDownItems.Add("Open Data Folder", null, (s, e) =>
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Database.Folder) { UseShellExecute = true }));

            statusStrip1.Items.Add(menu);
            statusStrip1.Items.Add(lastBackupLabel);
            UpdateLastBackupLabel();
        }

        private void UpdateLastBackupLabel()
        {
            DateTime? last = DatabaseBackup.LastBackup();
            if (last == null)
            {
                lastBackupLabel.Text = "Not backed up yet";
                lastBackupLabel.ForeColor = Color.Firebrick;
                return;
            }
            int days = (DateTime.Today - last.Value.Date).Days;
            lastBackupLabel.Text = "Last backup: " + (days == 0 ? "today" : days == 1 ? "yesterday" : $"{days} days ago");
            lastBackupLabel.ForeColor = days > 30 ? Color.Firebrick : SystemColors.ControlText;
        }

        private static bool IsTheLiveDatabase(string path) =>
            string.Equals(Path.GetFullPath(path), Path.GetFullPath(Database.FilePath), StringComparison.OrdinalIgnoreCase);

        private void BackUpDatabase()
        {
            // So unsaved changes are included in the backup.
            if (!ConfirmLeaveResidence() || !ConfirmLeaveItem(out _)) return;

            using var dlg = new SaveFileDialog
            {
                Title = "Save a backup of all your Home Inventory data",
                Filter = "Home Inventory backup|*.db",
                FileName = $"Home Inventory Backup {DateTime.Today:yyyy-MM-dd}.db",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            if (IsTheLiveDatabase(dlg.FileName))
            {
                MessageBox.Show("That's the app's own data file. Please pick a different place, such as a USB stick or cloud folder.",
                    "Back Up", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Cursor = Cursors.WaitCursor;
            try
            {
                DatabaseBackup.BackupTo(dlg.FileName);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            UpdateLastBackupLabel();
            MessageBox.Show("Backup saved to:\n\n" + dlg.FileName +
                "\n\nTip: keep a copy somewhere other than this computer (USB stick, OneDrive, etc.).",
                "Back Up", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RestoreDatabase()
        {
            if (!ConfirmLeaveResidence() || !ConfirmLeaveItem(out _)) return;

            using var dlg = new OpenFileDialog
            {
                Title = "Pick the backup to restore",
                Filter = "Home Inventory backup|*.db|All files|*.*",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            if (IsTheLiveDatabase(dlg.FileName)) return;    // restoring the live file onto itself does nothing useful

            string? problem = DatabaseBackup.CheckBackupFile(dlg.FileName);
            if (problem != null)
            {
                MessageBox.Show(problem, "Restore", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var made = File.GetLastWriteTime(dlg.FileName);
            if (MessageBox.Show($"Replace ALL your current data with this backup from {made:f}?\n\n" +
                    "A safety copy of your current data will be saved first, in case you change your mind.",
                    "Restore", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            string safetyCopy;
            Cursor = Cursors.WaitCursor;
            try
            {
                safetyCopy = DatabaseBackup.RestoreFrom(dlg.FileName);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            ReloadEverything();      // show the restored data everywhere

            MessageBox.Show("Restore finished.\n\nYour previous data was saved here, just in case:\n" + safetyCopy,
                "Restore", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Makes the inventory report for the items currently listed (respects the filter on
        /// the left), saves it as a web page, and opens it in the browser for printing.
        /// </summary>
        private void MakeReport()
        {
            if (!ConfirmLeaveItem(out _)) return;      // so the report includes what's on screen

            string groupBy = comboBox1.Text == "Location" ? "Location" : "Category";
            string? filterValue = listBox1.SelectedIndex > 0 ? listBox1.SelectedItem?.ToString() : null;

            var include = MessageBox.Show("Include a photo of each item in the report?\n\n" +
                    "(Photos make the file bigger but are useful for insurance claims.)",
                    "Inventory Report", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (include == DialogResult.Cancel) return;

            using var dlg = new SaveFileDialog
            {
                Title = "Save the inventory report",
                Filter = "Web page (opens in your browser)|*.html",
                FileName = $"Home Inventory Report - {string.Concat((PickedProperty?.Name ?? "Home").Split(Path.GetInvalidFileNameChars()))} {DateTime.Today:yyyy-MM-dd}.html",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            Cursor = Cursors.WaitCursor;
            try
            {
                string html = InventoryReport.Build(currentResidenceId, groupBy, filterValue, include == DialogResult.Yes);
                File.WriteAllText(dlg.FileName, html, System.Text.Encoding.UTF8);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
        }

        private void FilterChanged()
        {
            if (loadingFilter) return;
            if (!ConfirmLeaveItem(out _))
            {
                loadingFilter = true;                       // put the old filter back
                listBox1.SelectedIndex = lastFilterIndex;
                loadingFilter = false;
                return;
            }
            lastFilterIndex = listBox1.SelectedIndex;
            LoadInventoryGrid();
        }

        /// <summary>
        /// Fills the item list. If selectId is given, that item is highlighted;
        /// otherwise the first item is shown.
        /// </summary>
        private void LoadInventoryGrid(long? selectId = null)
        {
            // Filter by whatever is picked in the left-hand list ("(All)" = no filter).
            string filterColumn = comboBox1.Text == "Location" ? "Location" : "Category";
            string? filterValue = listBox1.SelectedIndex > 0 ? listBox1.SelectedItem?.ToString() : null;

            string sql = "SELECT ID, Description, Category, Location FROM Inventory WHERE ResidenceID = @res";
            if (filterValue != null) sql += $" AND {filterColumn} = @filter";
            sql += " ORDER BY Description COLLATE NOCASE";

            var dt = new DataTable();
            using (var conn = Database.Open())
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@res", currentResidenceId);
                if (filterValue != null) cmd.Parameters.AddWithValue("@filter", filterValue);
                using var da = new SQLiteDataAdapter(cmd);
                da.Fill(dt);
            }

            DataGridViewRow? rowToShow = null;
            loadingGrid = true;
            try
            {
                dataGridView2.DataSource = dt;
                dataGridView2.Columns["ID"].Visible = false;
                dataGridView2.Columns["Description"].Width = 160;
                dataGridView2.Columns["Category"].Width = 90;
                dataGridView2.Columns["Location"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                foreach (DataGridViewRow row in dataGridView2.Rows)
                {
                    if (selectId != null && Convert.ToInt64(row.Cells["ID"].Value) == selectId)
                    {
                        rowToShow = row;
                        break;
                    }
                }
                if (rowToShow == null && selectId == null && dataGridView2.Rows.Count > 0)
                    rowToShow = dataGridView2.Rows[0];

                dataGridView2.ClearSelection();
                if (rowToShow != null)
                    dataGridView2.CurrentCell = rowToShow.Cells["Description"];
            }
            finally
            {
                loadingGrid = false;
            }

            if (rowToShow != null)
            {
                long showId = Convert.ToInt64(rowToShow.Cells["ID"].Value);
                // Don't reload the item being edited - that would wipe out unsaved changes.
                if (!(showId == currentItemId && IsItemChanged()))
                    ShowItem(showId);
            }
            else if (selectId == null)
                NewItem();        // nothing in the list: show empty boxes ready for a new item
        }

        private void GridSelectionChanged()
        {
            if (loadingGrid || dataGridView2.CurrentRow == null) return;
            long clickedId = Convert.ToInt64(dataGridView2.CurrentRow.Cells["ID"].Value);
            if (clickedId == currentItemId) return;

            if (!ConfirmLeaveItem(out bool saved))
            {
                SelectGridRow(currentItemId);     // Cancel: go back to the item being edited
                return;
            }
            if (saved)
                LoadInventoryGrid(clickedId);     // the save refreshed the list, so pick the row again
            else
                ShowItem(clickedId);
        }

        private void ShowItem(long id)
        {
            var item = InventoryItem.Load(id);
            if (item == null) return;
            currentItemId = id;
            itemDetails.ShowItem(item);
            warrantyDetails.ShowItem(item);
            repairHistory.ShowItem(id);
            attachments.ShowItem(id);
            itemNotesBox.Text = item.AdditionalNotes;
            LoadPhotos(id);
            MarkItemSaved();
        }

        private void NewItem()
        {
            currentItemId = null;
            loadingGrid = true;
            dataGridView2.ClearSelection();
            loadingGrid = false;
            itemNotesBox.Clear();
            warrantyDetails.Clear();
            repairHistory.ShowItem(null);
            attachments.ShowItem(null);
            LoadPhotos(null);
            tabControl3.SelectedTab = tabPage8;
            itemDetails.Clear();
            MarkItemSaved();        // empty boxes don't count as a change
        }

        /// <summary>Saves the item on screen. Returns false if something wasn't filled in right.</summary>
        private bool SaveItem()
        {
            var item = new InventoryItem { ID = currentItemId, ResidenceID = currentResidenceId };
            if (!itemDetails.CopyTo(item)) return false;
            warrantyDetails.CopyTo(item);
            item.AdditionalNotes = itemNotesBox.Text;
            item.Save();

            currentItemId = item.ID;
            MarkItemSaved();
            itemDetails.LoadLists();                     // a new category/location may have been added
            LoadFilterList();
            LoadInventoryGrid(item.ID);
            return true;
        }

        /// <summary>Moves the item on screen to a different property.</summary>
        private void MoveItemToProperty()
        {
            if (currentItemId == null && !IsItemChanged())
            {
                MessageBox.Show("Pick an item in the list first.", "Move to Property",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var others = Residences.All().Where(p => p.ID != currentResidenceId).ToList();
            if (others.Count == 0)
            {
                MessageBox.Show("You only have one property. Use Add Property... at the top to add another first.",
                    "Move to Property", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Save any changes (or a brand-new item) first, so what moves is what's on screen.
            if (currentItemId == null || IsItemChanged())
            {
                if (!SaveItem()) return;
            }
            long itemId = currentItemId!.Value;
            string name = itemDetails.DescriptionText;

            var target = InputBox.Choose(this, "Move to Property",
                $"Move \"{name}\" to which property?", others, nameof(Residences.Property.Name));
            if (target == null) return;

            InventoryItem.MoveToProperty(itemId, target.ID);

            if (MessageBox.Show($"\"{name}\" was moved to {target.Name}, with its photos, repairs and files.\n\n" +
                    $"Go to {target.Name} now?", "Move to Property",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes
                && ConfirmLeaveResidence())
            {
                // Switch the whole window to the other property and show the moved item there.
                RefreshPropertyList(target.ID);
                GetResidenceInfo();
                currentItemId = null;
                LoadInventoryGrid(itemId);
                if (currentItemId != itemId) ShowItem(itemId);   // e.g. the filter on the left hides it
            }
            else
            {
                currentItemId = null;
                LoadInventoryGrid();        // it's gone from this property's list
            }
        }

        private void DeleteItem()
        {
            if (currentItemId == null)
            {
                MessageBox.Show("Pick an item in the list first.", "Delete Item",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var item = InventoryItem.Load(currentItemId.Value);
            string name = item?.Description ?? "this item";
            if (MessageBox.Show($"Are you sure you want to delete \"{name}\"?\n\nThis can't be undone.",
                    "Delete Item", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            InventoryItem.Delete(currentItemId.Value);
            currentItemId = null;
            LoadInventoryGrid();
        }

        /// <summary>Fills the left-hand list with "(All)" plus every category (or location).</summary>
        private void LoadFilterList()
        {
            bool byLocation = comboBox1.Text == "Location";
            string sql = byLocation
                ? "SELECT Location FROM Locations ORDER BY Location COLLATE NOCASE"
                : "SELECT Category FROM Categories ORDER BY Category COLLATE NOCASE";

            string? previous = listBox1.SelectedItem?.ToString();
            loadingFilter = true;
            try
            {
                listBox1.Items.Clear();
                listBox1.Items.Add("(All)");
                using var conn = Database.Open();
                using var cmd = new SQLiteCommand(sql, conn);
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                    listBox1.Items.Add(dr.GetString(0));

                int index = previous == null ? 0 : listBox1.Items.IndexOf(previous);
                listBox1.SelectedIndex = index < 0 ? 0 : index;
                lastFilterIndex = listBox1.SelectedIndex;
            }
            finally
            {
                loadingFilter = false;
            }
        }

        private void StrtAddrBox_MouseEnter(object sender, EventArgs e)
        {
            StrtAddrBox.BackColor = Color.LightYellow;
        }

        private void StrtAddrBox_MouseLeave(object sender, EventArgs e)
        {
            StrtAddrBox.BackColor = Color.White;
        }

        private void CityBox_MouseEnter(object sender, EventArgs e)
        {
            CityBox.BackColor = Color.LightYellow;
        }

        private void CityBox_MouseLeave(object sender, EventArgs e)
        {
            CityBox.BackColor = Color.White;
        }

        private void StateBox_MouseEnter(object sender, EventArgs e)
        {
            StateBox.BackColor = Color.LightYellow;
        }

        private void StateBox_MouseLeave(object sender, EventArgs e)
        {
            StateBox.BackColor = Color.White;
        }

        private void ZipBox_MouseEnter(object sender, EventArgs e)
        {
            ZipBox.BackColor = Color.LightYellow;
        }

        private void ZipBox_MouseLeave(object sender, EventArgs e)
        {
            ZipBox.BackColor = Color.White;
        }

        private void AptNoBox_MouseEnter(object sender, EventArgs e)
        {
            AptNoBox.BackColor = Color.LightYellow;
        }

        private void AptNoBox_MouseLeave(object sender, EventArgs e)
        {
            AptNoBox.BackColor = Color.White;
        }

        private void PhoneNumBox_MouseEnter(object sender, EventArgs e)
        {
            PhoneNumBox.BackColor = Color.LightYellow;
        }

        private void PhoneNumBox_MouseLeave(object sender, EventArgs e)
        {
            PhoneNumBox.BackColor = Color.White;
        }

        private void yrbltBox_MouseEnter(object sender, EventArgs e)
        {
            yrbltBox.BackColor = Color.LightYellow;
        }

        private void yrbltBox_MouseLeave(object sender, EventArgs e)
        {
            yrbltBox.BackColor = Color.White;
        }

        private void IntAreaBox_MouseEnter(object sender, EventArgs e)
        {
            IntAreaBox.BackColor = Color.LightYellow;
        }

        private void IntAreaBox_MouseLeave(object sender, EventArgs e)
        {
            IntAreaBox.BackColor = Color.White;
        }

        private void LotAreaBox_MouseEnter(object sender, EventArgs e)
        {
            LotAreaBox.BackColor = Color.LightYellow;
        }

        private void LotAreaBox_MouseLeave(object sender, EventArgs e)
        {
            LotAreaBox.BackColor = Color.White;
        }

        private void BedRmBox_MouseEnter(object sender, EventArgs e)
        {
            BedRmBox.BackColor = Color.LightYellow;
        }

        private void BedRmBox_MouseLeave(object sender, EventArgs e)
        {
            BedRmBox.BackColor = Color.White;
        }

        private void BathRmBox_MouseEnter(object sender, EventArgs e)
        {
            BathRmBox.BackColor = Color.LightYellow;
        }

        private void BathRmBox_MouseLeave(object sender, EventArgs e)
        {
            BathRmBox.BackColor = Color.White;
        }

        private void GarageBox_MouseEnter(object sender, EventArgs e)
        {
            GarageBox.BackColor = Color.LightYellow;
        }

        private void GarageBox_MouseLeave(object sender, EventArgs e)
        {
            GarageBox.BackColor = Color.White;
        }

        private void NotesBox_MouseEnter(object sender, EventArgs e)
        {
            NotesBox.BackColor = Color.LightYellow;
        }

        private void NotesBox_MouseLeave(object sender, EventArgs e)
        {
            NotesBox.BackColor = Color.White;
        }

        private void MortgageBox_MouseEnter(object sender, EventArgs e)
        {
            MortgageBox.BackColor = Color.LightYellow;
        }

        private void MortgageBox_MouseLeave(object sender, EventArgs e)
        {
            MortgageBox.BackColor = Color.White;
        }

        private void InsuranceBox_MouseEnter(object sender, EventArgs e)
        {
            InsuranceBox.BackColor = Color.LightYellow;
        }

        private void InsuranceBox_MouseLeave(object sender, EventArgs e)
        {
            InsuranceBox.BackColor = Color.White;
        }

        private void WarrantyBox_MouseEnter(object sender, EventArgs e)
        {
            WarrantyBox.BackColor = Color.LightYellow;
        }

        private void WarrantyBox_MouseLeave(object sender, EventArgs e)
        {
            WarrantyBox.BackColor = Color.White;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            EditBtn.Text = comboBox1.Text == "Location" ? "Edit Locations..." : "Edit Categories...";
            LoadFilterList();
            LoadInventoryGrid(currentItemId);
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            // Renaming/deleting can change the item on screen, so deal with unsaved changes first.
            if (!ConfirmLeaveItem(out _)) return;

            // One editor for both lists. (The older Form3 categories window is still in the
            // project but no longer used - its Edit button never worked.)
            using var editor = EditBtn.Text == "Edit Locations..."
                ? ListEditorForm.ForLocations()
                : ListEditorForm.ForCategories();
            editor.ShowDialog(this);
            ShowAllCategories();
        }


        private void ShowAllCategories()
        {
            // Refresh everything that shows categories/locations after the editor window closes.
            itemDetails.LoadLists();
            LoadFilterList();
            lastFilterIndex = listBox1.SelectedIndex;
            LoadInventoryGrid(currentItemId);
        }

        private void Image1_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image == null) return;

            // Show the photo big, without stretching it out of shape.
            using LargeImage img = new LargeImage();
            img.pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            img.pictureBox1.Image = pictureBox1.Image;
            var screen = Screen.FromControl(this).WorkingArea;
            img.ClientSize = new Size(screen.Width * 3 / 4, screen.Height * 3 / 4);
            img.StartPosition = FormStartPosition.CenterScreen;
            img.ShowDialog(this);
            img.pictureBox1.Image = null;    // the photo still belongs to this form
        }

        //**********************************************************************************************************
        // ITEM PHOTOS  (the picture panel on the Inventory tab)
        //**********************************************************************************************************

        private List<long> photoIds = new List<long>();   // photos of the item being shown
        private int photoIndex = -1;                       // which one is on screen (-1 = none)

        private void AddBtn_Click(object sender, EventArgs e)
        {
            // A photo needs an item to belong to, so save a new item first.
            if (currentItemId == null)
            {
                SaveItem();
                if (currentItemId == null) return;   // couldn't save (e.g. no description yet)
            }

            OFD.Title = "Pick photos of this item (you can pick several)";
            OFD.Filter = ItemPhotos.FileFilter;
            OFD.Multiselect = true;
            OFD.FileName = "";
            if (OFD.ShowDialog(this) != DialogResult.OK) return;   // user pressed Cancel

            long lastAdded = -1;
            var failed = new List<string>();
            Cursor = Cursors.WaitCursor;
            try
            {
                foreach (string file in OFD.FileNames)
                {
                    try
                    {
                        lastAdded = ItemPhotos.Add(currentItemId.Value, file);
                    }
                    catch (Exception)   // not a picture, or can't be read: skip it and carry on
                    {
                        failed.Add(Path.GetFileName(file));   // not a picture, or can't be read
                    }
                }
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            LoadPhotos(currentItemId.Value, lastAdded);
            if (failed.Count > 0)
                MessageBox.Show("These files couldn't be added because they aren't pictures:\n\n" +
                    string.Join("\n", failed), "Add Photos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeletePhoto()
        {
            if (photoIndex < 0) return;
            if (MessageBox.Show("Delete this photo?\n\nThis can't be undone.", "Delete Photo",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            ItemPhotos.Delete(photoIds[photoIndex]);
            photoIds.RemoveAt(photoIndex);
            ShowPhoto(Math.Min(photoIndex, photoIds.Count - 1));
        }

        /// <summary>Loads the photo list for an item and shows one (the first, or showPhotoId).</summary>
        private void LoadPhotos(long? itemId, long showPhotoId = -1)
        {
            photoIds = itemId == null ? new List<long>() : ItemPhotos.GetPhotoIds(itemId.Value);
            int index = photoIds.IndexOf(showPhotoId);
            ShowPhoto(index >= 0 ? index : (photoIds.Count > 0 ? 0 : -1));
        }

        private void ShowPhoto(int index)
        {
            var old = pictureBox1.Image;
            pictureBox1.Image = null;
            old?.Dispose();                  // free the memory used by the previous photo

            photoIndex = index;
            if (index >= 0)
                pictureBox1.Image = ItemPhotos.Load(photoIds[index]);

            toolStripTextBox1.Text = photoIds.Count == 0 ? "No photos" : $"{index + 1} of {photoIds.Count}";
            toolStripMenuItem2.Enabled = index >= 0;                       // Delete
            toolStripMenuItem3.Enabled = index > 0;                        // <
            toolStripMenuItem4.Enabled = index >= 0 && index < photoIds.Count - 1;   // >
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string itemname = e.RowIndex.ToString();
            imageid = e.RowIndex;
        }
    }
}
