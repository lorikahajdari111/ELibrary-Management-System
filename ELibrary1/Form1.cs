using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace ELibrary1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += new EventHandler(Form1_Load);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Select();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string perdoruesi = textBox1.Text;
            string fjalekalimi = textBox2.Text;

            try
            {
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ELibraryDB"].ConnectionString))
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand("sp_login", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Perdoruesi", perdoruesi);
                        cmd.Parameters.AddWithValue("@Fjalekalimi", fjalekalimi);

                        var result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            //MessageBox.Show("Kyqja u krye me sukses!");

                            // Fshih formën e login
                            this.Hide();

                            // Krijo dhe shfaq formën kryesore të bibliotekës
                            LibraryForm libraryForm = new LibraryForm();
                            libraryForm.Show();
                        }
                        else
                        {
                            MessageBox.Show("Perdoruesi ose fjalekalimi jane te pasakta!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lidhja Deshtoi: " + ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Opsional
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // Opsional
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            // Opsional
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // Opsional
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Opsional
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Opsional
        }

        private void Form1_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
