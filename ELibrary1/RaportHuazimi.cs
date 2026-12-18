using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ELibrary1
{
    public partial class RaportHuazimi : Form
    {
        SqlConnection con;

        public RaportHuazimi()
        {
            con = new SqlConnection(ConfigurationManager.ConnectionStrings["ELibraryDB"].ConnectionString);
            InitializeComponent();
        }

        private void RaportHuazimi_Load(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("Raportet", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@raporti", SqlDbType.NVarChar, 50).Value = "Huazimi";

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gabim gjatë ngarkimit të raportit: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
            private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("Raportet", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@raporti", SqlDbType.NVarChar, 50).Value = "Huazimi";
                cmd.Parameters.Add("@emriLibrit", SqlDbType.NVarChar, 100).Value = textBox11.Text;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gabim gjatë kërkimit: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
            private void textBox11_TextChanged(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}


