using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + button1.Text;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + button2.Text;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + button3.Text;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + button4.Text;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + button5.Text;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + button6.Text;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + button7.Text;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + button8.Text;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + button9.Text;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + button10.Text;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + button11.Text;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + button12.Text;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + button13.Text;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + button14.Text;
        }

        private void button15_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + button15.Text;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + button16.Text;
        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Contains("+"))
            {
                string metin = textBox1.Text;
                string[] sayilar = metin.Split('+');
                double sayi1 = Convert.ToDouble(sayilar[0]);
                double sayi2 = Convert.ToDouble(sayilar[1]);
                double sonuc = sayi1 + sayi2;
                textBox1.Text = sonuc.ToString();
            }
            else if (textBox1.Text.Contains("-"))
            {
                string metin = textBox1.Text;
                string[] sayilar = metin.Split('-');

                double sayi1 = Convert.ToDouble(sayilar[0]);
                double sayi2 = Convert.ToDouble(sayilar[1]);
                double sonuc = sayi1 - sayi2;
                textBox1.Text = sonuc.ToString();
            }
            else if (textBox1.Text.Contains("*"))
            {
                string metin = textBox1.Text;
                string[] sayilar = metin.Split('*');
                double sayi1 = Convert.ToDouble(sayilar[0]);
                double sayi2 = Convert.ToDouble(sayilar[1]);
                double sonuc = sayi1 * sayi2;
                textBox1.Text = sonuc.ToString();
            }
            else if (textBox1.Text.Contains("/"))
            {
                string metin = textBox1.Text;
                string[] sayilar = metin.Split('/');
                double sayi1 = Convert.ToDouble(sayilar[0]);
                double sayi2 = Convert.ToDouble(sayilar[1]);
                double sonuc = sayi1 / sayi2;
                textBox1.Text = sonuc.ToString();
            }
            else { MessageBox.Show("No operation entered!"); }
        }
        private void button18_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
        }
    }
}
