using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Configuration;


namespace ELibrary1
{
    public partial class ShtoLibra : Form
    {
        SqlConnection con;

        public ShtoLibra()
        {
            con = new SqlConnection(ConfigurationManager.ConnectionStrings["ELibraryDB"].ConnectionString);
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_ShtoLiber", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EmriLibrit", textBox6.Text);
                cmd.Parameters.AddWithValue("@EmriAutorit", textBox10.Text);
                cmd.Parameters.AddWithValue("@Grupmosha", textBox9.Text);
                cmd.Parameters.AddWithValue("@TipiLibrit", textBox8.Text);
                cmd.Parameters.AddWithValue("@ShtepiaBotuese", textBox7.Text);
                cmd.Parameters.AddWithValue("@CmimiLibrit", float.Parse(textBox1.Text));

                cmd.ExecuteNonQuery();
                MessageBox.Show("Libri u shtua me sukses!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gabim gjatë shtimit të librit: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }


    }
}
