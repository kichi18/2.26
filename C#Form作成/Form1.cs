using System;
using System.Windows.Forms;
using System.Drawing;

namespace C_Form作成
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text;
            bool result = int.TryParse(input,out int num1);
            if (!result)
            {
                label2.Text = "数値を入力してください";
                return;
            }

            //5より小さい
            if (num1 < 5)
            {
                if (num1 % 2 == 0)
                {
                    label2.Text = "5より小さい2の倍数";
                }
                else
                {
                    label2.Text = "5より小さい2の倍数ではない";
                }
            }

            else
            {
                if (num1 % 2 == 0)
                {
                    label2.Text = "5以上　2の倍数";
                }
                else
                {
                    label2.Text = "5以上　2の倍数ではない";
                }

            }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != (char)Keys.Back))
            {
                e.Handled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string input = textBox2.Text;

            //入力ボックスに入力されているか
            if (string.IsNullOrWhiteSpace(input))
            {
                label5.Text = "からっぽ";
                label5.ForeColor = Color.Yellow;
            }

            else
            {
                CheckText();
            }

        }

        private void CheckText()
        {
            if (textBox2.Text.Contains("山") && textBox2.Text.Contains("海"))
            {
                label5.Text = "どちらも含まれている";
                label5.ForeColor = Color.Red;
            }
            else if (textBox2.Text.Contains("山"))
            {
                label5.Text = "山が含まれている";
                label5.ForeColor = Color.Green;
            }
            else if (textBox2.Text.Contains("海"))
            {
                label5.Text = "海が含まれている";
                label5.ForeColor = Color.Blue;
            }
            else
            {
                label5.Text = "どちらも含まれていない";
                label5.ForeColor = Color.Black;
            }




        }
    }
}
