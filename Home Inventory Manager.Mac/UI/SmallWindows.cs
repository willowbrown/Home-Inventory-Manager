using System.Data.SQLite;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace Home_Inventory_Manager
{
    /// <summary>Base for the small OK/Cancel windows: a title, some content, an error line and the buttons.</summary>
    internal abstract class EditWindow : Window
    {
        private readonly TextBlock _error = new() { Foreground = Ui.Warn, IsVisible = false, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(20, 0) };

        protected EditWindow(string title, double width)
        {
            Title = title;
            Width = width;
            SizeToContent = SizeToContent.Height;
            CanResize = false;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ShowInTaskbar = false;
        }

        protected void Build(Control content, string okText = "OK")
        {
            var ok = Dialogs.Btn(okText, accent: true);
            var cancel = Dialogs.Btn("Cancel");
            ok.IsDefault = true;
            cancel.IsCancel = true;
            ok.Click += (_, _) => { if (TrySave()) Close(true); };
            cancel.Click += (_, _) => Close(false);

            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = Title, FontSize = 19, FontWeight = FontWeight.SemiBold, Foreground = Ui.Accent, Margin = new Thickness(20, 16, 20, 8) });
            content.Margin = new Thickness(20, 0, 20, 8);
            stack.Children.Add(content);
            stack.Children.Add(_error);
            var buttons = Ui.Row(8, cancel, ok);
            buttons.HorizontalAlignment = HorizontalAlignment.Right;
            buttons.Margin = new Thickness(20, 8, 20, 16);
            stack.Children.Add(buttons);
            Content = stack;
        }

        protected abstract bool TrySave();

        protected bool Fail(string message, Control? focus)
        {
            _error.Text = message;
            _error.IsVisible = true;
            focus?.Focus();
            return false;
        }
    }

    /// <summary>Adds an appraisal (date and amount) to a property. Stored as the Windows app stores it.</summary>
    internal sealed class AppraisalWindow : EditWindow
    {
        private readonly long _residenceId;
        private readonly CalendarDatePicker _date = Ui.Date();
        private readonly TextBox _amount = Ui.Box(200);

        public AppraisalWindow(long residenceId) : base("New Appraisal", 420)
        {
            _residenceId = residenceId;
            _date.SelectedDate = DateTime.Today;
            _amount.Watermark = "e.g. 350,000";
            Build(Ui.Form(130, ("Date:", _date), ("Amount:", _amount)));
            Opened += (_, _) => _amount.Focus();
        }

        protected override bool TrySave()
        {
            if (!Ui.TryMoney(_amount.Text, out var amount) || amount == null)
                return Fail("Please enter the appraised amount, for example 350,000.", _amount);

            using var conn = Database.Open();
            using var cmd = new SQLiteCommand("INSERT INTO Appraisals (ResidenceID, DateOfAppraisal, Amount) VALUES (@res, @dat, @amnt)", conn);
            cmd.Parameters.AddWithValue("@res", _residenceId);
            cmd.Parameters.AddWithValue("@dat", (_date.SelectedDate ?? DateTime.Today).ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@amnt", amount.Value.ToString("C0", CultureInfo.CurrentCulture));
            cmd.ExecuteNonQuery();
            return true;
        }
    }

    /// <summary>Adds or edits one repair for an item.</summary>
    internal sealed class RepairWindow : EditWindow
    {
        private readonly RepairRecord _repair;
        private readonly CalendarDatePicker _problemDate = Ui.Date(), _repairDate = Ui.Date();
        private readonly TextBox _problem = Ui.Multi(60), _service = Ui.Multi(60), _materials = Ui.Box(160), _labor = Ui.Box(160);

        public RepairWindow(RepairRecord repair) : base(repair.ID == null ? "Add Repair" : "Edit Repair", 560)
        {
            _repair = repair;
            _problemDate.SelectedDate = repair.DateOfProblem ?? DateTime.Today;
            _repairDate.SelectedDate = repair.DateOfRepair;
            _problem.Text = repair.Problem;
            _service.Text = repair.ServiceDone;
            _materials.Text = Ui.Money(repair.MaterialCost);
            _labor.Text = Ui.Money(repair.LaborCost);
            var repaired = Ui.Row(10, _repairDate, new TextBlock { Text = "(leave empty if not fixed yet)", Foreground = Ui.Soft, VerticalAlignment = VerticalAlignment.Center });
            Build(Ui.Form(170,
                ("Problem noticed:", _problemDate),
                ("Date repaired:", repaired),
                ("What was wrong:", _problem),
                ("Work done / by whom:", _service),
                ("Parts / materials cost:", _materials),
                ("Labor cost:", _labor)));
            Opened += (_, _) => _problem.Focus();
        }

        protected override bool TrySave()
        {
            if (string.IsNullOrWhiteSpace(_problem.Text)) return Fail("Please say what was wrong.", _problem);
            if (!Ui.TryMoney(_materials.Text, out var materials)) return Fail("Parts / materials cost must be a number, for example 45.00.", _materials);
            if (!Ui.TryMoney(_labor.Text, out var labor)) return Fail("Labor cost must be a number, for example 80.00.", _labor);
            _repair.DateOfProblem = _problemDate.SelectedDate?.Date;
            _repair.DateOfRepair = _repairDate.SelectedDate?.Date;
            _repair.Problem = _problem.Text!.Trim();
            _repair.ServiceDone = (_service.Text ?? "").Trim();
            _repair.MaterialCost = materials;
            _repair.LaborCost = labor;
            _repair.Save();
            return true;
        }
    }

    /// <summary>Add, rename and delete categories or locations (one window for both lists), as on Windows.</summary>
    internal sealed class ListEditorWindow : Window
    {
        private readonly string _table, _column, _thing;
        private readonly ListBox _list = new() { Height = 300 };
        private readonly Button _rename = Dialogs.Btn("Rename..."), _delete = Dialogs.Btn("Delete");
        private List<(string Name, long Count)> _rows = [];

        public static ListEditorWindow ForCategories() => new("Categories", "Category", "category");
        public static ListEditorWindow ForLocations() => new("Locations", "Location", "location");

        private ListEditorWindow(string table, string column, string thing)
        {
            _table = table; _column = column; _thing = thing;
            Title = "Edit " + table;
            Width = 460;
            SizeToContent = SizeToContent.Height;
            CanResize = false;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ShowInTaskbar = false;

            var add = Dialogs.Btn("Add...");
            var close = Dialogs.Btn("Close", accent: true);
            close.IsCancel = close.IsDefault = true;
            add.Click += async (_, _) => await AddAsync();
            _rename.Click += async (_, _) => await RenameAsync();
            _delete.Click += async (_, _) => await DeleteAsync();
            close.Click += (_, _) => Close();
            _list.SelectionChanged += (_, _) => UpdateButtons();

            var buttons = new StackPanel { Spacing = 8, Margin = new Thickness(12, 0, 0, 0) };
            buttons.Children.Add(add);
            buttons.Children.Add(_rename);
            buttons.Children.Add(_delete);
            var middle = new DockPanel();
            DockPanel.SetDock(buttons, Dock.Right);
            middle.Children.Add(buttons);
            middle.Children.Add(new Border { BorderBrush = Ui.Line, BorderThickness = new Thickness(1), Child = _list });

            var stack = new StackPanel { Margin = new Thickness(20, 16), Spacing = 10 };
            stack.Children.Add(new TextBlock { Text = Title, FontSize = 19, FontWeight = FontWeight.SemiBold, Foreground = Ui.Accent });
            stack.Children.Add(new TextBlock { Text = $"The number after each {thing} is how many items use it.", Foreground = Ui.Soft });
            stack.Children.Add(middle);
            var bottom = Ui.Row(8, close);
            bottom.HorizontalAlignment = HorizontalAlignment.Right;
            stack.Children.Add(bottom);
            Content = stack;
            Reload();
        }

        private string? Selected => _list.SelectedIndex >= 0 ? _rows[_list.SelectedIndex].Name : null;

        private void UpdateButtons() => _rename.IsEnabled = _delete.IsEnabled = Selected != null;

        private void Reload(string? select = null)
        {
            _rows = [];
            using (var conn = Database.Open())
            using (var cmd = new SQLiteCommand(
                $"SELECT t.{_column}, (SELECT COUNT(*) FROM Inventory i WHERE i.{_column} = t.{_column}) FROM {_table} t ORDER BY t.{_column} COLLATE NOCASE", conn))
            using (var dr = cmd.ExecuteReader())
                while (dr.Read()) _rows.Add((dr.GetString(0), dr.GetInt64(1)));
            _list.ItemsSource = _rows.Select(r => $"{r.Name}   ({r.Count})").ToList();
            _list.SelectedIndex = select == null ? -1 : _rows.FindIndex(r => r.Name == select);
            UpdateButtons();
        }

        private bool NameExists(SQLiteConnection conn, string name, string? except = null)
        {
            using var cmd = new SQLiteCommand($"SELECT COUNT(*) FROM {_table} WHERE {_column} = @n COLLATE NOCASE AND {_column} <> @except", conn);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@except", except ?? "");
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }

        private async Task AddAsync()
        {
            string? name = await Dialogs.Ask(this, $"Add {_thing}", $"Name of the new {_thing}:", "");
            if (name == null) return;
            using (var conn = Database.Open())
            {
                if (NameExists(conn, name)) { await Dialogs.Message(this, Title!, $"There's already a {_thing} called \"{name}\"."); return; }
                using var cmd = new SQLiteCommand($"INSERT INTO {_table} ({_column}) VALUES (@n)", conn);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.ExecuteNonQuery();
            }
            Reload(name);
        }

        private async Task RenameAsync()
        {
            string? oldName = Selected;
            if (oldName == null) return;
            string? newName = await Dialogs.Ask(this, $"Rename {_thing}", $"New name for \"{oldName}\":", oldName);
            if (newName == null || newName == oldName) return;
            using (var conn = Database.Open())
            {
                if (NameExists(conn, newName, except: oldName)) { await Dialogs.Message(this, Title!, $"There's already a {_thing} called \"{newName}\"."); return; }
                using var tx = conn.BeginTransaction();
                foreach (string table in new[] { _table, "Inventory" })   // the list AND every item that uses it
                {
                    using var cmd = new SQLiteCommand($"UPDATE {table} SET {_column} = @new WHERE {_column} = @old", conn, tx);
                    cmd.Parameters.AddWithValue("@new", newName);
                    cmd.Parameters.AddWithValue("@old", oldName);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
            Reload(newName);
        }

        private async Task DeleteAsync()
        {
            string? name = Selected;
            if (name == null) return;
            long count = _rows[_list.SelectedIndex].Count;
            string question = count == 0
                ? $"Delete the {_thing} \"{name}\"?"
                : $"{count} item{(count == 1 ? " is" : "s are")} set to \"{name}\".\n\nDelete it anyway? Those items will be kept, with their {_thing} left blank.";
            if (!await Dialogs.Confirm(this, $"Delete {_thing}", question, "Delete", "Cancel")) return;
            using (var conn = Database.Open())
            using (var tx = conn.BeginTransaction())
            {
                using (var cmd = new SQLiteCommand($"UPDATE Inventory SET {_column} = '' WHERE {_column} = @n", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = new SQLiteCommand($"DELETE FROM {_table} WHERE {_column} = @n", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
            Reload();
        }
    }

    /// <summary>One photo, large.</summary>
    internal sealed class PhotoWindow : Window
    {
        public PhotoWindow(Bitmap photo, string title)
        {
            Title = title;
            Width = Math.Min(1000, photo.PixelSize.Width + 40);
            Height = Math.Min(780, photo.PixelSize.Height + 40);
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = Brushes.Black;
            Content = new Image { Source = photo, Stretch = Stretch.Uniform, Margin = new Thickness(10) };
            KeyDown += (_, e) => { if (e.Key == Avalonia.Input.Key.Escape) Close(); };
        }
    }

    /// <summary>A simple bar chart of a property's appraisals (one bar per appraisal, labelled with its date).</summary>
    internal sealed class AppraisalChart : Control
    {
        private List<(string Label, decimal Amount)> _bars = [];
        private static readonly IBrush Bar = new SolidColorBrush(Color.Parse("#3C8D5A"));
        private static readonly IPen Grid = new Pen(new SolidColorBrush(Color.Parse("#D0D7DE")), 1, DashStyle.Dash);
        private static readonly Typeface Font = new("Inter");

        public void SetBars(IEnumerable<(string Label, decimal Amount)> bars)
        {
            _bars = bars.ToList();
            InvalidateVisual();
        }

        public override void Render(DrawingContext ctx)
        {
            var b = Bounds;
            ctx.FillRectangle(Brushes.White, new Rect(b.Size));
            if (_bars.Count == 0)
            {
                Text(ctx, "No appraisals yet", new Point(b.Width / 2, b.Height / 2), Ui.Soft, 13, center: true);
                return;
            }

            const double left = 80, right = 16, top = 16, bottom = 54;
            double plotW = Math.Max(10, b.Width - left - right), plotH = Math.Max(10, b.Height - top - bottom);
            decimal max = _bars.Max(x => x.Amount);
            decimal step = NiceStep(max / 4);
            decimal axisMax = Math.Max(step, Math.Ceiling(max / step) * step);

            for (decimal v = 0; v <= axisMax; v += step)
            {
                double y = top + plotH - (double)(v / axisMax) * plotH;
                ctx.DrawLine(Grid, new Point(left, y), new Point(left + plotW, y));
                Text(ctx, v.ToString("C0", CultureInfo.CurrentCulture), new Point(left - 6, y - 8), Ui.Soft, 11, alignRight: true);
            }

            double slot = plotW / _bars.Count, barW = Math.Min(60, slot * 0.6);
            for (int i = 0; i < _bars.Count; i++)
            {
                double h = (double)(_bars[i].Amount / axisMax) * plotH;
                double x = left + slot * i + (slot - barW) / 2;
                ctx.FillRectangle(Bar, new Rect(x, top + plotH - h, barW, h));
                Text(ctx, _bars[i].Label, new Point(x + barW / 2, top + plotH + 6), Ui.Soft, 11, center: true);
            }
        }

        private static decimal NiceStep(decimal raw)
        {
            if (raw <= 0) return 1;
            double mag = Math.Pow(10, Math.Floor(Math.Log10((double)raw)));
            double n = (double)raw / mag;
            double nice = n <= 1 ? 1 : n <= 2 ? 2 : n <= 5 ? 5 : 10;
            return (decimal)(nice * mag);
        }

        private static void Text(DrawingContext ctx, string s, Point at, IBrush brush, double size, bool center = false, bool alignRight = false)
        {
            var ft = new FormattedText(s, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Font, size, brush);
            double x = center ? at.X - ft.Width / 2 : alignRight ? at.X - ft.Width : at.X;
            double y = center && at.Y > 0 && s == "No appraisals yet" ? at.Y - ft.Height / 2 : at.Y;
            ctx.DrawText(ft, new Point(x, y));
        }
    }
}
