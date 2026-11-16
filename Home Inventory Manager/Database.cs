using System.Data.SQLite;

namespace Home_Inventory_Manager
{
    /// <summary>
    /// One place for everything about where the database lives and how to open it.
    /// The database is kept in %LOCALAPPDATA%\HomeInventoryManager so that
    /// reinstalling or updating the app (e.g. with ClickOnce) never wipes your data.
    /// </summary>
    internal static class Database
    {
        public static readonly string Folder =
            // For testing only: setting HOMEINVENTORY_DATA_DIR points the app at a different
            // folder, so tests never touch your real data. Normally it isn't set.
            Environment.GetEnvironmentVariable("HOMEINVENTORY_DATA_DIR") is { Length: > 0 } testFolder
                ? testFolder
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "HomeInventoryManager");

        public static readonly string FilePath = Path.Combine(Folder, "NewInventory.db");

        // Where older versions of this app kept the database.
        private static readonly string OldFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments),
            "NewInventory.db");

        public static string ConnectionString => $"Data Source={FilePath};Version=3;";

        /// <summary>Opens a new connection. Always use it inside a "using" block.</summary>
        public static SQLiteConnection Open()
        {
            var conn = new SQLiteConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        /// <summary>
        /// Called once at startup. Makes the folder, brings over an old database
        /// if there is one (copy only - the old file is left alone), and makes sure
        /// every table exists. Safe to run every time.
        /// </summary>
        public static void EnsureCreated()
        {
            Directory.CreateDirectory(Folder);

            if (!File.Exists(FilePath) && File.Exists(OldFilePath))
                File.Copy(OldFilePath, FilePath);

            if (!File.Exists(FilePath))
                SQLiteConnection.CreateFile(FilePath);

            string[] tables =
            {
                "CREATE TABLE IF NOT EXISTS Residence (" +
                "ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "StreetAddr VARCHAR(255) NULL, " +
                "ApartNum VARCHAR(255) NULL, " +
                "City VARCHAR(255) NULL, " +
                "State VARCHAR(255) NULL, " +
                "ZipCode VARCHAR(255) NULL, " +
                "Phone VARCHAR(255) NULL, " +
                "YearBuilt VARCHAR(255) NULL, " +
                "InteriorArea VARCHAR(255) NULL, " +
                "LotArea VARCHAR(255) NULL, " +
                "Bedrooms INTEGER NULL, " +
                "Bathrooms INTEGER NULL, " +
                "Garage VARCHAR(255) NULL, " +
                "Mortgage TEXT NULL, " +
                "Insurance TEXT NULL, " +
                "Notes TEXT NULL, " +
                "Warranty TEXT NULL);",

                "CREATE TABLE IF NOT EXISTS Inventory (" +
                "ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "Description VARCHAR(255) NULL, " +
                "Category VARCHAR(255) NULL, " +
                "Location VARCHAR(255) NULL, " +
                "Brand VARCHAR(255) NULL, " +
                "Model VARCHAR(255) NULL, " +
                "SerialNum VARCHAR(255) NULL, " +
                "Condition VARCHAR(255) NULL, " +
                "Status VARCHAR(255) NULL, " +
                "PurchasedAt VARCHAR(255) NULL, " +
                "PurchasedDate VARCHAR(255) NULL, " +
                "PurchasedPrice REAL NULL, " +
                "CurrentValue REAL NULL, " +
                "ReplacementValue REAL NULL, " +
                "ManufacturerPhone INTEGER NULL, " +
                "FileAttachments VARCHAR(255) NULL, " +
                "InventoryImageID Integer NULL, " +
                "InventoryImage BLOB NULL, " +
                "AdditionalNotes TEXT NULL, " +
                "WarrantyPhone VARCHAR(255) NULL, " +
                "WarranyWebsite VARCHAR(512) NULL, " +
                "WarrantyExpDate VARCHAR(255) NULL, " +
                "WarrantyInfo TEXT NULL, " +
                "ImageID INTEGER, " +
                "FOREIGN KEY (ImageID) REFERENCES Images(ImageID) ON DELETE CASCADE)",

                "CREATE TABLE IF NOT EXISTS Appraisals (" +
                "ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "DateOfAppraisal VARCHAR(255) NULL, Amount VARCHAR(255) NULL);",

                "CREATE TABLE IF NOT EXISTS MaintRep (" +
                "ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "DateOfProblem VARCHAR(255) NULL, " +
                "DateOfRepair VARCHAR(255) NULL, " +
                "SummaryOfProblem VARCHAR(255) NULL, " +
                "ServiceSummary VARCHAR(255) NULL, " +
                "MaterialCost VARCHAR(255) NULL, " +
                "LaborCost VARCHAR(255) NULL);",

                "CREATE TABLE IF NOT EXISTS Categories (" +
                "ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "Category VARCHAR(255) NULL UNIQUE);",

                "CREATE TABLE IF NOT EXISTS Locations (" +
                "ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "Location VARCHAR(255) NULL UNIQUE);",

                "CREATE TABLE IF NOT EXISTS InventoryImages (" +
                "ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "ImageID INTEGER NULL, " +
                "Image BLOB NULL);",

                // Receipts, manuals etc. attached to an item (File Attachments tab).
                "CREATE TABLE IF NOT EXISTS ItemFiles (" +
                "ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "ItemID INTEGER NOT NULL, " +
                "FileName TEXT NOT NULL, " +
                "AddedDate TEXT NULL, " +
                "Data BLOB NOT NULL);",
            };

            using var conn = Open();
            foreach (string sql in tables)
            {
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }

            // Columns added after the first version. Older databases get them added here.
            // (ManufacturerPhone was created as INTEGER, which turns "800-555-0199" into 800,
            //  so phone numbers go in this text column instead.)
            AddColumnIfMissing(conn, "Inventory", "MfrPhone", "TEXT NULL");
            // Which inventory item a repair belongs to (the original MaintRep table had no link).
            AddColumnIfMissing(conn, "MaintRep", "ItemID", "INTEGER NULL");

            // Multiple properties: each Residence row is one property (house, flat, cabin...).
            // Items and appraisals say which property they belong to.
            AddColumnIfMissing(conn, "Residence", "PropertyName", "TEXT NULL");
            AddColumnIfMissing(conn, "Inventory", "ResidenceID", "INTEGER NULL");
            AddColumnIfMissing(conn, "Appraisals", "ResidenceID", "INTEGER NULL");
            Residences.EnsureAtLeastOne(conn);
            // Anything from before properties existed goes to the first property.
            foreach (string table in new[] { "Inventory", "Appraisals" })
            {
                using var move = new SQLiteCommand(
                    $"UPDATE {table} SET ResidenceID = (SELECT MIN(ID) FROM Residence) WHERE ResidenceID IS NULL", conn);
                move.ExecuteNonQuery();
            }
        }

        // table/column/type are fixed names from this file, never user input.
        private static void AddColumnIfMissing(SQLiteConnection conn, string table, string column, string type)
        {
            using (var check = new SQLiteCommand($"PRAGMA table_info({table})", conn))
            using (var dr = check.ExecuteReader())
            {
                while (dr.Read())
                    if (string.Equals(dr["name"].ToString(), column, StringComparison.OrdinalIgnoreCase))
                        return;
            }
            using var add = new SQLiteCommand($"ALTER TABLE {table} ADD COLUMN {column} {type}", conn);
            add.ExecuteNonQuery();
        }
    }
}
