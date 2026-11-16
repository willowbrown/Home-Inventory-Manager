using System.Data.SQLite;
using System.Drawing.Imaging;
using System.Globalization;
using System.Net;
using System.Text;

namespace Home_Inventory_Manager
{
    /// <summary>
    /// Makes the inventory report as a web page (.html). It opens in your web browser,
    /// where you can print it or choose "Save as PDF" (handy for your insurance company).
    /// Each item's first photo is included as a small picture inside the file,
    /// so the report is one self-contained file you can email.
    /// </summary>
    internal static class InventoryReport
    {
        private const int ThumbSize = 110;   // pixels

        private class Row
        {
            public long ID;
            public string Group = "", Description = "", Brand = "", Model = "", Serial = "", Condition = "";
            public DateTime? Purchased, WarrantyExpires;
            public decimal? Price, Value, Replacement;
        }

        /// <param name="residenceId">the property to report on</param>
        /// <param name="groupBy">"Category" or "Location"</param>
        /// <param name="filterValue">only items with this category/location, or null for all items</param>
        /// <param name="includePhotos">put each item's first photo in the report</param>
        public static string Build(long residenceId, string groupBy, string? filterValue, bool includePhotos)
        {
            if (groupBy != "Category" && groupBy != "Location")
                throw new ArgumentException("groupBy must be Category or Location");

            var rows = LoadRows(residenceId, groupBy, filterValue);
            var sb = new StringBuilder();
            string H(string? s) => WebUtility.HtmlEncode(s ?? "");
            string Money(decimal? m) => m?.ToString("C", CultureInfo.CurrentCulture) ?? "";
            string Date(DateTime? d) => d?.ToShortDateString() ?? "";

            sb.Append("<!DOCTYPE html><html><head><meta charset=\"utf-8\"><title>Home Inventory Report</title><style>")
              .Append("body{font-family:Segoe UI,Arial,sans-serif;font-size:10pt;color:#222;margin:24px}")
              .Append("h1{margin:0 0 2px;font-size:20pt} .sub{color:#666;margin-bottom:14px}")
              .Append(".totals{display:flex;gap:24px;flex-wrap:wrap;border:1px solid #ccc;padding:10px 14px;margin:10px 0 18px;background:#f6f8fa}")
              .Append(".totals div b{display:block;font-size:13pt}")
              .Append("h2{font-size:13pt;margin:22px 0 6px;border-bottom:2px solid #446;padding-bottom:3px}")
              .Append("table{width:100%;border-collapse:collapse} th,td{border:1px solid #ccc;padding:4px 6px;vertical-align:top;text-align:left}")
              .Append("th{background:#e8ecf2} td.n,th.n{text-align:right;white-space:nowrap} tr{page-break-inside:avoid}")
              .Append("tfoot td{font-weight:bold;background:#f6f8fa} img{max-width:" + ThumbSize + "px;max-height:" + ThumbSize + "px}")
              .Append(".expired{color:#b22222} .note{color:#666;margin-top:24px;font-size:9pt}")
              .Append("@media print{body{margin:0} thead{display:table-header-group}}")
              .Append("</style></head><body>");

            // Heading with the home's address
            var (propertyName, address) = LoadProperty(residenceId);
            sb.Append("<h1>Home Inventory").Append(propertyName != "" ? " &ndash; " + H(propertyName) : "")
              .Append("</h1><div class=\"sub\">");
            if (address != "") sb.Append(H(address)).Append("<br>");
            sb.Append("Report made ").Append(H(DateTime.Now.ToString("f")));
            if (filterValue != null) sb.Append(" &middot; ").Append(H(groupBy)).Append(": ").Append(H(filterValue));
            sb.Append("</div>");

            // Overall totals
            sb.Append("<div class=\"totals\">")
              .Append("<div>Items<b>").Append(rows.Count).Append("</b></div>")
              .Append("<div>Total paid<b>").Append(H(Money(rows.Sum(r => r.Price ?? 0)))).Append("</b></div>")
              .Append("<div>Current value<b>").Append(H(Money(rows.Sum(r => r.Value ?? 0)))).Append("</b></div>")
              .Append("<div>Replacement value<b>").Append(H(Money(rows.Sum(r => r.Replacement ?? 0)))).Append("</b></div>")
              .Append("</div>");

            if (rows.Count == 0)
                sb.Append("<p>No items to show.</p>");

            // One table per category/location
            foreach (var group in rows.GroupBy(r => r.Group))
            {
                string title = group.Key == "" ? $"(No {groupBy.ToLowerInvariant()})" : group.Key;
                sb.Append("<h2>").Append(H(title)).Append("</h2><table><thead><tr>");
                if (includePhotos) sb.Append("<th>Photo</th>");
                sb.Append("<th>Item</th><th>Brand / Model</th><th>Serial No.</th><th>Condition</th><th>Purchased</th>")
                  .Append("<th class=\"n\">Paid</th><th class=\"n\">Value now</th><th class=\"n\">Replacement</th><th>Warranty ends</th>")
                  .Append("</tr></thead><tbody>");

                foreach (var r in group)
                {
                    sb.Append("<tr>");
                    if (includePhotos)
                    {
                        string? img = ThumbnailDataUrl(r.ID);
                        sb.Append("<td>").Append(img == null ? "" : $"<img src=\"{img}\" alt=\"\">").Append("</td>");
                    }
                    string brandModel = string.Join(" ", new[] { r.Brand, r.Model }.Where(s => s != ""));
                    bool expired = r.WarrantyExpires != null && r.WarrantyExpires < DateTime.Today;
                    sb.Append("<td>").Append(H(r.Description)).Append("</td>")
                      .Append("<td>").Append(H(brandModel)).Append("</td>")
                      .Append("<td>").Append(H(r.Serial)).Append("</td>")
                      .Append("<td>").Append(H(r.Condition)).Append("</td>")
                      .Append("<td>").Append(H(Date(r.Purchased))).Append("</td>")
                      .Append("<td class=\"n\">").Append(H(Money(r.Price))).Append("</td>")
                      .Append("<td class=\"n\">").Append(H(Money(r.Value))).Append("</td>")
                      .Append("<td class=\"n\">").Append(H(Money(r.Replacement))).Append("</td>")
                      .Append(expired ? "<td class=\"expired\">" : "<td>")
                      .Append(H(Date(r.WarrantyExpires))).Append(expired ? " (expired)" : "").Append("</td>")
                      .Append("</tr>");
                }

                int labelCols = includePhotos ? 6 : 5;
                sb.Append("</tbody><tfoot><tr><td colspan=\"").Append(labelCols).Append("\">")
                  .Append(group.Count()).Append(group.Count() == 1 ? " item" : " items").Append("</td>")
                  .Append("<td class=\"n\">").Append(H(Money(group.Sum(r => r.Price ?? 0)))).Append("</td>")
                  .Append("<td class=\"n\">").Append(H(Money(group.Sum(r => r.Value ?? 0)))).Append("</td>")
                  .Append("<td class=\"n\">").Append(H(Money(group.Sum(r => r.Replacement ?? 0)))).Append("</td>")
                  .Append("<td></td></tr></tfoot></table>");
            }

            sb.Append("<p class=\"note\">Made with Home Inventory Manager. To print or make a PDF, use your browser's Print command (Ctrl+P).</p>")
              .Append("</body></html>");
            return sb.ToString();
        }

        private static List<Row> LoadRows(long residenceId, string groupBy, string? filterValue)
        {
            // groupBy has been checked above, so it's safe to put in the SQL.
            string sql = "SELECT ID, Description, Brand, Model, SerialNum, Condition, PurchasedDate, PurchasedPrice, " +
                         $"CurrentValue, ReplacementValue, WarrantyExpDate, {groupBy} AS GroupName FROM Inventory " +
                         "WHERE ResidenceID = @res";
            if (filterValue != null) sql += $" AND {groupBy} = @filter";
            sql += " ORDER BY CASE WHEN IFNULL(GroupName,'') = '' THEN 1 ELSE 0 END, GroupName COLLATE NOCASE, Description COLLATE NOCASE";

            var list = new List<Row>();
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@res", residenceId);
            if (filterValue != null) cmd.Parameters.AddWithValue("@filter", filterValue);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new Row
                {
                    ID = Convert.ToInt64(dr["ID"]),
                    Group = Text(dr["GroupName"]),
                    Description = Text(dr["Description"]),
                    Brand = Text(dr["Brand"]),
                    Model = Text(dr["Model"]),
                    Serial = Text(dr["SerialNum"]),
                    Condition = Text(dr["Condition"]),
                    Purchased = DateTime.TryParse(Text(dr["PurchasedDate"]), out var p) ? p : null,
                    WarrantyExpires = DateTime.TryParse(Text(dr["WarrantyExpDate"]), out var w) ? w : null,
                    Price = dr["PurchasedPrice"] == DBNull.Value ? null : Convert.ToDecimal(dr["PurchasedPrice"]),
                    Value = dr["CurrentValue"] == DBNull.Value ? null : Convert.ToDecimal(dr["CurrentValue"]),
                    Replacement = dr["ReplacementValue"] == DBNull.Value ? null : Convert.ToDecimal(dr["ReplacementValue"]),
                });
            }
            return list;
        }

        /// <summary>The property's name and its address on one line.</summary>
        private static (string Name, string Address) LoadProperty(long residenceId)
        {
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand(
                "SELECT PropertyName, StreetAddr, ApartNum, City, State, ZipCode FROM Residence WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", residenceId);
            using var dr = cmd.ExecuteReader();
            if (!dr.Read()) return ("", "");
            string street = Text(dr["StreetAddr"]);
            if (Text(dr["ApartNum"]) != "") street += " Apt " + Text(dr["ApartNum"]);
            string stateZip = (Text(dr["State"]) + " " + Text(dr["ZipCode"])).Trim();
            // e.g. "12 Oak St Apt 4, Springfield, IL 62701"
            string address = string.Join(", ", new[] { street, Text(dr["City"]), stateZip }.Where(s => s.Trim() != ""));
            return (Text(dr["PropertyName"]), address);
        }

        /// <summary>The item's first photo, shrunk, as text that can sit inside the web page.</summary>
        private static string? ThumbnailDataUrl(long itemId)
        {
            var ids = ItemPhotos.GetPhotoIds(itemId);
            if (ids.Count == 0) return null;
            using var photo = ItemPhotos.Load(ids[0]);
            if (photo == null) return null;

            double scale = Math.Min(1.0, (double)(ThumbSize * 2) / Math.Max(photo.Width, photo.Height));  // 2x for sharp printing
            int w = Math.Max(1, (int)(photo.Width * scale)), h = Math.Max(1, (int)(photo.Height * scale));
            using var thumb = new Bitmap(w, h);
            using (var g = Graphics.FromImage(thumb))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(photo, 0, 0, w, h);
            }
            using var ms = new MemoryStream();
            thumb.Save(ms, ImageFormat.Jpeg);
            return "data:image/jpeg;base64," + Convert.ToBase64String(ms.ToArray());
        }

        private static string Text(object v) => v == DBNull.Value ? "" : v.ToString() ?? "";
    }
}
