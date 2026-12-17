using System;
using System.Windows.Forms;

namespace RestaurantApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void блюдаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormBluda().Show();
        }

        private void сотрудникиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormSotrudniki().Show();
        }

        private void заказыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormZakazy().Show();
        }

        private void составЗаказаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormSostavZakaza().Show();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "БАЗА ДАННЫХ РЕСТОРАН\n\n" +
                "Разработчик: Мухаттарова А.Р.\n" +
                "Группа: НМТ-283907\n" +
                "Версия: 1.0",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}