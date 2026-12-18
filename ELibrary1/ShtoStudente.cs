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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ELibrary1
{
    public partial class ShtoStudente : Form
    {
        SqlConnection con;
        public ShtoStudente()
        {
            con = new SqlConnection(ConfigurationManager.ConnectionStrings["ELibraryDB"].ConnectionString);
            InitializeComponent();
        }

        private void ShtoStudente_Load(object sender, EventArgs e)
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
                SqlCommand cmd = new SqlCommand("sp_Shto_Studente", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Emri_Studentit", SqlDbType.NVarChar).Value = textBox11.Text;
                cmd.Parameters.Add("@Numri_Personal", SqlDbType.Int).Value = textBox5.Text;
                cmd.Parameters.Add("@Departamenti", SqlDbType.NVarChar).Value = textBox4.Text;
                cmd.Parameters.Add("@Numer_Kontakti", SqlDbType.Int).Value = textBox3.Text;
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = textBox2.Text;
                cmd.Parameters.Add("@Data_Regjistrimit", SqlDbType.Int).Value = int.Parse(textBox1.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Studenti eshte shtuar me sukses!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gabim gjatë shtimit të Studentit: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
