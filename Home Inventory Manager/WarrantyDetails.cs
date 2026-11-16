using System.Diagnostics;

namespace Home_Inventory_Manager
{
    /// <summary>
    /// The boxes on the Inventory > Warranty/Insurance tab for one item.
    /// You can open this in the Visual Studio designer to move things around.
    /// </summary>
    public partial class WarrantyDetails : UserControl
    {
        public WarrantyDetails()
        {
            InitializeComponent();
        }

        public void Clear() => ShowItem(new InventoryItem());

        internal void ShowItem(InventoryItem item)
        {
            // The tick box on the date picker means "this item has a warranty end date".
            ExpiresPicker.Value = item.WarrantyExpDate ?? DateTime.Today;
            ExpiresPicker.Checked = item.WarrantyExpDate != null;
            WarrantyPhoneBox.Text = item.WarrantyPhone;
            ManufacturerPhoneBox.Text = item.ManufacturerPhone;
            WebsiteBox.Text = item.WarrantyWebsite;
            InfoBox.Text = item.WarrantyInfo;
            UpdateExpiryStatus();
        }

        internal void CopyTo(InventoryItem item)
        {
            item.WarrantyExpDate = ExpiresPicker.Checked ? ExpiresPicker.Value.Date : null;
            item.WarrantyPhone = WarrantyPhoneBox.Text.Trim();
            item.ManufacturerPhone = ManufacturerPhoneBox.Text.Trim();
            item.WarrantyWebsite = WebsiteBox.Text.Trim();
            item.WarrantyInfo = InfoBox.Text;
        }

        /// <summary>Everything in the boxes as one piece of text, for spotting unsaved changes.</summary>
        public string Snapshot() => string.Join("\u0001",
            ExpiresPicker.Checked ? ExpiresPicker.Value.ToString("yyyy-MM-dd") : "",
            WarrantyPhoneBox.Text, ManufacturerPhoneBox.Text, WebsiteBox.Text, InfoBox.Text);

        private void ExpiresPicker_ValueChanged(object? sender, EventArgs e) => UpdateExpiryStatus();

        /// <summary>Shows e.g. "Expires in 45 days" (green) or "Expired 3 months ago" (red).</summary>
        private void UpdateExpiryStatus()
        {
            if (!ExpiresPicker.Checked)
            {
                ExpiryStatusLabel.Text = "";
                return;
            }

            int days = (ExpiresPicker.Value.Date - DateTime.Today).Days;
            if (days < 0)
            {
                ExpiryStatusLabel.Text = "Expired " + HowLong(-days) + " ago";
                ExpiryStatusLabel.ForeColor = Color.Firebrick;
            }
            else if (days == 0)
            {
                ExpiryStatusLabel.Text = "Expires today";
                ExpiryStatusLabel.ForeColor = Color.DarkOrange;
            }
            else
            {
                ExpiryStatusLabel.Text = "Expires in " + HowLong(days);
                ExpiryStatusLabel.ForeColor = days <= 60 ? Color.DarkOrange : Color.ForestGreen;
            }
        }

        private static string HowLong(int days)
        {
            if (days < 60) return days == 1 ? "1 day" : $"{days} days";
            if (days < 730) return $"{days / 30} months";
            return $"{days / 365} years";
        }

        private void OpenWebsiteBtn_Click(object? sender, EventArgs e)
        {
            string address = WebsiteBox.Text.Trim();
            if (address == "") return;
            if (!address.Contains("://")) address = "https://" + address;

            // Only open real web addresses in the browser.
            if (!Uri.TryCreate(address, UriKind.Absolute, out Uri? uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                MessageBox.Show("That doesn't look like a web address.", "Open Website",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
        }
    }
}
