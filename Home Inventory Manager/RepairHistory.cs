namespace Home_Inventory_Manager
{
    /// <summary>
    /// The list of repairs on the Inventory > Maintenance/Repair History tab.
    /// You can open this in the Visual Studio designer to move things around.
    /// </summary>
    public partial class RepairHistory : UserControl
    {
        private long? itemId;    // the item whose repairs are shown (null = none / not saved yet)

        /// <summary>
        /// Set by the main form. Called when you add a repair to an item that isn't saved
        /// yet; it should save the item and return its ID (or null if it couldn't).
        /// </summary>
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Func<long?>? SaveItemFirst { get; set; }   // (the two lines above keep it out of the designer)

        public RepairHistory()
        {
            InitializeComponent();
        }

        /// <summary>Shows the repairs for an item (null clears the list).</summary>
        public void ShowItem(long? itemId)
        {
            this.itemId = itemId;
            Reload();
        }

        private void Reload(long? selectRepairId = null)
        {
            RepairGrid.Rows.Clear();
            var repairs = itemId == null ? new List<RepairRecord>() : RepairRecord.ForItem(itemId.Value);

            foreach (var r in repairs)
            {
                int i = RepairGrid.Rows.Add(
                    r.DateOfProblem?.ToShortDateString() ?? "",
                    r.DateOfRepair?.ToShortDateString() ?? "Not fixed yet",
                    r.Problem,
                    r.ServiceDone.Replace("\r\n", " "),
                    r.MaterialCost == null && r.LaborCost == null ? "" : r.TotalCost.ToString("C"));
                RepairGrid.Rows[i].Tag = r;
                if (r.ID == selectRepairId)
                    RepairGrid.CurrentCell = RepairGrid.Rows[i].Cells[0];
            }

            decimal total = repairs.Sum(r => r.TotalCost);
            TotalLabel.Text = repairs.Count == 0
                ? "No repairs recorded"
                : $"{repairs.Count} repair{(repairs.Count == 1 ? "" : "s")}, total spent: {total:C}";

            EditRepairBtn.Enabled = DeleteRepairBtn.Enabled = repairs.Count > 0;
        }

        private RepairRecord? SelectedRepair => RepairGrid.CurrentRow?.Tag as RepairRecord;

        private void AddRepairBtn_Click(object? sender, EventArgs e)
        {
            if (itemId == null)
            {
                itemId = SaveItemFirst?.Invoke();
                if (itemId == null) return;     // item couldn't be saved (e.g. no description yet)
            }

            var record = new RepairRecord { ItemID = itemId.Value };
            using var form = new RepairForm(record);
            if (form.ShowDialog(this) == DialogResult.OK)
                Reload(record.ID);
        }

        private void EditRepairBtn_Click(object? sender, EventArgs e) => EditSelected();

        private void RepairGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) EditSelected();
        }

        private void EditSelected()
        {
            var record = SelectedRepair;
            if (record == null) return;
            using var form = new RepairForm(record);
            if (form.ShowDialog(this) == DialogResult.OK)   // Cancel changes nothing
                Reload(record.ID);
        }

        private void DeleteRepairBtn_Click(object? sender, EventArgs e)
        {
            var record = SelectedRepair;
            if (record?.ID == null) return;
            if (MessageBox.Show($"Delete the repair \"{record.Problem}\"?\n\nThis can't be undone.",
                    "Delete Repair", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            RepairRecord.Delete(record.ID.Value);
            Reload();
        }
    }
}
