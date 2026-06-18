using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double a, b;

            bool rezz1 = double.TryParse(textBox1.Text, out a);
            if (rezz1 == false)
            {
                MessageBox.Show("неверный формат числа");
                return;
            }
            bool rezz2 = double.TryParse(textBox2.Text, out b);
            if (rezz2 == false)
            {
                MessageBox.Show("Неверный формат числа");
                return;
            }
            double c = (56 * a + 36 * b) / 8;
            string cStr = c.ToString();
            label5.Text = cStr;
            return;
        }
    }
}
