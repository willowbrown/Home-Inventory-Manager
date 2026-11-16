using System.Data.SQLite;

namespace Home_Inventory_Manager
{
    /// <summary>
    /// Backing up and restoring the database. Everything (items, photos, attachments,
    /// repairs, the residence details) lives in that one file, so one backup covers it all.
    /// Uses SQLite's own backup feature, which makes a correct copy even while the app is open.
    /// </summary>
    internal static class DatabaseBackup
    {
        /// <summary>Safety copies made automatically before a restore go here.</summary>
        public static readonly string SafetyFolder = Path.Combine(Database.Folder, "Backups");

        private static readonly string LastBackupFile = Path.Combine(Database.Folder, "last-backup.txt");

        /// <summary>Copies the whole database to the given file (replacing it if it exists).</summary>
        public static void BackupTo(string destination)
        {
            string temp = destination + ".partial";
            if (File.Exists(temp)) File.Delete(temp);

            // Write to a temporary file first, so a failed backup never leaves a half-written file
            // with the real name.
            using (var source = Database.Open())
            using (var target = new SQLiteConnection($"Data Source={temp};Version=3;"))
            {
                target.Open();
                source.BackupDatabase(target, "main", "main", -1, null, 0);
            }
            SQLiteConnection.ClearAllPools();     // let go of the file so it can be renamed
            File.Move(temp, destination, overwrite: true);

            File.WriteAllText(LastBackupFile, DateTime.Now.ToString("o"));
        }

        /// <summary>When the last backup was made with this app, or null if never.</summary>
        public static DateTime? LastBackup()
        {
            try
            {
                return File.Exists(LastBackupFile) &&
                       DateTime.TryParse(File.ReadAllText(LastBackupFile), null,
                           System.Globalization.DateTimeStyles.RoundtripKind, out var d) ? d : null;
            }
            catch (IOException)
            {
                return null;
            }
        }

        /// <summary>
        /// Checks a file is a Home Inventory Manager database. Returns null if it's fine,
        /// otherwise a message saying what's wrong.
        /// </summary>
        public static string? CheckBackupFile(string path)
        {
            try
            {
                using var conn = new SQLiteConnection($"Data Source={path};Version=3;Read Only=True;");
                conn.Open();
                using var cmd = new SQLiteCommand(
                    "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name IN ('Inventory', 'Residence')", conn);
                return Convert.ToInt64(cmd.ExecuteScalar()) == 2
                    ? null
                    : "That file is a database, but not a Home Inventory Manager one.";
            }
            catch (SQLiteException)
            {
                return "That file isn't a Home Inventory Manager backup (it isn't a database file).";
            }
            finally
            {
                SQLiteConnection.ClearAllPools();
            }
        }

        /// <summary>
        /// "New File": backs up the current data into the Backups folder, then empties every
        /// table so the app starts like new. Returns the backup's path.
        /// </summary>
        public static string StartFresh()
        {
            Directory.CreateDirectory(SafetyFolder);
            string backup = Path.Combine(SafetyFolder, $"Before new file {DateTime.Now:yyyy-MM-dd HHmmss}.db");
            BackupTo(backup);

            using (var conn = Database.Open())
            {
                using (var tx = conn.BeginTransaction())
                {
                    var tables = new List<string>();
                    using (var list = new SQLiteCommand(
                        "SELECT name FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%'", conn, tx))
                    using (var dr = list.ExecuteReader())
                        while (dr.Read()) tables.Add(dr.GetString(0));

                    // Table names come from the database itself, not from the user.
                    foreach (string table in tables)
                    {
                        using var clear = new SQLiteCommand($"DELETE FROM \"{table}\"", conn, tx);
                        clear.ExecuteNonQuery();
                    }
                    // Start ID numbers from 1 again (this table exists because our tables use AUTOINCREMENT).
                    using (var reset = new SQLiteCommand("DELETE FROM sqlite_sequence", conn, tx))
                        reset.ExecuteNonQuery();
                    tx.Commit();
                }
                // Shrink the file now that the photos/attachments are gone.
                using var vacuum = new SQLiteCommand("VACUUM", conn);
                vacuum.ExecuteNonQuery();
            }
            SQLiteConnection.ClearAllPools();
            return backup;
        }

        /// <summary>
        /// Replaces the current data with the backup. A safety copy of the current data is
        /// made first; its path is returned so it can be shown to the user.
        /// </summary>
        public static string RestoreFrom(string backupPath)
        {
            Directory.CreateDirectory(SafetyFolder);
            string safetyCopy = Path.Combine(SafetyFolder, $"Before restore {DateTime.Now:yyyy-MM-dd HHmmss}.db");
            using (var current = Database.Open())
            using (var safety = new SQLiteConnection($"Data Source={safetyCopy};Version=3;"))
            {
                safety.Open();
                current.BackupDatabase(safety, "main", "main", -1, null, 0);
            }

            using (var source = new SQLiteConnection($"Data Source={backupPath};Version=3;Read Only=True;"))
            using (var current = Database.Open())
            {
                source.Open();
                source.BackupDatabase(current, "main", "main", -1, null, 0);
            }
            SQLiteConnection.ClearAllPools();

            // An older backup may be missing tables/columns added since; add them.
            Database.EnsureCreated();
            return safetyCopy;
        }
    }
}
