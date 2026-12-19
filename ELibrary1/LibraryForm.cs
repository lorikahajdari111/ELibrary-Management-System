using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ELibrary1
{
    public partial class LibraryForm : Form
    {
        private Form _openForm;

        public LibraryForm()
        {
            InitializeComponent();
            label2.Visible = false;
        }

        private void ShowChild(Form f)
        {
            _openForm?.Close();
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            f.StartPosition = FormStartPosition.Manual;
            f.Location = new Point(
                (pictureBox1.ClientSize.Width - f.Width) / 2,
                (pictureBox1.ClientSize.Height - f.Height) / 2);
            pictureBox1.Controls.Add(f);
            f.Show();
            _openForm = f;
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void LibraryForm_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ShowChild(new ShtoLibra());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowChild(new ShfletoLibra());
        }

        private void button8_Click(object sender, EventArgs e)
        {
            ShowChild(new ShtoStudente());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ShowChild(new ShfaqStudente());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ShowChild(new HuazoLibra());
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ShowChild(new KtheLibra());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ShowChild(new RaportHuazimi());
        }

        private void button7_Click(object sender, EventArgs e)
        {
            ShowChild(new RaportKthimi());
        }

        private void LibraryForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
