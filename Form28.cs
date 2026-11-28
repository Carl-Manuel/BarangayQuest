using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BarangayQuest
{
    public partial class Form28 : Form
    {
        public Form28()
        {
            InitializeComponent();
        }

        private void questmap3_Click(object sender, EventArgs e)
        {
            Form23 form23 = new Form23();
            form23.FormClosed += (s, args) => this.Close();
            form23.Show();
            this.Hide();
        }

        private void citizenquest3_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.FormClosed += (s, args) => this.Close();
            form6.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void foodstaples_Click(object sender, EventArgs e)
        {

        }

        private void citizendashboard3_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.FormClosed += (s, args) => this.Close();
            form5.Show();
            this.Hide();
        }

        private void pointshop3_Click(object sender, EventArgs e)
        {
            Form28 form28 = new Form28();
            form28.FormClosed += (s, args) => this.Close();
            form28.Show();
            this.Hide();
        }
    }
}
