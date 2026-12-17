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

        private void buttonbludo_Click(object sender, EventArgs e)
        {
            new FormBluda().Show();
        }

        private void buttonsotrudniki_Click(object sender, EventArgs e)
        {
            new FormSotrudniki().Show();
        }

        private void buttonzakaz_Click(object sender, EventArgs e)
        {
            new FormZakazy().Show();
        }

        private void buttonsostavzakaz_Click(object sender, EventArgs e)
        {
            new FormSostavZakaza().Show();
        }

        private void buttonotchet_Click(object sender, EventArgs e)
        {
            new FormOtchet().Show();
        }
    }
}