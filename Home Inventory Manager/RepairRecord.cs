using System.Data.SQLite;
using System.Globalization;

namespace Home_Inventory_Manager
{
    /// <summary>
    /// One repair or service visit for an inventory item (a row in the MaintRep table).
    /// </summary>
    internal class RepairRecord
    {
        public long? ID { get; set; }                 // null = new, not saved yet
        public long ItemID { get; set; }
        public DateTime? DateOfProblem { get; set; }
        public DateTime? DateOfRepair { get; set; }  // null = not repaired yet
        public string Problem { get; set; } = "";
        public string ServiceDone { get; set; } = "";
        public decimal? MaterialCost { get; set; }
        public decimal? LaborCost { get; set; }

        public decimal TotalCost => (MaterialCost ?? 0) + (LaborCost ?? 0);

        /// <summary>All repairs for an item, newest problem first.</summary>
        public static List<RepairRecord> ForItem(long itemId)
        {
            var list = new List<RepairRecord>();
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand(
                "SELECT * FROM MaintRep WHERE ItemID = @item ORDER BY DateOfProblem DESC, ID DESC", conn);
            cmd.Parameters.AddWithValue("@item", itemId);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new RepairRecord
                {
                    ID = Convert.ToInt64(dr["ID"]),
                    ItemID = itemId,
                    DateOfProblem = ReadDate(dr["DateOfProblem"]),
                    DateOfRepair = ReadDate(dr["DateOfRepair"]),
                    Problem = Text(dr["SummaryOfProblem"]),
                    ServiceDone = Text(dr["ServiceSummary"]),
                    MaterialCost = ReadMoney(dr["MaterialCost"]),
                    LaborCost = ReadMoney(dr["LaborCost"]),
                });
            }
            return list;
        }

        public void Save()
        {
            string sql = ID == null
                ? "INSERT INTO MaintRep (ItemID, DateOfProblem, DateOfRepair, SummaryOfProblem, ServiceSummary, " +
                  "MaterialCost, LaborCost) VALUES (@item, @prob, @rep, @summary, @service, @mat, @lab); " +
                  "SELECT last_insert_rowid();"
                : "UPDATE MaintRep SET DateOfProblem = @prob, DateOfRepair = @rep, SummaryOfProblem = @summary, " +
                  "ServiceSummary = @service, MaterialCost = @mat, LaborCost = @lab WHERE ID = @id";

            using var conn = Database.Open();
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@item", ItemID);
            cmd.Parameters.AddWithValue("@prob", DateText(DateOfProblem));
            cmd.Parameters.AddWithValue("@rep", DateText(DateOfRepair));
            cmd.Parameters.AddWithValue("@summary", Problem);
            cmd.Parameters.AddWithValue("@service", ServiceDone);
            // Costs are stored as plain text like "125.50" (the columns are text columns).
            cmd.Parameters.AddWithValue("@mat", MoneyText(MaterialCost));
            cmd.Parameters.AddWithValue("@lab", MoneyText(LaborCost));

            if (ID == null)
                ID = Convert.ToInt64(cmd.ExecuteScalar());
            else
            {
                cmd.Parameters.AddWithValue("@id", ID);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Delete(long id)
        {
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand("DELETE FROM MaintRep WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public static void DeleteAllForItem(SQLiteConnection conn, SQLiteTransaction tx, long itemId)
        {
            using var cmd = new SQLiteCommand("DELETE FROM MaintRep WHERE ItemID = @item", conn, tx);
            cmd.Parameters.AddWithValue("@item", itemId);
            cmd.ExecuteNonQuery();
        }

        private static string Text(object v) => v == DBNull.Value ? "" : v.ToString() ?? "";

        private static object DateText(DateTime? d) => d?.ToString("yyyy-MM-dd") ?? (object)DBNull.Value;

        private static DateTime? ReadDate(object v) =>
            DateTime.TryParse(Text(v), CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;

        private static object MoneyText(decimal? m) =>
            m?.ToString(CultureInfo.InvariantCulture) ?? (object)DBNull.Value;

        private static decimal? ReadMoney(object v) =>
            decimal.TryParse(Text(v), NumberStyles.Number, CultureInfo.InvariantCulture, out var m) ? m : null;
    }
}
