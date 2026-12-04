using System.Data.SQLite;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace Home_Inventory_Manager
{
    /// <summary>
    /// The Inventory tab: the filter list on the left, the items in the middle, the item's photos on the right,
    /// and the item's details below (General, Maintenance/Repair History, Warranty/Insurance, File Attachments, Notes).
    /// </summary>
    internal sealed partial class MainWindow
    {
        private static readonly string[] Conditions = ["New", "Excellent", "Good", "Fair", "Poor", "Broken"];
        private static readonly string[] Statuses = ["In use", "In storage", "Loaned out", "Sold", "Donated", "Lost/Stolen", "Thrown away"];

        private long? _currentItemId;
        private string _itemSnapshot = "";
        private bool _loadingGrid, _loadingFilter;
        private int _lastFilterIndex;

        // Left: filter
        private readonly ComboBox _filterBy = Ui.Combo(["Category", "Location"], editable: false);
        private readonly Button _editList = Dialogs.Btn("Edit Categories...");
        private readonly ListBox _filterList = new();

        // Middle: items
        private readonly DataGrid _items = new() { IsReadOnly = true, SelectionMode = DataGridSelectionMode.Single, HeadersVisibility = DataGridHeadersVisibility.Column, CanUserReorderColumns = false };
        private sealed record ItemRow(long Id, string Description, string Category, string Location);

        // Right: photos
        private readonly Image _photo = new() { Stretch = Stretch.Uniform, Cursor = new Cursor(StandardCursorType.Hand) };
        private readonly TextBlock _photoLabel = new() { VerticalAlignment = VerticalAlignment.Center, Foreground = Ui.Soft, Margin = new Thickness(6, 0) };
        private readonly Button _photoDelete = Dialogs.Btn("Delete"), _photoPrev = new() { Content = "◀" }, _photoNext = new() { Content = "▶" };
        private List<long> _photoIds = [];
        private int _photoIndex = -1;
        private Bitmap? _photoBitmap;

        // General tab
        private readonly TextBox _description = Ui.Box(), _brand = Ui.Box(), _model = Ui.Box(), _serial = Ui.Box(), _purchasedAt = Ui.Box();
        private readonly ComboBox _category = Ui.Combo([]), _location = Ui.Combo([]), _condition = Ui.Combo(Conditions), _status = Ui.Combo(Statuses);
        private readonly CalendarDatePicker _purchaseDate = Ui.Date();
        private readonly TextBox _price = Ui.Box(160), _value = Ui.Box(160), _replacement = Ui.Box(160);
        // Warranty/Insurance tab
        private readonly CalendarDatePicker _warrantyExpires = Ui.Date();
        private readonly TextBox _warrantyPhone = Ui.Box(220), _mfrPhone = Ui.Box(220), _website = Ui.Box(), _warrantyInfo = Ui.Multi(160);
        // Notes tab
        private readonly TextBox _itemNotes = Ui.Multi(240);
        // Repairs tab
        private readonly DataGrid _repairs = new() { IsReadOnly = true, SelectionMode = DataGridSelectionMode.Single, HeadersVisibility = DataGridHeadersVisibility.Column, Height = 210 };
        private sealed record RepairRow(RepairRecord Record, string Problem, string Repaired, string What, string Work, string Cost);
        // File Attachments tab
        private readonly DataGrid _files = new() { IsReadOnly = true, SelectionMode = DataGridSelectionMode.Single, HeadersVisibility = DataGridHeadersVisibility.Column, Height = 210 };
        private sealed record FileRow(long Id, string Name, string Type, string Size, string Added);

        private readonly TabControl _itemTabs = new();

        private Control BuildInventoryTab()
        {
            // ----- left: Filter by -----
            _filterBy.SelectedIndex = 0;
            _filterBy.HorizontalAlignment = HorizontalAlignment.Stretch;
            _filterBy.SelectionChanged += (_, _) =>
            {
                _editList.Content = FilterByLocation ? "Edit Locations..." : "Edit Categories...";
                LoadFilterList();
                LoadGrid(_currentItemId);
            };
            _editList.HorizontalAlignment = HorizontalAlignment.Stretch;
            _editList.Click += async (_, _) => await EditListAsync();
            _filterList.SelectionChanged += async (_, _) => await FilterChangedAsync();
            var left = new DockPanel { Width = 210, Margin = new Thickness(0, 0, 12, 0) };
            var leftTop = new StackPanel { Spacing = 6, Margin = new Thickness(0, 0, 0, 8) };
            leftTop.Children.Add(new TextBlock { Text = "Filter by:", FontWeight = FontWeight.SemiBold });
            leftTop.Children.Add(_filterBy);
            leftTop.Children.Add(_editList);
            DockPanel.SetDock(leftTop, Dock.Top);
            left.Children.Add(leftTop);
            left.Children.Add(new Border { Background = Ui.Panel, BorderBrush = Ui.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6), Child = _filterList });

            // ----- middle: items -----
            _items.Columns.Add(new DataGridTextColumn { Header = "Description", Binding = new Binding(nameof(ItemRow.Description)), Width = new DataGridLength(2, DataGridLengthUnitType.Star) });
            _items.Columns.Add(new DataGridTextColumn { Header = "Category", Binding = new Binding(nameof(ItemRow.Category)), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            _items.Columns.Add(new DataGridTextColumn { Header = "Location", Binding = new Binding(nameof(ItemRow.Location)), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            _items.SelectionChanged += async (_, _) => await GridSelectionChangedAsync();
            var itemsBox = new Border { Background = Ui.Panel, BorderBrush = Ui.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6), Child = _items };

            // ----- right: photos -----
            var addPhoto = Dialogs.Btn("Add Photos...");
            addPhoto.Click += async (_, _) => await AddPhotosAsync();
            _photoDelete.Click += async (_, _) => await DeletePhotoAsync();
            _photoPrev.Click += (_, _) => ShowPhoto(_photoIndex - 1);
            _photoNext.Click += (_, _) => ShowPhoto(_photoIndex + 1);
            _photo.PointerPressed += (_, _) =>
            {
                if (_photoBitmap != null) new PhotoWindow(_photoBitmap, _description.Text ?? "Photo").Show(this);
            };
            var photoBar = new DockPanel { Margin = new Thickness(0, 8, 0, 0) };
            var browse = Ui.Row(2, _photoPrev, _photoLabel, _photoNext);
            DockPanel.SetDock(browse, Dock.Right);
            photoBar.Children.Add(browse);
            photoBar.Children.Add(Ui.Row(6, addPhoto, _photoDelete));
            var photoPanel = new DockPanel();
            DockPanel.SetDock(photoBar, Dock.Bottom);
            photoPanel.Children.Add(photoBar);
            photoPanel.Children.Add(new Border { Background = Brushes.White, BorderBrush = Ui.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6), Padding = new Thickness(6), Child = _photo });

            var top = new Grid { ColumnDefinitions = new ColumnDefinitions("*,420"), Height = 290 };
            photoPanel.Margin = new Thickness(12, 0, 0, 0);
            Grid.SetColumn(photoPanel, 1);
            top.Children.Add(itemsBox);
            top.Children.Add(photoPanel);

            // ----- bottom: the item's toolbar and tabs -----
            var newItem = Dialogs.Btn("New Item");
            var save = Dialogs.Btn("Save", accent: true);
            var delete = Dialogs.Btn("Delete");
            var move = Dialogs.Btn("Move to Property...");
            var report = Dialogs.Btn("Inventory Report...");
            newItem.Click += async (_, _) => { if ((await ConfirmLeaveItemAsync()).Ok) NewItem(); };
            save.Click += async (_, _) => await SaveItemAsync();
            delete.Click += async (_, _) => await DeleteItemAsync();
            move.Click += async (_, _) => await MoveItemAsync();
            report.Click += async (_, _) => await ReportAsync();
            var toolbar = new DockPanel { Margin = new Thickness(0, 12, 0, 6) };
            DockPanel.SetDock(report, Dock.Right);
            toolbar.Children.Add(report);
            toolbar.Children.Add(Ui.Row(8, newItem, save, delete, move));

            _category.PlaceholderText = "Pick or type a new one";
            _location.PlaceholderText = "Pick or type a new one";
            var generalLeft = Ui.Form(110, ("Description:", _description), ("Category:", _category), ("Location:", _location),
                ("Brand:", _brand), ("Model:", _model), ("Serial no.:", _serial), ("Condition:", _condition));
            var generalRight = Ui.Form(140, ("Status:", _status), ("Purchased at:", _purchasedAt), ("Purchase date:", _purchaseDate),
                ("Purchase price:", _price), ("Current value:", _value), ("Replacement value:", _replacement));
            var general = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*") };
            generalRight.Margin = new Thickness(24, 0, 0, 0);
            Grid.SetColumn(generalRight, 1);
            general.Children.Add(generalLeft);
            general.Children.Add(generalRight);

            var openSite = Dialogs.Btn("Open");
            openSite.Click += async (_, _) => await OpenWebsiteAsync();
            var websiteRow = new DockPanel();
            DockPanel.SetDock(openSite, Dock.Right);
            openSite.Margin = new Thickness(8, 0, 0, 0);
            websiteRow.Children.Add(openSite);
            websiteRow.Children.Add(_website);
            _website.Watermark = "https://";
            var warranty = Ui.Form(190, ("Warranty expires:", _warrantyExpires), ("Warranty phone:", _warrantyPhone),
                ("Manufacturer phone:", _mfrPhone), ("Warranty website:", websiteRow), ("Warranty / insurance details:", _warrantyInfo));

            _itemTabs.Items.Add(ItemTab("General", general));
            _itemTabs.Items.Add(ItemTab("Maintenance/Repair History", BuildRepairsPage()));
            _itemTabs.Items.Add(ItemTab("Warranty/Insurance", warranty));
            _itemTabs.Items.Add(ItemTab("File Attachments", BuildFilesPage()));
            _itemTabs.Items.Add(ItemTab("Notes", _itemNotes));
            var details = new Border { Background = Ui.Panel, BorderBrush = Ui.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 4, 12, 12), Child = _itemTabs };

            var right = new StackPanel();
            right.Children.Add(top);
            right.Children.Add(toolbar);
            right.Children.Add(details);

            var page = new DockPanel { Margin = new Thickness(4, 12, 4, 4) };
            DockPanel.SetDock(left, Dock.Left);
            page.Children.Add(left);
            page.Children.Add(new ScrollViewer { Content = right });
            return page;
        }

        private static TabItem ItemTab(string header, Control content)
        {
            content.Margin = new Thickness(2, 12, 2, 0);
            return new TabItem { Header = header, Content = content, FontSize = 15 };
        }

        private Control BuildRepairsPage()
        {
            _repairs.Columns.Add(new DataGridTextColumn { Header = "Problem", Binding = new Binding(nameof(RepairRow.Problem)), Width = new DataGridLength(100) });
            _repairs.Columns.Add(new DataGridTextColumn { Header = "Repaired", Binding = new Binding(nameof(RepairRow.Repaired)), Width = new DataGridLength(100) });
            _repairs.Columns.Add(new DataGridTextColumn { Header = "What was wrong", Binding = new Binding(nameof(RepairRow.What)), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            _repairs.Columns.Add(new DataGridTextColumn { Header = "Work done", Binding = new Binding(nameof(RepairRow.Work)), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            _repairs.Columns.Add(new DataGridTextColumn { Header = "Cost", Binding = new Binding(nameof(RepairRow.Cost)), Width = new DataGridLength(100) });
            _repairs.DoubleTapped += async (_, _) => await EditRepairAsync();
            var add = Dialogs.Btn("Add Repair...");
            var edit = Dialogs.Btn("Edit...");
            var delete = Dialogs.Btn("Delete");
            add.Click += async (_, _) =>
            {
                if (!await EnsureItemSavedAsync("add a repair")) return;
                if (await new RepairWindow(new RepairRecord { ItemID = _currentItemId!.Value }).ShowDialog<bool>(this)) LoadRepairs();
            };
            edit.Click += async (_, _) => await EditRepairAsync();
            delete.Click += async (_, _) =>
            {
                if (_repairs.SelectedItem is not RepairRow row) { await Dialogs.Message(this, "Delete Repair", "Pick a repair in the list first."); return; }
                if (!await Dialogs.Confirm(this, "Delete Repair", $"Delete the repair \"{row.What}\"?", "Delete", "Cancel")) return;
                RepairRecord.Delete(row.Record.ID!.Value);
                LoadRepairs();
            };
            return Page(Ui.Row(8, add, edit, delete), _repairs);
        }

        private Control BuildFilesPage()
        {
            _files.Columns.Add(new DataGridTextColumn { Header = "File", Binding = new Binding(nameof(FileRow.Name)), Width = new DataGridLength(2, DataGridLengthUnitType.Star) });
            _files.Columns.Add(new DataGridTextColumn { Header = "Type", Binding = new Binding(nameof(FileRow.Type)), Width = new DataGridLength(90) });
            _files.Columns.Add(new DataGridTextColumn { Header = "Size", Binding = new Binding(nameof(FileRow.Size)), Width = new DataGridLength(100) });
            _files.Columns.Add(new DataGridTextColumn { Header = "Attached", Binding = new Binding(nameof(FileRow.Added)), Width = new DataGridLength(150) });
            _files.DoubleTapped += async (_, _) => await OpenFileAsync();
            var attach = Dialogs.Btn("Attach Files...");
            var open = Dialogs.Btn("Open");
            var saveCopy = Dialogs.Btn("Save a Copy...");
            var delete = Dialogs.Btn("Delete");
            attach.Click += async (_, _) => await AttachFilesAsync();
            open.Click += async (_, _) => await OpenFileAsync();
            saveCopy.Click += async (_, _) => await SaveFileCopyAsync();
            delete.Click += async (_, _) =>
            {
                if (_files.SelectedItem is not FileRow row) { await Dialogs.Message(this, "Delete File", "Pick a file in the list first."); return; }
                if (!await Dialogs.Confirm(this, "Delete File", $"Remove \"{row.Name}\" from this item?\n\nThe copy stored in your inventory is deleted; the original file (if you still have it) isn't touched.", "Delete", "Cancel")) return;
                ItemFiles.Delete(row.Id);
                LoadFiles();
            };
            var hint = new TextBlock { Text = "Receipts, manuals and warranty papers. A copy is kept inside your inventory. Double-click a file to open it.", Foreground = Ui.Soft, Margin = new Thickness(0, 6, 0, 0) };
            var page = Page(Ui.Row(8, attach, open, saveCopy, delete), _files);
            ((DockPanel)page).Children.Insert(1, hint);
            DockPanel.SetDock(hint, Dock.Bottom);
            return page;
        }

        private static Control Page(Control buttons, DataGrid grid)
        {
            var dock = new DockPanel();
            buttons.Margin = new Thickness(0, 0, 0, 8);
            DockPanel.SetDock(buttons, Dock.Top);
            dock.Children.Add(buttons);
            dock.Children.Add(new Border { BorderBrush = Ui.Line, BorderThickness = new Thickness(1), Child = grid });
            return dock;
        }

        // ---------- Filter list and item list ----------

        private bool FilterByLocation => _filterBy.SelectedIndex == 1;
        private string FilterColumn => FilterByLocation ? "Location" : "Category";
        private string? FilterValue => _filterList.SelectedIndex > 0 ? _filterList.SelectedItem as string : null;

        /// <summary>Fills the Category and Location drop-downs and the filter list.</summary>
        private void LoadInventoryLists()
        {
            KeepText(_category, Strings("SELECT Category FROM Categories ORDER BY Category COLLATE NOCASE"));
            KeepText(_location, Strings("SELECT Location FROM Locations ORDER BY Location COLLATE NOCASE"));
            LoadFilterList();
        }

        private static void KeepText(ComboBox combo, List<string> items)
        {
            string? typed = combo.Text;
            combo.ItemsSource = items;
            combo.Text = typed;
        }

        private static List<string> Strings(string sql)
        {
            var list = new List<string>();
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand(sql, conn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) if (dr[0] is string s) list.Add(s);
            return list;
        }

        private void LoadFilterList()
        {
            string? previous = _filterList.SelectedItem as string;
            var items = new List<string> { "(All)" };
            items.AddRange(Strings(FilterByLocation
                ? "SELECT Location FROM Locations ORDER BY Location COLLATE NOCASE"
                : "SELECT Category FROM Categories ORDER BY Category COLLATE NOCASE"));
            _loadingFilter = true;
            _filterList.ItemsSource = items;
            int index = previous == null ? 0 : items.IndexOf(previous);
            _filterList.SelectedIndex = index < 0 ? 0 : index;
            _lastFilterIndex = _filterList.SelectedIndex;
            _loadingFilter = false;
        }

        private async Task FilterChangedAsync()
        {
            if (_loadingFilter) return;
            if (!(await ConfirmLeaveItemAsync()).Ok)
            {
                _loadingFilter = true;
                _filterList.SelectedIndex = _lastFilterIndex;   // put the old filter back
                _loadingFilter = false;
                return;
            }
            _lastFilterIndex = _filterList.SelectedIndex;
            LoadGrid();
        }

        private async Task EditListAsync()
        {
            if (!(await ConfirmLeaveItemAsync()).Ok) return;   // renaming/deleting can change the item on screen
            await (FilterByLocation ? ListEditorWindow.ForLocations() : ListEditorWindow.ForCategories()).ShowDialog(this);
            LoadInventoryLists();
            LoadGrid(_currentItemId);
        }

        /// <summary>Fills the item list. If selectId is given that item is shown, otherwise the first one.</summary>
        private void LoadGrid(long? selectId = null)
        {
            string sql = "SELECT ID, Description, Category, Location FROM Inventory WHERE ResidenceID = @res";
            string? filter = FilterValue;
            if (filter != null) sql += $" AND {FilterColumn} = @filter";
            sql += " ORDER BY Description COLLATE NOCASE";

            var rows = new List<ItemRow>();
            using (var conn = Database.Open())
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@res", _residenceId);
                if (filter != null) cmd.Parameters.AddWithValue("@filter", filter);
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                    rows.Add(new ItemRow(dr.GetInt64(0), dr["Description"]?.ToString() ?? "", dr["Category"]?.ToString() ?? "", dr["Location"]?.ToString() ?? ""));
            }

            ItemRow? show = selectId != null ? rows.FirstOrDefault(r => r.Id == selectId) : rows.FirstOrDefault();
            _loadingGrid = true;
            _items.ItemsSource = rows;
            _items.SelectedItem = show;
            if (show != null) _items.ScrollIntoView(show, null);
            _loadingGrid = false;

            if (show != null)
            {
                // Don't reload the item being edited - that would wipe out unsaved changes.
                if (!(show.Id == _currentItemId && IsItemChanged())) ShowItem(show.Id);
            }
            else if (selectId == null) NewItem();     // nothing listed: empty boxes ready for a new item
        }

        private async Task GridSelectionChangedAsync()
        {
            if (_loadingGrid || _items.SelectedItem is not ItemRow row || row.Id == _currentItemId) return;
            long clicked = row.Id;
            var (ok, saved) = await ConfirmLeaveItemAsync();
            if (!ok)
            {
                SelectRow(_currentItemId);   // Cancel: go back to the item being edited
                return;
            }
            if (saved) LoadGrid(clicked);    // the save refreshed the list, so pick the row again
            else ShowItem(clicked);
        }

        private void SelectRow(long? id)
        {
            _loadingGrid = true;
            _items.SelectedItem = (_items.ItemsSource as List<ItemRow>)?.FirstOrDefault(r => r.Id == id);
            _loadingGrid = false;
        }

        // ---------- One item ----------

        private Control[] ItemInputs => [_description, _category, _location, _brand, _model, _serial, _condition, _status, _purchasedAt, _purchaseDate,
            _price, _value, _replacement, _warrantyExpires, _warrantyPhone, _mfrPhone, _website, _warrantyInfo, _itemNotes];

        private string ItemSnapshot() => string.Join("\u0001", ItemInputs.Select(c => c switch
        {
            TextBox t => t.Text ?? "",
            ComboBox cb => cb.Text ?? "",
            CalendarDatePicker d => d.SelectedDate?.ToString("yyyy-MM-dd") ?? "",
            _ => "",
        }));

        private bool IsItemChanged() => ItemSnapshot() != _itemSnapshot;

        private void ShowItem(long id)
        {
            var item = InventoryItem.Load(id);
            if (item == null) return;
            _currentItemId = id;
            FillItem(item);
        }

        private void NewItem()
        {
            _currentItemId = null;
            SelectRow(null);
            FillItem(new InventoryItem());
            _itemTabs.SelectedIndex = 0;
            _description.Focus();
        }

        private void FillItem(InventoryItem item)
        {
            _description.Text = item.Description;
            _category.Text = item.Category;
            _location.Text = item.Location;
            _brand.Text = item.Brand;
            _model.Text = item.Model;
            _serial.Text = item.SerialNum;
            _condition.Text = item.Condition;
            _status.Text = item.Status;
            _purchasedAt.Text = item.PurchasedAt;
            _purchaseDate.SelectedDate = item.PurchasedDate;
            _price.Text = Ui.Money(item.PurchasedPrice);
            _value.Text = Ui.Money(item.CurrentValue);
            _replacement.Text = Ui.Money(item.ReplacementValue);
            _warrantyExpires.SelectedDate = item.WarrantyExpDate;
            _warrantyPhone.Text = item.WarrantyPhone;
            _mfrPhone.Text = item.ManufacturerPhone;
            _website.Text = item.WarrantyWebsite;
            _warrantyInfo.Text = item.WarrantyInfo;
            _itemNotes.Text = item.AdditionalNotes;
            LoadPhotos();
            LoadRepairs();
            LoadFiles();
            _itemSnapshot = ItemSnapshot();     // what's shown now counts as "no changes"
        }

        /// <summary>Saves the item on screen. False if something wasn't filled in right.</summary>
        private async Task<bool> SaveItemAsync()
        {
            async Task<bool> Problem(string message, Control focus)
            {
                _mainTabs.SelectedIndex = 1;
                await Dialogs.Message(this, "Save Item", message);
                focus.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(_description.Text)) { _itemTabs.SelectedIndex = 0; return await Problem("Please enter a description for the item.", _description); }
            if (!Ui.TryMoney(_price.Text, out var price)) { _itemTabs.SelectedIndex = 0; return await Problem("Purchase price must be a number, for example 129.99.", _price); }
            if (!Ui.TryMoney(_value.Text, out var value)) { _itemTabs.SelectedIndex = 0; return await Problem("Current value must be a number, for example 129.99.", _value); }
            if (!Ui.TryMoney(_replacement.Text, out var replacement)) { _itemTabs.SelectedIndex = 0; return await Problem("Replacement value must be a number, for example 129.99.", _replacement); }

            string T(string? s) => (s ?? "").Trim();
            var item = new InventoryItem
            {
                ID = _currentItemId,
                ResidenceID = _residenceId,
                Description = T(_description.Text),
                Category = T(_category.Text),
                Location = T(_location.Text),
                Brand = T(_brand.Text),
                Model = T(_model.Text),
                SerialNum = T(_serial.Text),
                Condition = T(_condition.Text),
                Status = T(_status.Text),
                PurchasedAt = T(_purchasedAt.Text),
                PurchasedDate = _purchaseDate.SelectedDate?.Date,
                PurchasedPrice = price,
                CurrentValue = value,
                ReplacementValue = replacement,
                WarrantyExpDate = _warrantyExpires.SelectedDate?.Date,
                WarrantyPhone = T(_warrantyPhone.Text),
                ManufacturerPhone = T(_mfrPhone.Text),
                WarrantyWebsite = T(_website.Text),
                WarrantyInfo = _warrantyInfo.Text ?? "",
                AdditionalNotes = _itemNotes.Text ?? "",
            };
            item.Save();
            _currentItemId = item.ID;
            _itemSnapshot = ItemSnapshot();
            LoadInventoryLists();        // a new category/location may have been added
            LoadGrid(item.ID);
            return true;
        }

        /// <summary>Save / Don't Save / Cancel for the item on screen. Ok = false if the user wants to stay.</summary>
        private async Task<(bool Ok, bool Saved)> ConfirmLeaveItemAsync()
        {
            if (!IsItemChanged()) return (true, false);
            string name = string.IsNullOrWhiteSpace(_description.Text) ? "this item" : $"\"{_description.Text.Trim()}\"";
            _mainTabs.SelectedIndex = 1;
            var answer = await Dialogs.YesNoCancel(this, "Unsaved Changes", $"Save your changes to {name}?", "Save", "Don't Save");
            if (answer == Answer.Cancel) return (false, false);
            if (answer == Answer.No)
            {
                _itemSnapshot = ItemSnapshot();   // throw the changes away
                return (true, false);
            }
            bool saved = await SaveItemAsync();
            return (saved, saved);
        }

        /// <summary>Photos, repairs and files belong to a saved item, so a new item is saved first.</summary>
        private async Task<bool> EnsureItemSavedAsync(string what)
        {
            if (_currentItemId != null) return true;
            if (string.IsNullOrWhiteSpace(_description.Text))
            {
                await Dialogs.Message(this, "Home Inventory Manager", $"Type the item's description first (General tab). Then you can {what}.");
                _itemTabs.SelectedIndex = 0;
                _description.Focus();
                return false;
            }
            return await SaveItemAsync();
        }

        private async Task DeleteItemAsync()
        {
            if (_currentItemId == null) { await Dialogs.Message(this, "Delete Item", "Pick an item in the list first."); return; }
            string name = InventoryItem.Load(_currentItemId.Value)?.Description ?? "this item";
            if (!await Dialogs.Confirm(this, "Delete Item", $"Are you sure you want to delete \"{name}\"?\n\nIts photos, repairs and attached files are deleted too. This can't be undone.", "Delete", "Cancel"))
                return;
            InventoryItem.Delete(_currentItemId.Value);
            _currentItemId = null;
            _itemSnapshot = ItemSnapshot();
            LoadGrid();
        }

        private async Task MoveItemAsync()
        {
            if (_currentItemId == null && !IsItemChanged()) { await Dialogs.Message(this, "Move to Property", "Pick an item in the list first."); return; }
            var others = Residences.All().Where(p => p.ID != _residenceId).ToList();
            if (others.Count == 0)
            {
                await Dialogs.Message(this, "Move to Property", "You only have one property. Use Add Property... at the top to add another first.");
                return;
            }
            if ((_currentItemId == null || IsItemChanged()) && !await SaveItemAsync()) return;   // what moves is what's on screen
            long itemId = _currentItemId!.Value;
            string name = (_description.Text ?? "").Trim();

            var target = await Dialogs.Choose(this, "Move to Property", $"Move \"{name}\" to which property?", others, p => p.Name);
            if (target == null) return;
            InventoryItem.MoveToProperty(itemId, target.ID);

            if (await Dialogs.Confirm(this, "Move to Property", $"\"{name}\" was moved to {target.Name}, with its photos, repairs and files.\n\nGo to {target.Name} now?", "Go There", "Stay Here")
                && await ConfirmLeaveResidenceAsync())
            {
                RefreshPropertyList(target.ID);
                LoadResidence();
                _currentItemId = null;
                LoadGrid(itemId);
                if (_currentItemId != itemId) ShowItem(itemId);    // e.g. the filter hides it
            }
            else
            {
                _currentItemId = null;
                LoadGrid();         // it's gone from this property's list
            }
        }

        private async Task OpenWebsiteAsync()
        {
            string url = (_website.Text ?? "").Trim();
            if (url == "") { await Dialogs.Message(this, "Warranty website", "Type the website address first."); return; }
            if (!url.Contains("://")) url = "https://" + url;
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || (uri.Scheme != "http" && uri.Scheme != "https"))
            {
                await Dialogs.Message(this, "Warranty website", "That doesn't look like a website address.");
                return;
            }
            Process.Start(new ProcessStartInfo(uri.ToString()) { UseShellExecute = true });
        }

        private async Task ReportAsync()
        {
            if (!(await ConfirmLeaveItemAsync()).Ok) return;     // so the report includes what's on screen
            var include = await Dialogs.YesNoCancel(this, "Inventory Report",
                "Include a photo of each item in the report?\n\n(Photos make the file bigger but are useful for insurance claims.)", "Include Photos", "No Photos");
            if (include == Answer.Cancel) return;
            string property = string.Concat((PickedProperty?.Name ?? "Home").Split(Path.GetInvalidFileNameChars()));
            string? path = await Dialogs.SaveFile(this, "Save the inventory report", $"Home Inventory Report - {property} {DateTime.Today:yyyy-MM-dd}.html", "Web page", "html");
            if (path == null) return;
            string html = InventoryReport.Build(_residenceId, FilterColumn, FilterValue, include == Answer.Yes);
            await File.WriteAllTextAsync(path, html, System.Text.Encoding.UTF8);
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });   // opens in the web browser, ready to print or save as PDF
        }

        // ---------- Photos ----------

        private void LoadPhotos(long showPhotoId = -1)
        {
            _photoIds = _currentItemId is long id ? ItemPhotos.GetPhotoIds(id) : [];
            int index = _photoIds.IndexOf(showPhotoId);
            ShowPhoto(index >= 0 ? index : _photoIds.Count > 0 ? 0 : -1);
        }

        private void ShowPhoto(int index)
        {
            if (index < -1 || index >= _photoIds.Count) return;
            _photoIndex = index;
            _photoBitmap?.Dispose();
            _photoBitmap = null;
            if (index >= 0 && ItemPhotos.LoadBytes(_photoIds[index]) is byte[] bytes)
            {
                try { _photoBitmap = new Bitmap(new MemoryStream(bytes)); } catch { }
            }
            _photo.Source = _photoBitmap;
            _photoLabel.Text = _photoIds.Count == 0 ? "No photos" : $"Photo {index + 1} of {_photoIds.Count}";
            _photoDelete.IsEnabled = index >= 0;
            _photoPrev.IsEnabled = index > 0;
            _photoNext.IsEnabled = index >= 0 && index < _photoIds.Count - 1;
        }

        private async Task AddPhotosAsync()
        {
            if (!await EnsureItemSavedAsync("add photos")) return;
            var files = await Dialogs.OpenFiles(this, "Choose photos of this item", true, "Pictures", ItemPhotos.Patterns);
            long last = -1;
            var problems = new List<string>();
            foreach (var f in files)
            {
                try { last = ItemPhotos.Add(_currentItemId!.Value, f); }
                catch (Exception ex) { problems.Add(ex.Message); }
            }
            LoadPhotos(last);
            if (problems.Count > 0) await Dialogs.Message(this, "Add Photos", string.Join("\n", problems));
        }

        private async Task DeletePhotoAsync()
        {
            if (_photoIndex < 0) return;
            if (!await Dialogs.Confirm(this, "Delete Photo", "Delete this photo?", "Delete", "Cancel")) return;
            ItemPhotos.Delete(_photoIds[_photoIndex]);
            int keep = _photoIndex;
            LoadPhotos();
            ShowPhoto(Math.Min(keep, _photoIds.Count - 1));
        }

        // ---------- Repairs ----------

        private void LoadRepairs()
        {
            static string D(DateTime? d) => d?.ToShortDateString() ?? "";
            _repairs.ItemsSource = _currentItemId is long id
                ? RepairRecord.ForItem(id).Select(r => new RepairRow(r, D(r.DateOfProblem), r.DateOfRepair == null ? "Not yet" : D(r.DateOfRepair),
                    r.Problem, r.ServiceDone, r.TotalCost == 0 ? "" : r.TotalCost.ToString("C", System.Globalization.CultureInfo.CurrentCulture))).ToList()
                : new List<RepairRow>();
        }

        private async Task EditRepairAsync()
        {
            if (_repairs.SelectedItem is not RepairRow row) { await Dialogs.Message(this, "Edit Repair", "Pick a repair in the list first."); return; }
            if (await new RepairWindow(row.Record).ShowDialog<bool>(this)) LoadRepairs();
        }

        // ---------- Attached files ----------

        private void LoadFiles()
        {
            _files.ItemsSource = _currentItemId is long id
                ? ItemFiles.ForItem(id).Select(f => new FileRow(f.ID, f.FileName, Path.GetExtension(f.FileName).TrimStart('.').ToUpperInvariant(),
                    ItemFiles.SizeText(f.Size), f.Added?.ToString("g") ?? "")).ToList()
                : new List<FileRow>();
        }

        private async Task AttachFilesAsync()
        {
            if (!await EnsureItemSavedAsync("attach files")) return;
            var files = await Dialogs.OpenFiles(this, "Choose files to attach (receipts, manuals...)", true);
            var problems = new List<string>();
            foreach (var f in files)
            {
                try { ItemFiles.Add(_currentItemId!.Value, f); }
                catch (Exception ex) { problems.Add(ex.Message); }
            }
            LoadFiles();
            if (problems.Count > 0) await Dialogs.Message(this, "Attach Files", string.Join("\n", problems));
        }

        private async Task OpenFileAsync()
        {
            if (_files.SelectedItem is not FileRow row) { await Dialogs.Message(this, "Open File", "Pick a file in the list first."); return; }
            try { ItemFiles.Open(row.Id, row.Name); }
            catch (Exception ex) { await Dialogs.Message(this, "Open File", "The file couldn't be opened:\n\n" + ex.Message); }
        }

        private async Task SaveFileCopyAsync()
        {
            if (_files.SelectedItem is not FileRow row) { await Dialogs.Message(this, "Save a Copy", "Pick a file in the list first."); return; }
            string ext = Path.GetExtension(row.Name).TrimStart('.');
            string? path = await Dialogs.SaveFile(this, "Save a copy of the file", row.Name, ext == "" ? "File" : ext.ToUpperInvariant() + " file", ext == "" ? "*" : ext);
            if (path == null) return;
            ItemFiles.SaveCopy(row.Id, path);
        }
    }
}
