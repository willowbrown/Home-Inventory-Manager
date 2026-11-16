using System.Data.SQLite;

namespace Home_Inventory_Manager
{
    /// <summary>
    /// One thing you own (a row in the Inventory table), plus the code to
    /// load, save and delete it. All SQL here uses parameters (@name), never
    /// text glued into the query.
    /// </summary>
    internal class InventoryItem
    {
        public long? ID { get; set; }               // null = new item, not saved yet
        public long ResidenceID { get; set; }       // which property the item belongs to
        public string Description { get; set; } = "";
        public string Category { get; set; } = "";
        public string Location { get; set; } = "";
        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";
        public string SerialNum { get; set; } = "";
        public string Condition { get; set; } = "";
        public string Status { get; set; } = "";
        public string PurchasedAt { get; set; } = "";
        public DateTime? PurchasedDate { get; set; }
        public decimal? PurchasedPrice { get; set; }
        public decimal? CurrentValue { get; set; }
        public decimal? ReplacementValue { get; set; }
        public string AdditionalNotes { get; set; } = "";

        // Warranty/Insurance tab
        public string ManufacturerPhone { get; set; } = "";
        public string WarrantyPhone { get; set; } = "";
        public string WarrantyWebsite { get; set; } = "";   // column is spelled "WarranyWebsite" in the database
        public DateTime? WarrantyExpDate { get; set; }
        public string WarrantyInfo { get; set; } = "";

        public static InventoryItem? Load(long id)
        {
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand("SELECT * FROM Inventory WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var dr = cmd.ExecuteReader();
            if (!dr.Read()) return null;

            return new InventoryItem
            {
                ID = id,
                ResidenceID = dr["ResidenceID"] == DBNull.Value ? 0 : Convert.ToInt64(dr["ResidenceID"]),
                Description = Text(dr["Description"]),
                Category = Text(dr["Category"]),
                Location = Text(dr["Location"]),
                Brand = Text(dr["Brand"]),
                Model = Text(dr["Model"]),
                SerialNum = Text(dr["SerialNum"]),
                Condition = Text(dr["Condition"]),
                Status = Text(dr["Status"]),
                PurchasedAt = Text(dr["PurchasedAt"]),
                PurchasedDate = DateTime.TryParse(Text(dr["PurchasedDate"]), out var d) ? d : null,
                PurchasedPrice = Money(dr["PurchasedPrice"]),
                CurrentValue = Money(dr["CurrentValue"]),
                ReplacementValue = Money(dr["ReplacementValue"]),
                AdditionalNotes = Text(dr["AdditionalNotes"]),
                ManufacturerPhone = Text(dr["MfrPhone"]),
                WarrantyPhone = Text(dr["WarrantyPhone"]),
                WarrantyWebsite = Text(dr["WarranyWebsite"]),
                WarrantyExpDate = DateTime.TryParse(Text(dr["WarrantyExpDate"]), out var w) ? w : null,
                WarrantyInfo = Text(dr["WarrantyInfo"]),
            };
        }

        /// <summary>Adds the item if it's new, otherwise updates it. Sets ID after adding.</summary>
        public void Save()
        {
            using var conn = Database.Open();
            using var tx = conn.BeginTransaction();

            string sql = ID == null
                ? "INSERT INTO Inventory (ResidenceID, Description, Category, Location, Brand, Model, SerialNum, " +
                  "Condition, Status, PurchasedAt, PurchasedDate, PurchasedPrice, CurrentValue, " +
                  "ReplacementValue, AdditionalNotes, MfrPhone, WarrantyPhone, WarranyWebsite, " +
                  "WarrantyExpDate, WarrantyInfo) VALUES (@res, @desc, @cat, @loc, @brand, @model, @serial, " +
                  "@cond, @status, @at, @date, @price, @value, @repl, @notes, @mphone, @wphone, @wweb, " +
                  "@wexp, @winfo); SELECT last_insert_rowid();"
                : "UPDATE Inventory SET Description = @desc, Category = @cat, Location = @loc, Brand = @brand, " +
                  "Model = @model, SerialNum = @serial, Condition = @cond, Status = @status, PurchasedAt = @at, " +
                  "PurchasedDate = @date, PurchasedPrice = @price, CurrentValue = @value, " +
                  "ReplacementValue = @repl, AdditionalNotes = @notes, MfrPhone = @mphone, " +
                  "WarrantyPhone = @wphone, WarranyWebsite = @wweb, WarrantyExpDate = @wexp, " +
                  "WarrantyInfo = @winfo WHERE ID = @id";

            using (var cmd = new SQLiteCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@desc", Description);
                cmd.Parameters.AddWithValue("@cat", Category);
                cmd.Parameters.AddWithValue("@loc", Location);
                cmd.Parameters.AddWithValue("@brand", Brand);
                cmd.Parameters.AddWithValue("@model", Model);
                cmd.Parameters.AddWithValue("@serial", SerialNum);
                cmd.Parameters.AddWithValue("@cond", Condition);
                cmd.Parameters.AddWithValue("@status", Status);
                cmd.Parameters.AddWithValue("@at", PurchasedAt);
                cmd.Parameters.AddWithValue("@date", PurchasedDate?.ToString("yyyy-MM-dd") ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@price", PurchasedPrice ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@value", CurrentValue ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@repl", ReplacementValue ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@notes", AdditionalNotes);
                cmd.Parameters.AddWithValue("@mphone", ManufacturerPhone);   // saved in the MfrPhone text column
                cmd.Parameters.AddWithValue("@wphone", WarrantyPhone);
                cmd.Parameters.AddWithValue("@wweb", WarrantyWebsite);
                cmd.Parameters.AddWithValue("@wexp", WarrantyExpDate?.ToString("yyyy-MM-dd") ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@winfo", WarrantyInfo);
                cmd.Parameters.AddWithValue("@res", ResidenceID);    // only used when adding

                if (ID == null)
                    ID = Convert.ToInt64(cmd.ExecuteScalar());
                else
                {
                    cmd.Parameters.AddWithValue("@id", ID);
                    cmd.ExecuteNonQuery();
                }
            }

            // A category or location typed in for the first time is added to its list.
            AddToList(conn, tx, "Categories", "Category", Category);
            AddToList(conn, tx, "Locations", "Location", Location);

            tx.Commit();
        }

        /// <summary>
        /// Moves an item to another property. Its photos, repairs and attached files
        /// belong to the item, so they move with it automatically.
        /// </summary>
        public static void MoveToProperty(long id, long residenceId)
        {
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand("UPDATE Inventory SET ResidenceID = @res WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@res", residenceId);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public static void Delete(long id)
        {
            using var conn = Database.Open();
            using var tx = conn.BeginTransaction();
            ItemPhotos.DeleteAllForItem(conn, tx, id);     // its photos go too
            RepairRecord.DeleteAllForItem(conn, tx, id);   // and its repair history
            ItemFiles.DeleteAllForItem(conn, tx, id);      // and its attached files
            using (var cmd = new SQLiteCommand("DELETE FROM Inventory WHERE ID = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            tx.Commit();
        }

        // table/column are fixed names from this file, never user input.
        private static void AddToList(SQLiteConnection conn, SQLiteTransaction tx, string table, string column, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            using var cmd = new SQLiteCommand($"INSERT OR IGNORE INTO {table} ({column}) VALUES (@v)", conn, tx);
            cmd.Parameters.AddWithValue("@v", value);
            cmd.ExecuteNonQuery();
        }

        private static string Text(object value) =>
            value == DBNull.Value ? "" : value.ToString() ?? "";

        private static decimal? Money(object value) =>
            value == DBNull.Value ? null : Convert.ToDecimal(value);
    }
}
