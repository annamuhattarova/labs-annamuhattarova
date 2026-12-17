using System;
using System.Windows.Forms;
using RestaurantApp.data;

namespace RestaurantApp
{
    public partial class FormZakazyEdit : Form
    {
        private readonly RestaurantContext _context;
        private readonly int? id;

        public FormZakazyEdit(int? id)
        {
            InitializeComponent();
            _context = new RestaurantContext();

            txtDate.KeyPress += TxtDate_KeyPress;
            txtOfic.KeyPress += TxtOnlyDigits_KeyPress;
            txtSotr.KeyPress += TxtOnlyDigits_KeyPress;

            this.id = id;
            if (id.HasValue)
                LoadRecord(id.Value);
        }

        private void LoadRecord(int id)
        {
            var item = _context.Zakazy.Find(id);
            if (item != null)
            {
                txtDate.Text = item.ДатаЗаказа;
                txtOfic.Text = item.КодОфицианта.ToString();
                txtSotr.Text = item.КодСотрудника.ToString();
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (!DateTime.TryParse(txtDate.Text, out DateTime orderDate))
            {
                MessageBox.Show("Введите корректную дату заказа в формате ДД.ММ.ГГГГ.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDate.Focus();
                return;
            }

            if (!int.TryParse(txtOfic.Text, out int oficId) || !int.TryParse(txtSotr.Text, out int sotrId))
            {
                MessageBox.Show("Код официанта и код сотрудника должны быть числами.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (id.HasValue)
            {
                var item = _context.Zakazy.Find(id.Value);
                if (item != null)
                {
                    item.ДатаЗаказа = orderDate.ToString("dd.MM.yyyy");
                    item.КодОфицианта = oficId;
                    item.КодСотрудника = sotrId;
                }
            }
            else
            {
                _context.Zakazy.Add(new Zakaz
                {
                    ДатаЗаказа = orderDate.ToString("dd.MM.yyyy"),
                    КодОфицианта = oficId,
                    КодСотрудника = sotrId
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

        private void TxtOnlyDigits_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
    }
}
