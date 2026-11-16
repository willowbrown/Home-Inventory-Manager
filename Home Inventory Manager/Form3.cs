using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Home_Inventory_Manager
{

    public partial class Form3 : Form
    {
        public string nameofitem;
        static string cs = Database.ConnectionString;
        public bool isEditing;
        public string id;
        public string name;


        public Form3()
        {
            InitializeComponent();
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void OKBtn_Click(object sender, EventArgs e)
        {
            SaveAll();
            Close();
        }

        private void SaveAll()
        {
            //
        }

        private void NewBtn_Click(object sender, EventArgs e)
        {
            SQLiteConnection conn = new SQLiteConnection(cs);
            var sql = "INSERT INTO Categories (Category) VALUES (@cat)";
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            MessageQuery form = new MessageQuery();
            form.ShowDialog();
            string name = form.textBox1.Text;

            cmd.Parameters.AddWithValue("@cat", name);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            SQLiteConnection conn = new SQLiteConnection(cs);
            var sql = "SELECT * FROM Categories ORDER BY Category ASC";
            var cmd = new SQLiteCommand(sql, conn);
            conn.Open();
            DataTable dt = new DataTable();
            SQLiteDataAdapter da = new SQLiteDataAdapter(sql, conn);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].Width = 365;
        }



        private void EditBtn_Click(object sender, EventArgs e)
        {
            EditCategory form = new EditCategory();


            ListViewItem lvi = new ListViewItem();
            string name = dataGridView1.SelectedRows[0].ToString();
            form.textBox1.Text = name;
            form.ShowDialog();
            string newname = form.textBox1.Text;
            SQLiteConnection conn = new SQLiteConnection(cs);
            var sql = "UPDATE Categories SET Category = @cat WHERE ID = @id";
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@cat", newname);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this item?",
                                     "Confirmation",
                                     MessageBoxButtons.YesNo,
                                     MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                if (dataGridView1.SelectedRows.ToString() != "")
                {                   
                    DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                    id = selectedRow.Cells[0].Value.ToString();
                    var sql = "Delete FROM Categories WHERE ID = @id";
                    var conn = new SQLiteConnection(cs);
                    var cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    Form3_Load(sender, null);
                }
            }
        }
    }
}