using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using RestaurantApp.data;

namespace RestaurantApp
{
    public partial class FormZakazy : Form
    {
        private readonly RestaurantContext _context;

        public FormZakazy()
        {
            InitializeComponent();
            _context = new RestaurantContext();
            dataGridView1.EditingControlShowing += DataGridView1_EditingControlShowing;
            LoadData();
        }

        private void LoadData()
        {
            dataGridView1.DataSource = _context.Zakazy.AsNoTracking().ToList();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string text = txtSearch.Text.Trim();
            dataGridView1.DataSource = string.IsNullOrEmpty(text)
                ? _context.Zakazy.AsNoTracking().ToList()
                : _context.Zakazy.AsNoTracking().Where(z => z.ДатаЗаказа.Contains(text)).ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var f = new FormZakazyEdit(null))
            {
                if (f.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["КодЗаказа"].Value);
            using (var f = new FormZakazyEdit(id))
            {
                if (f.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["КодЗаказа"].Value);

            if (MessageBox.Show("Удалить запись?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var item = _context.Zakazy.Find(id);
            if (item != null)
            {
                _context.Zakazy.Remove(item);
                _context.SaveChanges();
            }
            LoadData();
        }

        private void DataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox tb)
            {
                tb.KeyPress -= TbOnlyDigits_KeyPress;
                tb.KeyPress -= TbDate_KeyPress;

                string colName = dataGridView1.CurrentCell.OwningColumn.Name;
                if (colName == "КодЗаказа" || colName == "КодОфицианта" || colName == "КодСотрудника")
                    tb.KeyPress += TbOnlyDigits_KeyPress;
                else if (colName == "ДатаЗаказа")
                    tb.KeyPress += TbDate_KeyPress;
            }
        }

        private void TbOnlyDigits_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void TbDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;
        }
    }
}
