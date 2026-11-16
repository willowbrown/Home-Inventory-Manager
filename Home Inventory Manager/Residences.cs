using System.Data.SQLite;

namespace Home_Inventory_Manager
{
    /// <summary>
    /// The list of properties (homes) in the inventory. Each one is a row in the Residence
    /// table with its own address, mortgage, appraisals and inventory items.
    /// </summary>
    internal static class Residences
    {
        internal record Property(long ID, string Name);

        /// <summary>All properties, sorted by name.</summary>
        public static List<Property> All()
        {
            var list = new List<Property>();
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand("SELECT ID, PropertyName FROM Residence ORDER BY PropertyName COLLATE NOCASE, ID", conn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
                list.Add(new Property(dr.GetInt64(0), dr["PropertyName"]?.ToString() ?? ""));
            return list;
        }

        /// <summary>
        /// Makes sure there's at least one property, and that every property has a name.
        /// (Called at start-up, and after "New File" empties the database.)
        /// </summary>
        public static void EnsureAtLeastOne(SQLiteConnection conn)
        {
            using (var count = new SQLiteCommand("SELECT COUNT(*) FROM Residence", conn))
            {
                if (Convert.ToInt64(count.ExecuteScalar()) == 0)
                {
                    using var add = new SQLiteCommand("INSERT INTO Residence (PropertyName) VALUES ('My Home')", conn);
                    add.ExecuteNonQuery();
                }
            }
            // A property without a name is called by its street address, or "My Home".
            using var name = new SQLiteCommand(
                "UPDATE Residence SET PropertyName = COALESCE(NULLIF(TRIM(StreetAddr), ''), 'My Home') " +
                "WHERE PropertyName IS NULL OR TRIM(PropertyName) = ''", conn);
            name.ExecuteNonQuery();
        }

        public static bool NameExists(string name, long? exceptId = null)
        {
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand(
                "SELECT COUNT(*) FROM Residence WHERE PropertyName = @n COLLATE NOCASE AND ID <> @except", conn);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@except", exceptId ?? -1);
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }

        /// <summary>Adds a new, empty property. Returns its ID.</summary>
        public static long Add(string name)
        {
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand(
                "INSERT INTO Residence (PropertyName) VALUES (@n); SELECT last_insert_rowid();", conn);
            cmd.Parameters.AddWithValue("@n", name);
            return Convert.ToInt64(cmd.ExecuteScalar());
        }

        public static void Rename(long id, string name)
        {
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand("UPDATE Residence SET PropertyName = @n WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        /// <summary>How many items and appraisals a property has (for the delete warning).</summary>
        public static (long Items, long Appraisals) Counts(long id)
        {
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand(
                "SELECT (SELECT COUNT(*) FROM Inventory WHERE ResidenceID = @id), " +
                "(SELECT COUNT(*) FROM Appraisals WHERE ResidenceID = @id)", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var dr = cmd.ExecuteReader();
            dr.Read();
            return (dr.GetInt64(0), dr.GetInt64(1));
        }

        /// <summary>
        /// Deletes a property with all its items (and their photos, repairs and files)
        /// and appraisals, all in one go.
        /// </summary>
        public static void Delete(long id)
        {
            using var conn = Database.Open();
            using var tx = conn.BeginTransaction();

            var itemIds = new List<long>();
            using (var cmd = new SQLiteCommand("SELECT ID FROM Inventory WHERE ResidenceID = @id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using var dr = cmd.ExecuteReader();
                while (dr.Read()) itemIds.Add(dr.GetInt64(0));
            }
            foreach (long itemId in itemIds)
            {
                ItemPhotos.DeleteAllForItem(conn, tx, itemId);
                RepairRecord.DeleteAllForItem(conn, tx, itemId);
                ItemFiles.DeleteAllForItem(conn, tx, itemId);
            }
            foreach (string sql in new[]
            {
                "DELETE FROM Inventory WHERE ResidenceID = @id",
                "DELETE FROM Appraisals WHERE ResidenceID = @id",
                "DELETE FROM Residence WHERE ID = @id",
            })
            {
                using var cmd = new SQLiteCommand(sql, conn, tx);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            tx.Commit();
        }

        // Remembers which property was open last time, so the app reopens on it.
        private static readonly string LastUsedFile = Path.Combine(Database.Folder, "last-property.txt");

        public static long? LastUsed()
        {
            try
            {
                return File.Exists(LastUsedFile) && long.TryParse(File.ReadAllText(LastUsedFile), out long id) ? id : null;
            }
            catch (IOException)
            {
                return null;
            }
        }

        public static void SetLastUsed(long id)
        {
            try { File.WriteAllText(LastUsedFile, id.ToString()); }
            catch (IOException) { /* not important */ }
        }
    }
}
