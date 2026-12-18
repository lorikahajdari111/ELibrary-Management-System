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
    public partial class HuazoLibra : Form
    {
        SqlConnection con;

        public HuazoLibra()
        {
            con = new SqlConnection(ConfigurationManager.ConnectionStrings["ELibraryDB"].ConnectionString);
            InitializeComponent();
        }

        private void HuazoLibra_Load(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_HuazoLibra", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataReader dataReader = cmd.ExecuteReader();
            while (dataReader.Read())
            {
                comboBox1.Items.Add(dataReader[0].ToString()); // ose dataReader["Titulli"]
            }
            dataReader.Close();
            con.Close();
        }



        // KERKO STUDENTIN - ky e mbush formën me të dhëna
        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox6.Text, out int numriPersonal))
            {
                MessageBox.Show("Ju lutem jepni një numër personal të vlefshëm.");
                return;
            }

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("ShfaqStudente", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Numri_Personal", SqlDbType.Int).Value = numriPersonal;

                SqlDataReader dataReader = cmd.ExecuteReader();
                if (dataReader.Read())
                {
                    textBox11.Text = dataReader["Emri_Studentit"].ToString();
                    textBox1.Text = dataReader["Numri_Personal"].ToString();
                    textBox5.Text = dataReader["Departamenti"].ToString();
                    textBox4.Text = dataReader["Numer_Kontakti"].ToString();
                    textBox3.Text = dataReader["Email"].ToString();
                }
                else
                {
                    MessageBox.Show("Studenti nuk u gjet.");
                }
                dataReader.Close();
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




        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox11.Text) ||
                string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Ju lutem plotësoni të gjitha fushat dhe zgjidhni një libër.");
                return;
            }

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("sp_ShtoHuazimLibrash", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Emri_Studentit", textBox11.Text.Length > 60 ? textBox11.Text.Substring(0, 60) : textBox11.Text);
                cmd.Parameters.AddWithValue("@Numri_Personal", int.Parse(textBox1.Text));
                cmd.Parameters.AddWithValue("@Departamenti", textBox5.Text.Length > 60 ? textBox5.Text.Substring(0, 60) : textBox5.Text);
                cmd.Parameters.AddWithValue("@Numer_Kontakti", int.Parse(textBox4.Text));
                cmd.Parameters.AddWithValue("@Email", textBox3.Text.Length > 40 ? textBox3.Text.Substring(0, 40) : textBox3.Text);
                cmd.Parameters.AddWithValue("@Emri_Librit", comboBox1.Text.Length > 100 ? comboBox1.Text.Substring(0, 100) : comboBox1.Text);
                cmd.Parameters.AddWithValue("@Data_Huazimit", dateTimePicker1.Value.Date);



                cmd.ExecuteNonQuery();
                MessageBox.Show("Libri u huazua me sukses!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gabim gjatë huazimit: " + ex.Message);
            }
            finally
            {
                con.Close();

                // Pastrimi i fushave
                textBox11.Text = "";
                textBox1.Text = "";
                textBox5.Text = "";
                textBox4.Text = "";
                textBox3.Text = "";
                comboBox1.SelectedIndex = -1;
                dateTimePicker1.Value = DateTime.Today;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Ju lutem zgjidhni një libër.");
                return;
            }

            string emriLibrit = comboBox1.SelectedItem.ToString();
            string data_huazimit = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Huazimi_Librave WHERE Emri_Librit = @Emri_Librit AND Data_Huazimit <= @Data_Huazimit AND (Kthe_Daten IS NULL OR Kthe_Daten >= @Data_Huazimit)", con);
                cmd.Parameters.AddWithValue("@Emri_Librit", emriLibrit);
                cmd.Parameters.AddWithValue("@Data_Huazimit", data_huazimit);

                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Ky libër është aktualisht i huazuar.");
                }
                else
                {
                    MessageBox.Show("Ky libër është i lirë për huazim.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gabim gjatë kontrollit të librit: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

    }
}



