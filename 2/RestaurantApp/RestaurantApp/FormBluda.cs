using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using RestaurantApp.data;

namespace RestaurantApp
{
    public partial class FormBluda : Form
    {
        private readonly RestaurantContext _context;

        public FormBluda()
        {
            InitializeComponent();
            _context = new RestaurantContext();
            dataGridView1.EditingControlShowing += DataGridView1_EditingControlShowing;
            LoadData();
        }

        private void LoadData()
        {
            dataGridView1.DataSource = _context.Bluda.AsNoTracking().ToList();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string text = txtSearch.Text.Trim();
            dataGridView1.DataSource = string.IsNullOrEmpty(text)
                ? _context.Bluda.AsNoTracking().ToList()
                : _context.Bluda.AsNoTracking().Where(b => b.НазваниеБлюда.Contains(text)).ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var f = new FormBludaEdit(null))
            {
                if (f.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["КодБлюда"].Value);
            using (var f = new FormBludaEdit(id))
            {
                if (f.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["КодБлюда"].Value);

            if (MessageBox.Show("Удалить запись?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var item = _context.Bluda.Find(id);
            if (item != null)
            {
                _context.Bluda.Remove(item);
                _context.SaveChanges();
            }
            LoadData();
        }

        private void DataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox tb)
            {
                tb.KeyPress -= TbOnlyDigits_KeyPress;
                tb.KeyPress -= TbDigitsAndSlash_KeyPress;

                string colName = dataGridView1.CurrentCell.OwningColumn.Name;
                if (colName == "КодБлюда" || colName == "Стоимость")
                    tb.KeyPress += TbOnlyDigits_KeyPress;
                else if (colName == "НормаРасхода")
                    tb.KeyPress += TbDigitsAndSlash_KeyPress;
            }
        }

        private void TbOnlyDigits_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void TbDigitsAndSlash_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '/')
                e.Handled = true;
        }
    }
}
