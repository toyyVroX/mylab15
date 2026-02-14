using System;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace mylab15
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // ===== Завдання 1 =====
        private void button1_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out double x))
            {
                if (Math.Cos(x) == 0)
                {
                    textBox2.Text = "cos(x)=0!";
                    return;
                }

                double numerator = Math.Log(Math.Abs(Math.Cos(x)));
                double denominator = Math.Log(1 + x * x);

                if (denominator == 0)
                {
                    textBox2.Text = "Ділення на 0!";
                    return;
                }

                textBox2.Text = (numerator / denominator).ToString();
            }
            else textBox2.Text = "Помилка!";
        }

        // ===== Завдання 2 =====
        private void button2_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox3.Text, out double a) &&
                double.TryParse(textBox4.Text, out double b) &&
                double.TryParse(textBox5.Text, out double gamma))
            {
                double rad = gamma * Math.PI / 180;
                textBox6.Text = (0.5 * a * b * Math.Sin(rad)).ToString();
            }
            else textBox6.Text = "Помилка!";
        }

        // ===== Завдання 3 =====
        private void button3_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox7.Text, out double a) &&
                double.TryParse(textBox8.Text, out double b) &&
                double.TryParse(textBox9.Text, out double c) &&
                double.TryParse(textBox10.Text, out double d))
            {
                bool similar = (a / b == c / d);
                textBox11.Text = similar.ToString();
            }
            else textBox11.Text = "Помилка!";
        }

        // ===== Завдання 4 =====
        private void button4_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox12.Text, out double x) &&
                double.TryParse(textBox13.Text, out double y) &&
                double.TryParse(textBox14.Text, out double z))
            {
                bool result = (x + y > 0) || (x + z > 0) || (y + z > 0);
                textBox15.Text = result.ToString();
            }
            else textBox15.Text = "Помилка!";
        }

        // ===== Завдання 5 =====
        private void button5_Click(object sender, EventArgs e)
        {
            for (int age = 100; age <= 999; age++)
            {
                int sumSquares = age.ToString()
                    .Select(c => (c - '0') * (c - '0')).Sum();

                for (int day = 1; day <= 31; day++)
                {
                    if (sumSquares + day == age)
                    {
                        textBox16.Text = age.ToString();
                        return;
                    }
                }
            }
        }

        // ===== Завдання 6 =====
        private void button6_Click(object sender, EventArgs e)
        {
            int[] a = textBox17.Text.Split(' ')
                .Select(int.Parse).ToArray();

            int[] b = textBox18.Text.Split(' ')
                .Select(int.Parse).ToArray();

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] <= 0)
                    b[i] *= 10;
                else
                    b[i] = 0;
            }

            textBox19.Text = string.Join(" ", b);
        }

        // ===== Завдання 7 =====
        private void button7_Click(object sender, EventArgs e)
        {
            string str = textBox20.Text;
            int count = 0;

            for (int i = 0; i < str.Length - 2; i++)
                if (str.Substring(i, 3) == "abc")
                    count++;

            textBox21.Text = count.ToString();
        }
    }
}
