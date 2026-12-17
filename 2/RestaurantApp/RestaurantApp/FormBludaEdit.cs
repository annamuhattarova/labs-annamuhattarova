using System;
using System.Windows.Forms;
using RestaurantApp.data;

namespace RestaurantApp
{
    public partial class FormBludaEdit : Form
    {
        private readonly RestaurantContext _context;
        private readonly int? id;

        public FormBludaEdit(int? id)
        {
            InitializeComponent();
            _context = new RestaurantContext();

            txtNorm.KeyPress += TxtNorm_KeyPress;
            txtCost.KeyPress += TxtCost_KeyPress;

            this.id = id;
            if (id.HasValue)
                LoadRecord(id.Value);
        }

        private void LoadRecord(int id)
        {
            var item = _context.Bluda.Find(id);
            if (item != null)
            {
                txtName.Text = item.НазваниеБлюда;
                txtProducts.Text = item.ПереченьПродуктов;
                txtNorm.Text = item.НормаРасхода;
                txtCost.Text = item.Стоимость.ToString();
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtCost.Text, out decimal cost))
            {
                MessageBox.Show("Введите корректную стоимость (только цифры).", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCost.Focus();
                return;
            }

            if (id.HasValue)
            {
                var item = _context.Bluda.Find(id.Value);
                if (item != null)
                {
                    item.НазваниеБлюда = txtName.Text;
                    item.ПереченьПродуктов = txtProducts.Text;
                    item.НормаРасхода = txtNorm.Text;
                    item.Стоимость = cost;
                }
            }
            else
            {
                _context.Bluda.Add(new Bludo
                {
                    НазваниеБлюда = txtName.Text,
                    ПереченьПродуктов = txtProducts.Text,
                    НормаРасхода = txtNorm.Text,
                    Стоимость = cost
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

        private void TxtNorm_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '/')
                e.Handled = true;
        }

        private void TxtCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
    }
}
