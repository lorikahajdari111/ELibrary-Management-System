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
    public partial class ShfaqStudente : Form
    {
        SqlConnection con;
        public ShfaqStudente()
        {
            con = new SqlConnection(ConfigurationManager.ConnectionStrings["ELibraryDB"].ConnectionString);
            InitializeComponent();
        }

        private void ShfaqStudente_Load(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("ShfaqStudente", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Numri_Personal", SqlDbType.Int).Value = "";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gabim gjatë shfaqjes së Studenteve: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("ShfaqStudente", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Numri_Personal", SqlDbType.NVarChar).Value = textBox11.Text;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
