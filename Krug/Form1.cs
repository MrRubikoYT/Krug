using System;
using System.Drawing;
using System.Windows.Forms;

namespace Krug
{
    public partial class Form1 : Form
    {
        private int numberOfCircles; // Количество окружностей
        private int initialDiameter = 25; // Начальный диаметр окружности

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Проверяем, введено ли корректное значение в TextBox
            if (Convert.ToInt32(textBox1.Text) > 0)
            {
                numberOfCircles = Convert.ToInt32(textBox1.Text);
                // Перерисовываем форму, чтобы отобразить окружности
                this.Invalidate();
            }
            else
            {
                MessageBox.Show("Введите положительное целое число больше 0.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MyDraw(Graphics g, int N, int diameter, int offsetX, int offsetY)
        {
            if (N == 0)
            {
                return;
            }
            else
            {
                int x = offsetX - diameter / 2;
                int y = offsetY - diameter / 2;

                // Рисуем окружность, отцентрированную по центру формы
                g.DrawRectangle(new Pen(Brushes.Black, 2), x, y, diameter, diameter);

                // Увеличиваем диаметр для следующей окружности
                diameter += 10;
                N--;

                // Рекурсивный вызов для следующей окружности
                MyDraw(g, N, diameter, offsetX, offsetY);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (numberOfCircles > 0)
            {
                Graphics g = e.Graphics;
                int centerX = this.ClientSize.Width / 2;
                int centerY = this.ClientSize.Height / 2;

                MyDraw(g, numberOfCircles, initialDiameter, centerX, centerY);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Text = "0";
        }
    }
}
