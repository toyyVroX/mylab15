using System.Windows.Forms;
using System.Drawing;

namespace mylab15
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.TabPage tabPage7;

        private System.Windows.Forms.TextBox textBox1, textBox2, textBox3, textBox4, textBox5, textBox6,
            textBox7, textBox8, textBox9, textBox10, textBox11,
            textBox12, textBox13, textBox14, textBox15,
            textBox16, textBox17, textBox18, textBox19,
            textBox20, textBox21;

        private System.Windows.Forms.Button button1, button2, button3, button4, button5, button6, button7;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.tabPage7 = new System.Windows.Forms.TabPage();

            this.SuspendLayout();

            tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            tabControl1.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                tabPage1, tabPage2, tabPage3,
                tabPage4, tabPage5, tabPage6, tabPage7
            });

            // ================== 1. Формула ========================
            tabPage1.Text = "1. Формула";

            Label l1 = new Label() { Text = "Обчислити ln|cos(x)| / ln(1 + x²)", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            Label l2 = new Label() { Text = "Введіть x:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
            Label l3 = new Label() { Text = "Результат:", Location = new System.Drawing.Point(20, 100), AutoSize = true };

            textBox1 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(180, 60) };
            textBox2 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(180, 100), ReadOnly = true };

            button1 = new System.Windows.Forms.Button() { Text = "Обчислити", Location = new System.Drawing.Point(180, 140) };
            button1.Click += new System.EventHandler(this.button1_Click);

            tabPage1.Controls.AddRange(new System.Windows.Forms.Control[] { l1, l2, l3, textBox1, textBox2, button1 });

            // ================== 2. Площа ==========================

            tabPage2.Text = "2. Площа";

            Label p2 = new Label() { Text = "Обчислення площі трикутника S = 0.5ab sin(γ)", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            Label la = new Label() { Text = "Сторона a:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
            Label lb = new Label() { Text = "Сторона b:", Location = new System.Drawing.Point(20, 90), AutoSize = true };
            Label lg = new Label() { Text = "Кут γ (градуси):", Location = new System.Drawing.Point(20, 120), AutoSize = true };
            Label lr2 = new Label() { Text = "Результат:", Location = new System.Drawing.Point(20, 150), AutoSize = true };

            textBox3 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(180, 60) };
            textBox4 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(180, 90) };
            textBox5 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(180, 120) };
            textBox6 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(180, 150), ReadOnly = true };

            button2 = new System.Windows.Forms.Button() { Text = "Обчислити", Location = new System.Drawing.Point(180, 190) };
            button2.Click += new System.EventHandler(this.button2_Click);

            tabPage2.Controls.AddRange(new System.Windows.Forms.Control[]
            { p2,la,lb,lg,lr2,textBox3,textBox4,textBox5,textBox6,button2 });

            // ================== 3. Подібність =====================

            tabPage3.Text = "3. Подібність";

            Label p3 = new Label() { Text = "Перевірка подібності двох прямокутних трикутників", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            Label l31 = new Label() { Text = "Катети першого (a,b):", Location = new System.Drawing.Point(20, 60), AutoSize = true };
            Label l32 = new Label() { Text = "Катети другого (c,d):", Location = new System.Drawing.Point(20, 120), AutoSize = true };
            Label l33 = new Label() { Text = "Результат:", Location = new System.Drawing.Point(20, 180), AutoSize = true };

            textBox7 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(200, 60) };
            textBox8 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(200, 90) };
            textBox9 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(200, 120) };
            textBox10 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(200, 150) };
            textBox11 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(200, 180), ReadOnly = true };

            button3 = new System.Windows.Forms.Button() { Text = "Перевірити", Location = new System.Drawing.Point(200, 220) };
            button3.Click += new System.EventHandler(this.button3_Click);

            tabPage3.Controls.AddRange(new System.Windows.Forms.Control[]
            { p3,l31,l32,l33,textBox7,textBox8,textBox9,textBox10,textBox11,button3 });

            // ================== 4. Сума ===========================

            tabPage4.Text = "4. Сума";

            Label p4 = new Label() { Text = "Чи сума будь-яких двох чисел позитивна?", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            Label l41 = new Label() { Text = "Введіть три числа:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
            Label l42 = new Label() { Text = "Результат:", Location = new System.Drawing.Point(20, 140), AutoSize = true };

            textBox12 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(200, 60) };
            textBox13 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(200, 90) };
            textBox14 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(200, 120) };
            textBox15 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(200, 140), ReadOnly = true };

            button4 = new System.Windows.Forms.Button() { Text = "Перевірити", Location = new System.Drawing.Point(200, 180) };
            button4.Click += new System.EventHandler(this.button4_Click);

            tabPage4.Controls.AddRange(new System.Windows.Forms.Control[]
            { p4,l41,l42,textBox12,textBox13,textBox14,textBox15,button4 });


            // ================== 5. Довгожитель ====================

            tabPage5.Text = "5. Довгожитель";

            Label p5 = new Label() { Text = "Знайти вік довгожителя (>=100)", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            Label l51 = new Label() { Text = "Вік:", Location = new System.Drawing.Point(20, 60), AutoSize = true };

            textBox16 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(200, 60), ReadOnly = true };

            button5 = new System.Windows.Forms.Button() { Text = "Знайти", Location = new System.Drawing.Point(200, 100) };
            button5.Click += new System.EventHandler(this.button5_Click);

            tabPage5.Controls.AddRange(new System.Windows.Forms.Control[]
            { p5,l51,textBox16,button5 });

            // ================== 6. Масиви =========================

            tabPage6.Text = "6. Масиви";

            Label p6 = new Label() { Text = "Якщо ai ≤ 0 → bi*10, інакше bi = 0", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            Label l61 = new Label() { Text = "Масив a (через пробіл):", Location = new System.Drawing.Point(20, 60), AutoSize = true };
            Label l62 = new Label() { Text = "Масив b (через пробіл):", Location = new System.Drawing.Point(20, 90), AutoSize = true };
            Label l63 = new Label() { Text = "Результат:", Location = new System.Drawing.Point(20, 120), AutoSize = true };

            textBox17 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(220, 60), Width = 250 };
            textBox18 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(220, 90), Width = 250 };
            textBox19 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(220, 120), Width = 250, ReadOnly = true };

            button6 = new System.Windows.Forms.Button() { Text = "Обробити", Location = new System.Drawing.Point(220, 160) };
            button6.Click += new System.EventHandler(this.button6_Click);

            tabPage6.Controls.AddRange(new System.Windows.Forms.Control[]
            { p6,l61,l62,l63,textBox17,textBox18,textBox19,button6 });


            // ================== 7. Рядок ==========================

            tabPage7.Text = "7. Рядок";

            Label p7 = new Label() { Text = "Підрахунок входжень 'abc' у рядку", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            Label l71 = new Label() { Text = "Введіть рядок:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
            Label l72 = new Label() { Text = "Кількість:", Location = new System.Drawing.Point(20, 100), AutoSize = true };

            textBox20 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(200, 60), Width = 250 };
            textBox21 = new System.Windows.Forms.TextBox() { Location = new System.Drawing.Point(200, 100), ReadOnly = true };

            button7 = new System.Windows.Forms.Button() { Text = "Порахувати", Location = new System.Drawing.Point(200, 140) };
            button7.Click += new System.EventHandler(this.button7_Click);

            tabPage7.Controls.AddRange(new System.Windows.Forms.Control[]
            { p7,l71,l72,textBox20,textBox21,button7 });



            this.Controls.Add(tabControl1);
            this.ClientSize = new System.Drawing.Size(950, 500);
            this.Text = "Коверда Олег 9 варіант";
            this.ResumeLayout(false);
        }
    }
}
