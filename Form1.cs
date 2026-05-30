using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _11._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void типыНедвижиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form f = new Form6();
            f.Show();
        }

        private void объектынеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form f = new Form3();
            f.Show();
        }

        private void клиентыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form f = new Form2();
            f.Show();
        }

        private void риелторыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form f = new Form4();
            f.Show();
        }

        private void сделкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form f = new Form5();
            f.Show();
        }

        private void каталогДоступныхОбъектовToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form f = new Reports();
            f.Show();
        }

        private void каталогРиелторовToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form f = new Reports1();
            f.Show();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
