using System;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace PraktikumADO
{
    public partial class Form1 : Form
    {
        SqlConnection conn;
        SqlCommand cmd;

        public Form1()
        {
            InitializeComponent();
        }

        private void koneksi()
        {
            conn = new SqlConnection(
                "Data Source=DESKTOP-SEGECHR\\MUHIRFAN;Initial CatalogDBAkedemikADO;Integrated Security=True"
             );
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnHitungMhs_Click(object sender, EventArgs e)
        {

        }

        private void btnHitungMK_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }
    }
}
