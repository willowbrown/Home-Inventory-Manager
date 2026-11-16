using System.Data.SQLite;
using System.Diagnostics;

namespace Home_Inventory_Manager
{
    /// <summary>
    /// Files attached to an item (receipts, manuals, warranty papers...).
    /// A copy of each file is stored inside the database (ItemFiles table), so the
    /// attachment still works if the original is moved or deleted, and backing up
    /// the database backs up the files too.
    /// </summary>
    internal static class ItemFiles
    {
        /// <summary>Files bigger than this are refused, to keep the database a sensible size.</summary>
        public const long MaxBytes = 50L * 1024 * 1024;     // 50 MB

        internal record FileInfoRow(long ID, string FileName, DateTime? Added, long Size);

        /// <summary>The files attached to an item (name, date, size - not the contents).</summary>
        public static List<FileInfoRow> ForItem(long itemId)
        {
            var list = new List<FileInfoRow>();
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand(
                "SELECT ID, FileName, AddedDate, length(Data) FROM ItemFiles WHERE ItemID = @item " +
                "ORDER BY FileName COLLATE NOCASE", conn);
            cmd.Parameters.AddWithValue("@item", itemId);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DateTime? added = DateTime.TryParse(dr["AddedDate"]?.ToString(), out var d) ? d : null;
                list.Add(new FileInfoRow(dr.GetInt64(0), dr.GetString(1), added, dr.GetInt64(3)));
            }
            return list;
        }

        /// <summary>Copies a file into the database for an item. Returns the new ID.</summary>
        public static long Add(long itemId, string path)
        {
            var info = new FileInfo(path);
            if (info.Length > MaxBytes)
                throw new InvalidOperationException(
                    $"{info.Name} is {SizeText(info.Length)}. Files over {SizeText(MaxBytes)} can't be attached.");

            byte[] data = File.ReadAllBytes(path);
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand(
                "INSERT INTO ItemFiles (ItemID, FileName, AddedDate, Data) VALUES (@item, @name, @added, @data); " +
                "SELECT last_insert_rowid();", conn);
            cmd.Parameters.AddWithValue("@item", itemId);
            cmd.Parameters.AddWithValue("@name", info.Name);
            cmd.Parameters.AddWithValue("@added", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            cmd.Parameters.Add("@data", System.Data.DbType.Binary).Value = data;
            return Convert.ToInt64(cmd.ExecuteScalar());
        }

        /// <summary>Writes the stored file out to the given path.</summary>
        public static void SaveCopy(long fileId, string destination)
        {
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand("SELECT Data FROM ItemFiles WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", fileId);
            if (cmd.ExecuteScalar() is not byte[] data)
                throw new InvalidOperationException("That file is no longer in the database.");
            File.WriteAllBytes(destination, data);
        }

        /// <summary>
        /// Opens the file in its usual program (PDF reader, Word, picture viewer...).
        /// A temporary copy is made in the Windows temp folder; the stored copy isn't changed.
        /// </summary>
        public static void Open(long fileId, string fileName)
        {
            string folder = Path.Combine(Path.GetTempPath(), "HomeInventoryManager", fileId.ToString());
            Directory.CreateDirectory(folder);
            string tempPath = Path.Combine(folder, Path.GetFileName(fileName));
            SaveCopy(fileId, tempPath);
            Process.Start(new ProcessStartInfo(tempPath) { UseShellExecute = true });
        }

        public static void Delete(long fileId)
        {
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand("DELETE FROM ItemFiles WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", fileId);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteAllForItem(SQLiteConnection conn, SQLiteTransaction tx, long itemId)
        {
            using var cmd = new SQLiteCommand("DELETE FROM ItemFiles WHERE ItemID = @item", conn, tx);
            cmd.Parameters.AddWithValue("@item", itemId);
            cmd.ExecuteNonQuery();
        }

        public static string SizeText(long bytes) =>
            bytes < 1024 ? $"{bytes} bytes"
            : bytes < 1024 * 1024 ? $"{bytes / 1024.0:0.#} KB"
            : $"{bytes / (1024.0 * 1024):0.#} MB";
    }
}
