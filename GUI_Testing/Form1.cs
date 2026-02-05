using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_Testing
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Text = "2 pts";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            button2.Text = "5 pts";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            button3.Text = "3 pts";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            button4.Text = "5 pts";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            button5.Text = "6 pts";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            button6.Text = "3 pts";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            button7.Text = "Hawk";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            button8.Text = "Cheetah";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            button9.Text = "Dog";
        }
    }
}
