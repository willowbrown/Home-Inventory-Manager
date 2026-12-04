using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Home_Inventory_Manager
{
    /// <summary>
    /// The main window, laid out like the Windows app: the property picker at the top, a Residence tab and an
    /// Inventory tab, and the Database menu (backups) at the bottom. This file has the frame, properties and
    /// backups; MainWindow.Residence.cs and MainWindow.Inventory.cs have the two tabs.
    /// </summary>
    internal sealed partial class MainWindow : Window
    {
        private long _residenceId;
        private List<Residences.Property> _properties = [];
        private readonly ComboBox _propertyPicker = new() { Width = 300, Background = Brushes.White };
        private bool _loadingProperties;
        private readonly TabControl _mainTabs = new() { Padding = new Thickness(0) };
        private readonly TextBlock _lastBackup = new() { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0) };
        private bool _closingConfirmed;

        public MainWindow()
        {
            Title = "Home Inventory Manager";
            Width = 1240;
            Height = 860;
            MinWidth = 1000;
            MinHeight = 680;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            try { Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://HomeInventoryManager/Assets/AppIcon.png"))); } catch { }

            var root = new DockPanel { Background = Ui.Page };
            var header = BuildHeader();
            var status = BuildStatusBar();
            DockPanel.SetDock(header, Dock.Top);
            DockPanel.SetDock(status, Dock.Bottom);
            root.Children.Add(header);
            root.Children.Add(status);

            _mainTabs.Items.Add(new TabItem { Header = "Residence", Content = BuildResidenceTab() });
            _mainTabs.Items.Add(new TabItem { Header = "Inventory", Content = BuildInventoryTab() });
            _mainTabs.Margin = new Thickness(12, 6, 12, 0);
            root.Children.Add(_mainTabs);
            Content = root;

            Opened += async (_, _) => await StartAsync();
            Closing += OnClosing;
            KeyDown += async (_, e) =>
            {
                // Cmd+S (or Ctrl+S) saves whichever part of the app you're in.
                if (e.Key == Key.S && (e.KeyModifiers.HasFlag(KeyModifiers.Meta) || e.KeyModifiers.HasFlag(KeyModifiers.Control)))
                {
                    e.Handled = true;
                    if (_mainTabs.SelectedIndex == 0) await SaveResidenceAsync();
                    else await SaveItemAsync();
                }
            };
        }

        private Control BuildHeader()
        {
            var logo = new Image { Width = 36, Height = 36, Margin = new Thickness(0, 0, 10, 0) };
            try { logo.Source = new Bitmap(AssetLoader.Open(new Uri("avares://HomeInventoryManager/Assets/AppIcon.png"))); } catch { }
            var name = new TextBlock { Text = "Home Inventory Manager", FontSize = 21, FontWeight = FontWeight.Bold, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center };
            var label = new TextBlock { Text = "Property:", Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(36, 0, 8, 0) };
            var add = HeaderButton("Add Property...");
            var rename = HeaderButton("Rename...");
            var delete = HeaderButton("Delete Property...");
            add.Click += async (_, _) => await AddPropertyAsync();
            rename.Click += async (_, _) => await RenamePropertyAsync();
            delete.Click += async (_, _) => await DeletePropertyAsync();
            _propertyPicker.SelectionChanged += async (_, _) => await PropertyPickedAsync();

            var row = Ui.Row(6, logo, name, label, _propertyPicker, new Border { Width = 8 }, add, rename, delete);
            return new Border { Background = Ui.Header, Padding = new Thickness(16, 10), Child = row };
        }

        private static Button HeaderButton(string text)
        {
            var b = Dialogs.Btn(text);
            b.Background = Brushes.White;
            b.Foreground = Ui.Accent;
            return b;
        }

        private Control BuildStatusBar()
        {
            var menu = new MenuFlyout();
            menu.Items.Add(MenuItem("Back Up Now...", async () => await BackUpAsync()));
            menu.Items.Add(MenuItem("Restore from Backup...", async () => await RestoreAsync()));
            menu.Items.Add(new Separator());
            menu.Items.Add(MenuItem("Start a New, Empty Inventory...", async () => await NewFileAsync()));
            menu.Items.Add(new Separator());
            menu.Items.Add(MenuItem(OperatingSystem.IsMacOS() ? "Show Data Folder in Finder" : "Open Data Folder", () =>
            {
                Process.Start(new ProcessStartInfo(Database.Folder) { UseShellExecute = true });
                return Task.CompletedTask;
            }));
            var button = new Button { Content = "Database ▾", Flyout = menu, Padding = new Thickness(10, 3) };
            var bar = Ui.Row(0, button, _lastBackup);
            return new Border { Background = Brushes.White, BorderBrush = Ui.Line, BorderThickness = new Thickness(0, 1, 0, 0), Padding = new Thickness(10, 4), Child = bar, Margin = new Thickness(0, 8, 0, 0) };
        }

        private static MenuItem MenuItem(string header, Func<Task> action)
        {
            var item = new MenuItem { Header = header };
            item.Click += async (_, _) => await action();
            return item;
        }

        // ---------- Start-up and closing ----------

        private async Task StartAsync()
        {
            try
            {
                Database.EnsureCreated();
                RefreshPropertyList(Residences.LastUsed());
                LoadResidence();
                LoadInventoryLists();
                LoadGrid();
                UpdateLastBackup();
            }
            catch (Exception ex)
            {
                await Dialogs.Message(this, "Home Inventory Manager", "Your inventory couldn't be opened:\n\n" + ex.Message);
                _closingConfirmed = true;
                Close();
            }
        }

        private async void OnClosing(object? sender, WindowClosingEventArgs e)
        {
            if (_closingConfirmed || (!IsResidenceChanged() && !IsItemChanged())) return;
            e.Cancel = true;
            if (await ConfirmLeaveResidenceAsync() && (await ConfirmLeaveItemAsync()).Ok)
            {
                _closingConfirmed = true;
                Close();
            }
        }

        /// <summary>Asks about unsaved changes on both tabs. False if the user wants to stay.</summary>
        private async Task<bool> ConfirmLeaveAllAsync() => await ConfirmLeaveResidenceAsync() && (await ConfirmLeaveItemAsync()).Ok;

        // ---------- Properties (homes) ----------

        private Residences.Property? PickedProperty => _propertyPicker.SelectedIndex >= 0 && _propertyPicker.SelectedIndex < _properties.Count ? _properties[_propertyPicker.SelectedIndex] : null;

        private void RefreshPropertyList(long? select)
        {
            _loadingProperties = true;
            _properties = Residences.All();
            _propertyPicker.ItemsSource = _properties.Select(p => p.Name).ToList();
            int index = select == null ? -1 : _properties.FindIndex(p => p.ID == select);
            _propertyPicker.SelectedIndex = index >= 0 ? index : 0;
            _loadingProperties = false;
            _residenceId = PickedProperty?.ID ?? 0;
            Residences.SetLastUsed(_residenceId);
        }

        private async Task PropertyPickedAsync()
        {
            if (_loadingProperties || PickedProperty == null || PickedProperty.ID == _residenceId) return;
            long picked = PickedProperty.ID;
            if (!await ConfirmLeaveAllAsync())
            {
                RefreshPropertyList(_residenceId);    // stay on the property being edited
                return;
            }
            _residenceId = picked;
            Residences.SetLastUsed(picked);
            ShowCurrentProperty();
        }

        private void ShowCurrentProperty()
        {
            _currentItemId = null;
            LoadResidence();
            LoadGrid();
        }

        private async Task AddPropertyAsync()
        {
            if (!await ConfirmLeaveAllAsync()) return;
            string? name = await Dialogs.Ask(this, "Add Property", "Name of the new property (for example \"Lake Cabin\"):", "");
            if (name == null) return;
            if (Residences.NameExists(name)) { await Dialogs.Message(this, "Add Property", $"There's already a property called \"{name}\"."); return; }
            long id = Residences.Add(name);
            RefreshPropertyList(id);
            ShowCurrentProperty();
            _mainTabs.SelectedIndex = 0;
        }

        private async Task RenamePropertyAsync()
        {
            var p = PickedProperty;
            if (p == null) return;
            string? name = await Dialogs.Ask(this, "Rename Property", $"New name for \"{p.Name}\":", p.Name);
            if (name == null || name == p.Name) return;
            if (Residences.NameExists(name, p.ID)) { await Dialogs.Message(this, "Rename Property", $"There's already a property called \"{name}\"."); return; }
            Residences.Rename(p.ID, name);
            RefreshPropertyList(p.ID);
        }

        private async Task DeletePropertyAsync()
        {
            var p = PickedProperty;
            if (p == null) return;
            if (_properties.Count == 1)
            {
                await Dialogs.Message(this, "Delete Property",
                    "This is your only property, so it can't be deleted.\n\nTo clear everything and start again, use Database ▾ > Start a New, Empty Inventory.");
                return;
            }
            var (items, appraisals) = Residences.Counts(p.ID);
            if (!await Dialogs.Confirm(this, "Delete Property",
                    $"Delete \"{p.Name}\"?\n\nThis also deletes its {items} item(s), with their photos, repairs and attached files, " +
                    $"and its {appraisals} appraisal(s). This can't be undone (unless you have a backup).", "Delete", "Cancel"))
                return;
            Residences.Delete(p.ID);
            _residenceSnapshot = ResidenceSnapshot();   // its unsaved typing goes with it
            RefreshPropertyList(null);
            ShowCurrentProperty();
        }

        // ---------- Backups (Database menu) ----------

        private void UpdateLastBackup()
        {
            DateTime? last = DatabaseBackup.LastBackup();
            if (last == null)
            {
                _lastBackup.Text = "Not backed up yet";
                _lastBackup.Foreground = Ui.Warn;
                return;
            }
            int days = (DateTime.Today - last.Value.Date).Days;
            _lastBackup.Text = "Last backup: " + (days == 0 ? "today" : days == 1 ? "yesterday" : $"{days} days ago");
            _lastBackup.Foreground = days > 30 ? Ui.Warn : Ui.Soft;
        }

        private static bool IsTheLiveDatabase(string path) =>
            string.Equals(Path.GetFullPath(path), Path.GetFullPath(Database.FilePath), StringComparison.OrdinalIgnoreCase);

        private async Task BackUpAsync()
        {
            if (!await ConfirmLeaveAllAsync()) return;   // so unsaved changes are included
            string? path = await Dialogs.SaveFile(this, "Save a backup of all your Home Inventory data",
                $"Home Inventory Backup {DateTime.Today:yyyy-MM-dd}.db", "Home Inventory backup", "db");
            if (path == null) return;
            if (IsTheLiveDatabase(path))
            {
                await Dialogs.Message(this, "Back Up", "That's the app's own data file. Please pick a different place, such as a USB stick or cloud folder.");
                return;
            }
            DatabaseBackup.BackupTo(path);
            UpdateLastBackup();
            await Dialogs.Message(this, "Back Up", "Backup saved to:\n\n" + path +
                "\n\nTip: keep a copy somewhere other than this computer (USB stick, iCloud Drive, etc.).");
        }

        private async Task RestoreAsync()
        {
            if (!await ConfirmLeaveAllAsync()) return;
            var files = await Dialogs.OpenFiles(this, "Pick the backup to restore", false, "Home Inventory backup", ["*.db"]);
            if (files.Count == 0 || IsTheLiveDatabase(files[0])) return;
            string? problem = DatabaseBackup.CheckBackupFile(files[0]);
            if (problem != null) { await Dialogs.Message(this, "Restore", problem); return; }

            var made = File.GetLastWriteTime(files[0]);
            if (!await Dialogs.Confirm(this, "Restore",
                    $"Replace ALL your current data with this backup from {made:f}?\n\nA safety copy of your current data will be saved first, in case you change your mind.",
                    "Restore", "Cancel"))
                return;
            string safety = DatabaseBackup.RestoreFrom(files[0]);
            ReloadEverything();
            await Dialogs.Message(this, "Restore", "Restore finished.\n\nYour previous data was saved here, just in case:\n" + safety);
        }

        private async Task NewFileAsync()
        {
            if (!await Dialogs.Confirm(this, "Start a New Inventory",
                    "Start a new, empty inventory?\n\nThis clears EVERYTHING, for ALL properties: the residence details, appraisals, and all items " +
                    "with their photos, repairs and attached files.\n\n(To remove just one home, use Delete Property at the top instead.)\n\n" +
                    "A backup of your current data is saved first, so you can get it back later with Database ▾ > Restore from Backup.",
                    "Start New", "Cancel"))
                return;
            string backup = DatabaseBackup.StartFresh();
            Database.EnsureCreated();     // makes the first property again
            ReloadEverything();
            _mainTabs.SelectedIndex = 0;
            UpdateLastBackup();
            await Dialogs.Message(this, "Start a New Inventory", "You now have a new, empty inventory.\n\nYour previous data was backed up to:\n" + backup);
        }

        /// <summary>Loads every part of the window again (after Restore or a new inventory).</summary>
        private void ReloadEverything()
        {
            _currentItemId = null;
            RefreshPropertyList(_residenceId);
            LoadResidence();
            LoadInventoryLists();
            LoadGrid();
        }
    }
}
