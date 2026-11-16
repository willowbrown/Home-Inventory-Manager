using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home_Inventory_Manager
{
    public partial class Form2 : Form
    {

        string ds = Database.ConnectionString;

        /// <summary>The property this appraisal is for (set by the main window).</summary>
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public long ResidenceId { get; set; }

        public Form2()
        {
            InitializeComponent();
        }

        private void AppCancelBtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AppOKBtn_Click(object sender, EventArgs e)
        {
            if (AppAmountBox.Text != "")
            {
                var sql = "INSERT INTO Appraisals (ResidenceID, DateOfAppraisal, Amount) VALUES (@res, @dat, @amnt)";
                using (var conn = new SQLiteConnection(ds))
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@res", ResidenceId);
                    cmd.Parameters.AddWithValue("@dat", DatePicker.Text);
                    cmd.Parameters.AddWithValue("@amnt", AppAmountBox.Text);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                Close();
            }
        }

        private void AppAmountBox_TextChanged(object sender, EventArgs e)
        {
            AppOKBtn.Enabled = true;
        }

        private void AppAmountBox_MouseEnter(object sender, EventArgs e)
        {
             AppAmountBox.BackColor = Color.LightYellow;
        }

        private void AppAmountBox_MouseLeave(object sender, EventArgs e)
        {
             AppAmountBox.BackColor = Color.White;
        }
    }
}
