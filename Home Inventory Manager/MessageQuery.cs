using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home_Inventory_Manager
{
    public partial class MessageQuery : Form
    {

       
        public MessageQuery()
        {
            InitializeComponent();
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.nameofitem = "";
            Close();
        }

        private void OKBtn_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.nameofitem = textBox1.Text;
            Close();
        }
    }
}
