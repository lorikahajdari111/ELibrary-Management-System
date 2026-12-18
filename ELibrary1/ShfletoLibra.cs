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
    public partial class ShfletoLibra : Form
    {
        SqlConnection con;

        public ShfletoLibra()
        {
            con = new SqlConnection(ConfigurationManager.ConnectionStrings["ELibraryDB"].ConnectionString);
            InitializeComponent();
        }

        private void ShfletoLibra_Load(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("ShfletoLibra", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@EmriLibrit", SqlDbType.NVarChar).Value = "";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gabim gjatë shfaqjes së librave: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("ShfletoLibra", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@EmriLibrit", SqlDbType.NVarChar).Value = "";
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("ShfletoLibra", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@EmriLibrit", SqlDbType.NVarChar).Value = textBox11.Text;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void ShfletoLibra_Load_1(object sender, EventArgs e)
        {

        }
    }
}

