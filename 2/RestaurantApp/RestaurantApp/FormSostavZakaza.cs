using System;
using System.Linq;
using System.Windows.Forms;
using RestaurantApp.data;

namespace RestaurantApp
{
    public partial class FormSostavZakaza : Form
    {
        private readonly RestaurantContext _context;

        public FormSostavZakaza()
        {
            InitializeComponent();
            _context = new RestaurantContext();
            dataGridView1.EditingControlShowing += DataGridView1_EditingControlShowing;
            LoadData();
        }

        private void LoadData()
        {
            dataGridView1.DataSource = _context.SostavZakaza.ToList();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string text = txtSearch.Text.Trim();
            if (int.TryParse(text, out int zakazId))
            {
                dataGridView1.DataSource = _context.SostavZakaza
                    .Where(x => x.КодЗаказа == zakazId)
                    .ToList();
            }
            else
            {
                LoadData();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _context.SostavZakaza.Add(new SostavZakaza
            {
                КодБлюда = 0,
                Количество = 0,
                КодЗаказа = 0,
                Цена = 0,
                Сумма = 0
            });
            _context.SaveChanges();
            LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            _context.SaveChanges();
            MessageBox.Show("Изменения сохранены.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["КодСоставаЗаказа"].Value);

            if (MessageBox.Show("Удалить запись?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var item = _context.SostavZakaza.Find(id);
            if (item != null)
            {
                _context.SostavZakaza.Remove(item);
                _context.SaveChanges();
            }
            LoadData();
        }

        private void DataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox tb)
            {
                tb.KeyPress -= TbOnlyDigits_KeyPress;
                tb.KeyPress += TbOnlyDigits_KeyPress;
            }
        }

        private void TbOnlyDigits_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
    }
}
