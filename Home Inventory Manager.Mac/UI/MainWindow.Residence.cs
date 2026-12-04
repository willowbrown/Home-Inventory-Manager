using System.Data.SQLite;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;

namespace Home_Inventory_Manager
{
    /// <summary>The Residence tab: the property's address, specifications, features, mortgage, insurance, appraisals and home warranty.</summary>
    internal sealed partial class MainWindow
    {
        private readonly TextBox _street = Ui.Box(), _apt = Ui.Box(90), _city = Ui.Box(), _state = Ui.Box(), _zip = Ui.Box(140), _phone = Ui.Box(160);
        private readonly TextBox _yearBuilt = Ui.Box(100), _interior = Ui.Box(100), _lot = Ui.Box(100);
        private readonly TextBox _bedrooms = Ui.Box(100), _bathrooms = Ui.Box(100), _garage = Ui.Box(160);
        private readonly TextBox _notes = Ui.Multi(220), _mortgage = Ui.Multi(320), _insurance = Ui.Multi(320), _warranty = Ui.Multi(320);
        private readonly Button _saveResidence = Dialogs.Btn("Save", accent: true);
        private readonly DataGrid _appraisals = new() { IsReadOnly = true, SelectionMode = DataGridSelectionMode.Single, Width = 280, HeadersVisibility = DataGridHeadersVisibility.Column };
        private readonly AppraisalChart _chart = new() { MinHeight = 260 };
        private string _residenceSnapshot = "";

        private sealed record AppraisalRow(long Id, string Date, string Amount);

        private TextBox[] ResidenceBoxes => [_street, _apt, _city, _state, _zip, _phone, _yearBuilt, _interior, _lot, _bedrooms, _bathrooms, _garage, _mortgage, _insurance, _notes, _warranty];

        private Control BuildResidenceTab()
        {
            foreach (var box in ResidenceBoxes) box.TextChanged += (_, _) => _saveResidence.IsEnabled = IsResidenceChanged();
            _phone.Watermark = "(555) 555-0123";
            _saveResidence.Click += async (_, _) => await SaveResidenceAsync();
            var toolbar = Ui.Row(8, _saveResidence, new TextBlock { Text = "Cmd+S also saves", Foreground = Ui.Soft, VerticalAlignment = VerticalAlignment.Center });

            var address = Ui.Card("Address", Ui.Form(120,
                ("Street address:", _street),
                ("Apt no.:", _apt),
                ("City:", _city),
                ("State:", _state),
                ("Postal code:", _zip),
                ("Phone:", _phone)));
            var specs = Ui.Card("Specifications", Ui.Form(110,
                ("Year built:", _yearBuilt),
                ("Interior area:", Ui.Row(6, _interior, Unit("ft²"))),
                ("Lot area:", Ui.Row(6, _lot, Unit("ft²")))));

            var top = new Grid { ColumnDefinitions = new ColumnDefinitions("3*,2*") };
            specs.Margin = new Thickness(12, 0, 0, 0);
            specs.VerticalAlignment = VerticalAlignment.Top;
            Grid.SetColumn(specs, 1);
            top.Children.Add(address);
            top.Children.Add(specs);

            // Appraisals: the list with Add/Delete on the left, the chart on the right.
            _appraisals.Columns.Add(new DataGridTextColumn { Header = "Date", Binding = new Binding(nameof(AppraisalRow.Date)), Width = new DataGridLength(110) });
            _appraisals.Columns.Add(new DataGridTextColumn { Header = "Amount", Binding = new Binding(nameof(AppraisalRow.Amount)), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            var newAppraisal = Dialogs.Btn("New Appraisal...");
            var deleteAppraisal = Dialogs.Btn("Delete");
            newAppraisal.Click += async (_, _) =>
            {
                if (await new AppraisalWindow(_residenceId).ShowDialog<bool>(this)) LoadAppraisals();
            };
            deleteAppraisal.Click += async (_, _) => await DeleteAppraisalAsync();
            var appraisalLeft = new DockPanel { Margin = new Thickness(0, 0, 12, 0) };
            var appraisalButtons = Ui.Row(8, newAppraisal, deleteAppraisal);
            appraisalButtons.Margin = new Thickness(0, 0, 0, 8);
            DockPanel.SetDock(appraisalButtons, Dock.Top);
            appraisalLeft.Children.Add(appraisalButtons);
            appraisalLeft.Children.Add(new Border { BorderBrush = Ui.Line, BorderThickness = new Thickness(1), Child = _appraisals });
            var appraisalPage = new DockPanel();
            DockPanel.SetDock(appraisalLeft, Dock.Left);
            appraisalPage.Children.Add(appraisalLeft);
            appraisalPage.Children.Add(new Border { BorderBrush = Ui.Line, BorderThickness = new Thickness(1), Child = _chart });

            var details = new TabControl();
            details.Items.Add(Page("Features", Ui.Form(110, ("Bedrooms:", _bedrooms), ("Bathrooms:", _bathrooms), ("Garage:", _garage), ("Notes:", _notes))));
            details.Items.Add(Page("Mortgage", Explained("Lender, account number, rate, payment and payoff details.", _mortgage)));
            details.Items.Add(Page("Insurance", Explained("Insurer, policy number, coverage, agent and renewal date.", _insurance)));
            details.Items.Add(Page("Appraisals", appraisalPage));
            details.Items.Add(Page("Home Warranty", Explained("Home warranty company, plan, what it covers, phone and expiry date.", _warranty)));
            var detailsCard = new Border { Background = Ui.Panel, BorderBrush = Ui.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(10, 4, 10, 12), Child = details, Margin = new Thickness(0, 12, 0, 0) };

            var stack = new StackPanel { Margin = new Thickness(4, 12, 4, 4) };
            toolbar.Margin = new Thickness(0, 0, 0, 12);
            stack.Children.Add(toolbar);
            stack.Children.Add(top);
            stack.Children.Add(detailsCard);
            return new ScrollViewer { Content = stack };
        }

        private static TextBlock Unit(string text) => new() { Text = text, VerticalAlignment = VerticalAlignment.Center, Foreground = Ui.Soft };

        private static TabItem Page(string header, Control content)
        {
            content.Margin = new Thickness(4, 12, 4, 0);
            return new TabItem { Header = header, Content = content, FontSize = 15 };
        }

        private static Control Explained(string hint, TextBox box)
        {
            var stack = new StackPanel { Spacing = 6 };
            stack.Children.Add(new TextBlock { Text = hint, Foreground = Ui.Soft });
            stack.Children.Add(box);
            return stack;
        }

        private string ResidenceSnapshot() => string.Join("\u0001", ResidenceBoxes.Select(b => b.Text ?? ""));

        private bool IsResidenceChanged() => ResidenceSnapshot() != _residenceSnapshot;

        private void LoadResidence()
        {
            using (var conn = Database.Open())
            using (var cmd = new SQLiteCommand("SELECT * FROM Residence WHERE ID = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", _residenceId);
                using var dr = cmd.ExecuteReader();
                bool found = dr.Read();
                string F(string column) => found ? dr[column]?.ToString() ?? "" : "";
                _street.Text = F("StreetAddr"); _apt.Text = F("ApartNum"); _city.Text = F("City"); _state.Text = F("State");
                _zip.Text = F("ZipCode"); _phone.Text = F("Phone"); _yearBuilt.Text = F("YearBuilt"); _interior.Text = F("InteriorArea");
                _lot.Text = F("LotArea"); _bedrooms.Text = F("Bedrooms"); _bathrooms.Text = F("Bathrooms"); _garage.Text = F("Garage");
                _mortgage.Text = F("Mortgage"); _insurance.Text = F("Insurance"); _notes.Text = F("Notes"); _warranty.Text = F("Warranty");
            }
            _residenceSnapshot = ResidenceSnapshot();
            _saveResidence.IsEnabled = false;
            LoadAppraisals();
        }

        private async Task<bool> SaveResidenceAsync()
        {
            string year = (_yearBuilt.Text ?? "").Trim();
            int maxYear = DateTime.Today.Year + 2;
            if (year != "" && !(int.TryParse(year, out int y) && y >= 1600 && y <= maxYear))
                return await Problem($"Year built should be a year between 1600 and {maxYear}.", _yearBuilt);
            if (!IsNumberOrEmpty(_bedrooms.Text)) return await Problem("Bedrooms should be a number, for example 3.", _bedrooms);
            if (!IsNumberOrEmpty(_bathrooms.Text)) return await Problem("Bathrooms should be a number, for example 2.5.", _bathrooms);

            using (var conn = Database.Open())
            using (var cmd = new SQLiteCommand(
                "UPDATE Residence SET StreetAddr = @straddr, ApartNum = @aptno, City = @city, State = @state, ZipCode = @zip, Phone = @phon, " +
                "YearBuilt = @yrblt, InteriorArea = @intarea, LotArea = @lotarea, Bedrooms = @bedrms, Bathrooms = @bathrms, Garage = @garage, " +
                "Mortgage = @mort, Insurance = @ins, Notes = @notes, Warranty = @warrnty WHERE ID = @id", conn))
            {
                string T(TextBox b) => (b.Text ?? "").Trim();
                cmd.Parameters.AddWithValue("@id", _residenceId);
                cmd.Parameters.AddWithValue("@straddr", T(_street));
                cmd.Parameters.AddWithValue("@aptno", T(_apt));
                cmd.Parameters.AddWithValue("@city", T(_city));
                cmd.Parameters.AddWithValue("@state", T(_state));
                cmd.Parameters.AddWithValue("@zip", T(_zip));
                cmd.Parameters.AddWithValue("@phon", T(_phone));
                cmd.Parameters.AddWithValue("@yrblt", T(_yearBuilt));
                cmd.Parameters.AddWithValue("@intarea", T(_interior));
                cmd.Parameters.AddWithValue("@lotarea", T(_lot));
                cmd.Parameters.AddWithValue("@bedrms", T(_bedrooms));
                cmd.Parameters.AddWithValue("@bathrms", T(_bathrooms));
                cmd.Parameters.AddWithValue("@garage", T(_garage));
                cmd.Parameters.AddWithValue("@mort", _mortgage.Text ?? "");
                cmd.Parameters.AddWithValue("@ins", _insurance.Text ?? "");
                cmd.Parameters.AddWithValue("@notes", _notes.Text ?? "");
                cmd.Parameters.AddWithValue("@warrnty", _warranty.Text ?? "");
                cmd.ExecuteNonQuery();
            }
            _residenceSnapshot = ResidenceSnapshot();
            _saveResidence.IsEnabled = false;
            return true;
        }

        private static bool IsNumberOrEmpty(string? text) =>
            string.IsNullOrWhiteSpace(text) || decimal.TryParse(text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out _);

        private async Task<bool> Problem(string message, Control focus)
        {
            _mainTabs.SelectedIndex = 0;
            await Dialogs.Message(this, "Save", message);
            focus.Focus();
            return false;
        }

        /// <summary>Save / Don't Save / Cancel for the Residence tab. False if the user wants to stay.</summary>
        private async Task<bool> ConfirmLeaveResidenceAsync()
        {
            if (!IsResidenceChanged()) return true;
            var answer = await Dialogs.YesNoCancel(this, "Unsaved Changes", "Save your changes to the Residence details?", "Save", "Don't Save");
            if (answer == Answer.Cancel) return false;
            if (answer == Answer.No) { LoadResidence(); return true; }
            return await SaveResidenceAsync();
        }

        private void LoadAppraisals()
        {
            var rows = new List<AppraisalRow>();
            using (var conn = Database.Open())
            using (var cmd = new SQLiteCommand("SELECT ID, DateOfAppraisal, Amount FROM Appraisals WHERE ResidenceID = @res ORDER BY ID", conn))
            {
                cmd.Parameters.AddWithValue("@res", _residenceId);
                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                    rows.Add(new AppraisalRow(dr.GetInt64(0), dr["DateOfAppraisal"]?.ToString() ?? "", dr["Amount"]?.ToString() ?? ""));
            }
            _appraisals.ItemsSource = rows;
            // Amounts are stored as typed (e.g. "$350,000"), so read them as money.
            _chart.SetBars(rows
                .Select(r => (r.Date, Ok: decimal.TryParse(r.Amount, NumberStyles.Currency, CultureInfo.CurrentCulture, out var a), a))
                .Where(x => x.Ok)
                .Select(x => (x.Date, x.a)));
        }

        private async Task DeleteAppraisalAsync()
        {
            if (_appraisals.SelectedItem is not AppraisalRow row)
            {
                await Dialogs.Message(this, "Delete Appraisal", "Pick an appraisal in the list first.");
                return;
            }
            if (!await Dialogs.Confirm(this, "Delete Appraisal", $"Delete the appraisal {row.Date} - {row.Amount}?", "Delete", "Cancel")) return;
            using (var conn = Database.Open())
            using (var cmd = new SQLiteCommand("DELETE FROM Appraisals WHERE ID = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", row.Id);
                cmd.ExecuteNonQuery();
            }
            LoadAppraisals();
        }
    }
}
