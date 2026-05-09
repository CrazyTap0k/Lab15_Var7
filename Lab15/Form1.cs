using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Lab15
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            BuildForm();
        }

        private void BuildForm()
        {
            Text = "Лабораторна робота 15, Варіант 7";
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;

            tabPage1.Text = "Завдання 1";
            tabPage2.Text = "Завдання 2";
            tabPage3.Text = "Завдання 3";
            tabPage4.Text = "Завдання 4";
            tabPage5.Text = "Завдання 5";
            tabPage6.Text = "Завдання 6";
            tabPage7.Text = "Завдання 7";

            tabPage1.Controls.Clear();
            tabPage2.Controls.Clear();
            tabPage3.Controls.Clear();
            tabPage4.Controls.Clear();
            tabPage5.Controls.Clear();
            tabPage6.Controls.Clear();
            tabPage7.Controls.Clear();

            AddTask1();
            AddTask2();
            AddTask3();
            AddTask4();
            AddTask5();
            AddTask6();
            AddTask7();
        }

        private bool ReadDouble(TextBox tb, out double x)
        {
            string s = tb.Text.Trim().Replace('.', ',');

            if (double.TryParse(s, out x))
                return true;

            MessageBox.Show("Введіть правильне дійсне число!");
            tb.Focus();
            return false;
        }

        private bool ReadInt(TextBox tb, out int x)
        {
            if (int.TryParse(tb.Text.Trim(), out x))
                return true;

            MessageBox.Show("Введіть правильне ціле число!");
            tb.Focus();
            return false;
        }

        private void OnlyDouble(object sender, KeyPressEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
                return;

            if (e.KeyChar == '-')
            {
                if (tb.SelectionStart != 0 || tb.Text.Contains("-"))
                    e.Handled = true;

                return;
            }

            if (e.KeyChar == '.')
                e.KeyChar = ',';

            if (e.KeyChar == ',')
            {
                if (tb.Text.Contains(","))
                    e.Handled = true;

                return;
            }

            e.Handled = true;
        }

        private void OnlyInt(object sender, KeyPressEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
                return;

            if (e.KeyChar == '-')
            {
                if (tb.SelectionStart != 0 || tb.Text.Contains("-"))
                    e.Handled = true;

                return;
            }

            e.Handled = true;
        }

        private Label MakeTitle(TabPage page, string text)
        {
            Label title = new Label();
            title.Text = text;
            title.Location = new Point(20, 20);
            title.Size = new Size(900, 50);
            title.Font = new Font("Microsoft Sans Serif", 11, FontStyle.Bold);
            page.Controls.Add(title);
            return title;
        }

        private TextBox MakeTextBox(TabPage page, string text, int x, int y, bool isInt)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y + 5);
            label.Size = new Size(180, 25);
            page.Controls.Add(label);

            TextBox tb = new TextBox();
            tb.Location = new Point(x + 190, y);
            tb.Size = new Size(150, 25);

            if (isInt)
                tb.KeyPress += OnlyInt;
            else
                tb.KeyPress += OnlyDouble;

            page.Controls.Add(tb);
            return tb;
        }

        private Button MakeButton(TabPage page, int x, int y)
        {
            Button btn = new Button();
            btn.Text = "Розрахувати";
            btn.Location = new Point(x, y);
            btn.Size = new Size(150, 35);
            page.Controls.Add(btn);
            return btn;
        }

        private Label MakeResult(TabPage page, int x, int y)
        {
            Label res = new Label();
            res.Text = "Результат:";
            res.Location = new Point(x, y);
            res.Size = new Size(900, 120);
            res.BorderStyle = BorderStyle.FixedSingle;
            page.Controls.Add(res);
            return res;
        }

        private void AddTask1()
        {
            MakeTitle(tabPage1, "1. Обчислити: ln |(y - sqrt(|x|)) * (x - y / x + x^2 / 4)|");

            TextBox tx = MakeTextBox(tabPage1, "Введіть x:", 30, 90, false);
            TextBox ty = MakeTextBox(tabPage1, "Введіть y:", 30, 130, false);
            Button btn = MakeButton(tabPage1, 30, 180);
            Label res = MakeResult(tabPage1, 30, 230);

            btn.Click += delegate
            {
                double x, y;

                if (!ReadDouble(tx, out x)) return;
                if (!ReadDouble(ty, out y)) return;

                if (x == 0)
                {
                    res.Text = "Помилка: x не може дорівнювати 0.";
                    return;
                }

                double inside = (y - Math.Sqrt(Math.Abs(x))) *
                                (x - y / x + Math.Pow(x, 2) / 4);

                if (inside == 0)
                {
                    res.Text = "Помилка: логарифм від 0 не існує.";
                    return;
                }

                double answer = Math.Log(Math.Abs(inside));
                res.Text = "Результат: " + answer.ToString("F4");
            };
        }

        private void AddTask2()
        {
            MakeTitle(tabPage2, "2. Вивести перші чотири степені числа n.");

            TextBox tn = MakeTextBox(tabPage2, "Введіть n:", 30, 90, false);
            Button btn = MakeButton(tabPage2, 30, 140);
            Label res = MakeResult(tabPage2, 30, 190);

            btn.Click += delegate
            {
                double n;

                if (!ReadDouble(tn, out n)) return;

                res.Text =
                    "n^1 = " + Math.Pow(n, 1).ToString("F2") + "\n" +
                    "n^2 = " + Math.Pow(n, 2).ToString("F2") + "\n" +
                    "n^3 = " + Math.Pow(n, 3).ToString("F2") + "\n" +
                    "n^4 = " + Math.Pow(n, 4).ToString("F2");
            };
        }

        private void AddTask3()
        {
            MakeTitle(tabPage3, "3. Перевірити, чи є трикутник рівнобедреним.");

            TextBox ta = MakeTextBox(tabPage3, "Сторона a:", 30, 90, false);
            TextBox tb = MakeTextBox(tabPage3, "Сторона b:", 30, 130, false);
            TextBox tc = MakeTextBox(tabPage3, "Сторона c:", 30, 170, false);
            Button btn = MakeButton(tabPage3, 30, 220);
            Label res = MakeResult(tabPage3, 30, 270);

            btn.Click += delegate
            {
                double a, b, c;

                if (!ReadDouble(ta, out a)) return;
                if (!ReadDouble(tb, out b)) return;
                if (!ReadDouble(tc, out c)) return;

                if (a <= 0 || b <= 0 || c <= 0)
                {
                    res.Text = "Помилка: сторони мають бути більші за 0.";
                    return;
                }

                if (a + b <= c || a + c <= b || b + c <= a)
                {
                    res.Text = "false\nТакого трикутника не існує.";
                    return;
                }

                bool isosceles = a == b || a == c || b == c;

                res.Text = isosceles.ToString();
            };
        }

        private void AddTask4()
        {
            MakeTitle(tabPage4, "4. Перевірити, чи буде переповнення при додаванні A і B.");

            TextBox ta = MakeTextBox(tabPage4, "Число A:", 30, 90, true);
            TextBox tb = MakeTextBox(tabPage4, "Число B:", 30, 130, true);
            Button btn = MakeButton(tabPage4, 30, 180);
            Label res = MakeResult(tabPage4, 30, 230);

            btn.Click += delegate
            {
                int a, b;

                if (!ReadInt(ta, out a)) return;
                if (!ReadInt(tb, out b)) return;

                int sum = a + b;

                if (sum > 32767)
                    res.Text = "Переповнення! Сума більша за 32767.";
                else
                    res.Text = "Сума = " + sum;
            };
        }

        private void AddTask5()
        {
            MakeTitle(tabPage5, "5. Знайти числа від 1 до n, які збігаються з останніми цифрами свого квадрата.");

            TextBox tn = MakeTextBox(tabPage5, "Введіть n:", 30, 90, true);
            Button btn = MakeButton(tabPage5, 30, 140);
            Label res = MakeResult(tabPage5, 30, 190);

            btn.Click += delegate
            {
                int n;

                if (!ReadInt(tn, out n)) return;

                if (n < 1)
                {
                    res.Text = "Помилка: n має бути натуральним числом.";
                    return;
                }

                List<int> numbers = new List<int>();

                for (int i = 1; i <= n; i++)
                {
                    int temp = i;
                    int pow10 = 1;

                    while (temp > 0)
                    {
                        pow10 *= 10;
                        temp /= 10;
                    }

                    long square = (long)i * i;

                    if (square % pow10 == i)
                        numbers.Add(i);
                }

                if (numbers.Count == 0)
                    res.Text = "Таких чисел немає.";
                else
                    res.Text = "Числа: " + string.Join(", ", numbers);
            };
        }

        private void AddTask6()
        {
            MakeTitle(tabPage6, "6. Знайти пару точок, відстань між якими найбільша.");

            Label info = new Label();
            info.Text = "Введіть координати точок. Кожна точка з нового рядка: x y";
            info.Location = new Point(30, 80);
            info.Size = new Size(700, 25);
            tabPage6.Controls.Add(info);

            TextBox input = new TextBox();
            input.Location = new Point(30, 110);
            input.Size = new Size(350, 120);
            input.Multiline = true;
            input.ScrollBars = ScrollBars.Vertical;
            input.Text = "0 0\r\n2 3\r\n5 1";
            tabPage6.Controls.Add(input);

            Button btn = MakeButton(tabPage6, 30, 250);
            Label res = MakeResult(tabPage6, 30, 300);

            btn.Click += delegate
            {
                string[] parts = Regex.Split(input.Text.Trim(), @"[\s;]+");

                List<double> nums = new List<double>();

                foreach (string p in parts)
                {
                    if (p == "") continue;

                    double value;
                    string s = p.Replace('.', ',');

                    if (!double.TryParse(s, out value))
                    {
                        res.Text = "Помилка: координати треба вводити числами.";
                        return;
                    }

                    nums.Add(value);
                }

                if (nums.Count % 2 != 0)
                {
                    res.Text = "Помилка: для кожної точки треба ввести x і y.";
                    return;
                }

                int n = nums.Count / 2;

                if (n < 2 || n > 30)
                {
                    res.Text = "Помилка: кількість точок має бути від 2 до 30.";
                    return;
                }

                double maxDist = -1;
                int p1 = 0;
                int p2 = 0;

                for (int i = 0; i < n; i++)
                {
                    double x1 = nums[i * 2];
                    double y1 = nums[i * 2 + 1];

                    for (int j = i + 1; j < n; j++)
                    {
                        double x2 = nums[j * 2];
                        double y2 = nums[j * 2 + 1];

                        double dist = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));

                        if (dist > maxDist)
                        {
                            maxDist = dist;
                            p1 = i + 1;
                            p2 = j + 1;
                        }
                    }
                }

                res.Text = "Найбільша відстань між точками №" + p1 + " і №" + p2 +
                           "\nВідстань = " + maxDist.ToString("F4");
            };
        }

        private void AddTask7()
        {
            MakeTitle(tabPage7, "7. Вивести слова, що містять три букви. Текст закінчується крапкою.");

            Label info = new Label();
            info.Text = "Введіть текст:";
            info.Location = new Point(30, 80);
            info.Size = new Size(200, 25);
            tabPage7.Controls.Add(info);

            TextBox input = new TextBox();
            input.Location = new Point(30, 110);
            input.Size = new Size(500, 80);
            input.Multiline = true;
            input.Text = "Це мій новий текст для прикладу.";
            tabPage7.Controls.Add(input);

            Button btn = MakeButton(tabPage7, 30, 210);
            Label res = MakeResult(tabPage7, 30, 260);

            btn.Click += delegate
            {
                string text = input.Text.Trim();

                if (!text.EndsWith("."))
                {
                    res.Text = "Помилка: текст має закінчуватися крапкою.";
                    return;
                }

                text = text.Substring(0, text.Length - 1);

                MatchCollection matches = Regex.Matches(text, @"\p{L}+");

                List<string> words = new List<string>();

                foreach (Match m in matches)
                {
                    if (m.Value.Length == 3)
                        words.Add(m.Value);
                }

                if (words.Count == 0)
                    res.Text = "Слів з трьох букв немає.";
                else
                    res.Text = "Слова з трьох букв: " + string.Join(", ", words);
            };
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}