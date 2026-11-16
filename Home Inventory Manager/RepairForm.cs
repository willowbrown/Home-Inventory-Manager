namespace Home_Inventory_Manager
{
    /// <summary>The small window for adding or editing one repair.</summary>
    public partial class RepairForm : Form
    {
        private readonly RepairRecord record;

        internal RepairForm(RepairRecord record)
        {
            InitializeComponent();
            this.record = record;
            Text = record.ID == null ? "Add Repair" : "Edit Repair";

            ProblemDatePicker.Value = record.DateOfProblem ?? DateTime.Today;
            ProblemDatePicker.Checked = record.ID == null || record.DateOfProblem != null;
            RepairDatePicker.Value = record.DateOfRepair ?? DateTime.Today;
            RepairDatePicker.Checked = record.DateOfRepair != null;
            ProblemBox.Text = record.Problem;
            ServiceBox.Text = record.ServiceDone;
            MaterialsBox.Text = ItemDetails.FormatMoney(record.MaterialCost);
            LaborBox.Text = ItemDetails.FormatMoney(record.LaborCost);
        }

        private void OKBtn_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ProblemBox.Text))
            {
                MessageBox.Show("Please say briefly what was wrong.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ProblemBox.Focus();
                return;
            }

            if (!ItemDetails.TryReadMoney(MaterialsBox, "Parts / materials cost", out decimal? materials) ||
                !ItemDetails.TryReadMoney(LaborBox, "Labor cost", out decimal? labor))
                return;

            DateTime? problemDate = ProblemDatePicker.Checked ? ProblemDatePicker.Value.Date : null;
            DateTime? repairDate = RepairDatePicker.Checked ? RepairDatePicker.Value.Date : null;
            if (problemDate != null && repairDate != null && repairDate < problemDate)
            {
                MessageBox.Show("The repair date is before the problem was noticed.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            record.DateOfProblem = problemDate;
            record.DateOfRepair = repairDate;
            record.Problem = ProblemBox.Text.Trim();
            record.ServiceDone = ServiceBox.Text.Trim();
            record.MaterialCost = materials;
            record.LaborCost = labor;
            record.Save();

            DialogResult = DialogResult.OK;   // closes the window
        }
    }
}
