
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Home_Inventory_Manager
{
    public partial class LargeImage : Form
    {
        public LargeImage()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, System.EventArgs e)
        {
            Close();
        }

        public static implicit operator Image(LargeImage v)
        {
            throw new NotImplementedException();
        }
    }
}
