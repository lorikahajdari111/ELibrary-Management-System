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
    public partial class KtheLibra : Form
    {
        SqlConnection con;

        public KtheLibra()
        {
            con = new SqlConnection(ConfigurationManager.ConnectionStrings["ELibraryDB"].ConnectionString);
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_KtheLibrin", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@ID", SqlDbType.Int).Value = textBox1.Text;
            cmd.Parameters.Add("@Data_Kthimit", SqlDbType.NVarChar).Value = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            cmd.ExecuteNonQuery();
            MessageBox.Show("Libri eshte kthyer");
            con.Close();
        }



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
                SqlCommand cmd = new SqlCommand("ShfaqHuazimLibrash", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Numri_Personal", SqlDbType.Int).Value = numriPersonal;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                {
                    MessageBox.Show("Studenti me kete id u gjet.");
                }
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells[0].Value.ToString();

            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
