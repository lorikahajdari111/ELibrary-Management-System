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
        public LibraryForm()
        {
            InitializeComponent();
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
            ShtoLibra f = new ShtoLibra();
            f.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShfletoLibra vb = new ShfletoLibra();
            vb.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            ShtoStudente shs = new ShtoStudente();
            shs.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ShfaqStudente shs = new ShfaqStudente();
            shs.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            HuazoLibra hl = new HuazoLibra();
            hl.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            KtheLibra kl = new KtheLibra();
            kl.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            RaportHuazimi rh = new RaportHuazimi();
            rh.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            RaportKthimi rk = new RaportKthimi();
            rk.Show();
        }

        private void LibraryForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
