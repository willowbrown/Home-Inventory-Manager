using System.Data.SQLite;
using System.Globalization;

namespace Home_Inventory_Manager
{
    /// <summary>
    /// The boxes for one inventory item, shown on the Inventory > General tab.
    /// You can open this in the Visual Studio designer to move things around.
    /// </summary>
    public partial class ItemDetails : UserControl
    {
        public ItemDetails()
        {
            InitializeComponent();
        }

        /// <summary>Fills the Category and Location drop-downs from the database.</summary>
        public void LoadLists()
        {
            FillCombo(CategoryCombo, "SELECT Category FROM Categories ORDER BY Category");
            FillCombo(LocationCombo, "SELECT Location FROM Locations ORDER BY Location");
        }

        public void Clear()
        {
            ShowItem(new InventoryItem());
            DescriptionBox.Focus();
        }

        internal void ShowItem(InventoryItem item)
        {
            DescriptionBox.Text = item.Description;
            CategoryCombo.Text = item.Category;
            LocationCombo.Text = item.Location;
            BrandBox.Text = item.Brand;
            ModelBox.Text = item.Model;
            SerialBox.Text = item.SerialNum;
            ConditionCombo.Text = item.Condition;
            StatusCombo.Text = item.Status;
            PurchasedAtBox.Text = item.PurchasedAt;

            // The tick box on the date picker means "a date has been entered".
            PurchaseDatePicker.Value = item.PurchasedDate ?? DateTime.Today;
            PurchaseDatePicker.Checked = item.PurchasedDate != null;

            PriceBox.Text = FormatMoney(item.PurchasedPrice);
            CurrentValueBox.Text = FormatMoney(item.CurrentValue);
            ReplacementBox.Text = FormatMoney(item.ReplacementValue);
        }

        /// <summary>
        /// Copies what's typed in the boxes into the item.
        /// Returns false (after telling the user why) if something isn't valid.
        /// </summary>
        internal bool CopyTo(InventoryItem item)
        {
            if (string.IsNullOrWhiteSpace(DescriptionBox.Text))
            {
                MessageBox.Show("Please enter a description for the item.", "Save Item",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DescriptionBox.Focus();
                return false;
            }

            if (!TryReadMoney(PriceBox, "Purchase price", out decimal? price) ||
                !TryReadMoney(CurrentValueBox, "Current value", out decimal? value) ||
                !TryReadMoney(ReplacementBox, "Replacement value", out decimal? replacement))
                return false;

            item.Description = DescriptionBox.Text.Trim();
            item.Category = CategoryCombo.Text.Trim();
            item.Location = LocationCombo.Text.Trim();
            item.Brand = BrandBox.Text.Trim();
            item.Model = ModelBox.Text.Trim();
            item.SerialNum = SerialBox.Text.Trim();
            item.Condition = ConditionCombo.Text.Trim();
            item.Status = StatusCombo.Text.Trim();
            item.PurchasedAt = PurchasedAtBox.Text.Trim();
            item.PurchasedDate = PurchaseDatePicker.Checked ? PurchaseDatePicker.Value.Date : null;
            item.PurchasedPrice = price;
            item.CurrentValue = value;
            item.ReplacementValue = replacement;
            return true;
        }

        /// <summary>The description as typed (used in the "Save changes?" question).</summary>
        public string DescriptionText => DescriptionBox.Text.Trim();

        /// <summary>
        /// Everything in the boxes joined into one piece of text. The main form compares
        /// this before and after to tell whether anything has been changed.
        /// </summary>
        public string Snapshot() => string.Join("\u0001",
            DescriptionBox.Text, CategoryCombo.Text, LocationCombo.Text, BrandBox.Text, ModelBox.Text,
            SerialBox.Text, ConditionCombo.Text, StatusCombo.Text, PurchasedAtBox.Text,
            PurchaseDatePicker.Checked ? PurchaseDatePicker.Value.ToString("yyyy-MM-dd") : "",
            PriceBox.Text, CurrentValueBox.Text, ReplacementBox.Text);

        private static void FillCombo(ComboBox combo, string sql)
        {
            string typed = combo.Text;          // keep whatever is showing
            combo.Items.Clear();
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand(sql, conn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
                combo.Items.Add(dr.GetString(0));
            combo.Text = typed;
        }

        internal static string FormatMoney(decimal? amount) =>
            amount?.ToString("N2", CultureInfo.CurrentCulture) ?? "";

        // Empty is fine (means "unknown"). Accepts things like 1200, 1,200.50 or $1,200.
        internal static bool TryReadMoney(TextBox box, string name, out decimal? amount)
        {
            amount = null;
            string text = box.Text.Trim();
            if (text == "") return true;

            if (decimal.TryParse(text, NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal parsed))
            {
                amount = parsed;
                return true;
            }

            MessageBox.Show($"{name} must be a number, for example 129.99.", "Not a number",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            box.Focus();
            return false;
        }
    }
}
