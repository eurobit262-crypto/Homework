using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Настройка формы
            this.Text = "Вопрос";
            this.Size = new Size(400, 200);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Создание надписи
            Label label1 = new Label();
            label1.Text = "Вы любите программировать?";
            label1.Font = new Font("Arial", 12, FontStyle.Bold);
            label1.AutoSize = true;
            label1.Location = new Point(100, 30);
            this.Controls.Add(label1);

            // Создание кнопки "Да"
            Button btnyes = new Button();
            btnyes.Text = "Да";
            btnyes.Location = new Point(100, 80);
            btnyes.Size = new Size(75, 30);
            btnyes.Click += Btnyes_Click;
            this.Controls.Add(btnyes);

            // Создание кнопки "Нет"
            Button btnno = new Button();
            btnno.Text = "Нет";
            btnno.Location = new Point(200, 80);
            btnno.Size = new Size(75, 30);
            btnno.MouseMove += Btnno_MouseMove;
            this.Controls.Add(btnno);
        }

        private void Btnyes_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Мы и не сомневались, что Вы так думаете!",
                          "Ответ",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Information);
        }

        private void Btnno_MouseMove(object sender, MouseEventArgs e)
        {
            Button btnno = sender as Button;

            // Случайное перемещение кнопки "Нет"
            Random rand = new Random();
            btnno.Left = rand.Next(0, this.ClientSize.Width - btnno.Width);
            btnno.Top = rand.Next(0, this.ClientSize.Height - btnno.Height);
        }
    }
}