using System;
using System.Windows.Forms;
using RestaurantApp.data;

namespace RestaurantApp
{
    public partial class FormSotrudnikiEdit : Form
    {
        private readonly RestaurantContext _context;
        private readonly int? id;

        public FormSotrudnikiEdit(int? id)
        {
            InitializeComponent();
            _context = new RestaurantContext();

            txtDate.KeyPress += TxtDate_KeyPress;
            txtTel.KeyPress += TxtTel_KeyPress;

            this.id = id;
            if (id.HasValue)
                LoadRecord(id.Value);
        }

        private void LoadRecord(int id)
        {
            var item = _context.Sotrudniki.Find(id);
            if (item != null)
            {
                txtFam.Text = item.Фамилия;
                txtImya.Text = item.Имя;
                txtOtch.Text = item.Отчество;
                txtDate.Text = item.ДатаРождения;
                txtAdres.Text = item.Адрес;
                txtTel.Text = item.Телефон;
                txtDolzhn.Text = item.Должность;
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (!DateTime.TryParse(txtDate.Text, out DateTime birthDate))
            {
                MessageBox.Show("Введите корректную дату рождения в формате ДД.ММ.ГГГГ.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDate.Focus();
                return;
            }

            if (id.HasValue)
            {
                var item = _context.Sotrudniki.Find(id.Value);
                if (item != null)
                {
                    item.Фамилия = txtFam.Text;
                    item.Имя = txtImya.Text;
                    item.Отчество = txtOtch.Text;
                    item.ДатаРождения = birthDate.ToString("dd.MM.yyyy");
                    item.Адрес = txtAdres.Text;
                    item.Телефон = txtTel.Text;
                    item.Должность = txtDolzhn.Text;
                }
            }
            else
            {
                _context.Sotrudniki.Add(new Sotrudnik
                {
                    Фамилия = txtFam.Text,
                    Имя = txtImya.Text,
                    Отчество = txtOtch.Text,
                    ДатаРождения = birthDate.ToString("dd.MM.yyyy"),
                    Адрес = txtAdres.Text,
                    Телефон = txtTel.Text,
                    Должность = txtDolzhn.Text
                });
            }

            _context.SaveChanges();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void TxtDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;
        }

        private void TxtTel_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '+' && sender is TextBox tb && tb.SelectionStart == 0 && !tb.Text.Contains("+"))
                return;

            e.Handled = true;
        }
    }
}
