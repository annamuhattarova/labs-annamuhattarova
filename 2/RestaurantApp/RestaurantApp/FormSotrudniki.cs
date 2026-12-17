using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace RestaurantApp
{
    public partial class FormSotrudniki : Form
    {
        private DataTable dt;
        public FormSotrudniki()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var conn = new OleDbConnection(DbConfig.ConnString))
            {
                conn.Open();
                var adapter = new OleDbDataAdapter("SELECT * FROM Сотрудники", conn);
                dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (dt == null) return;
            string text = txtSearch.Text.Trim().Replace("'", "''");
            dt.DefaultView.RowFilter = string.IsNullOrEmpty(text)
                ? ""
                : $"Фамилия LIKE '%{text}%'";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var f = new FormSotrudnikiEdit(null))
            {
                if (f.ShowDialog() == DialogResult.OK) LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["КодСотрудника"].Value);
            using (var f = new FormSotrudnikiEdit(id))
            {
                if (f.ShowDialog() == DialogResult.OK) LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["КодСотрудника"].Value);
            if (MessageBox.Show("Удалить запись?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            using (var conn = new OleDbConnection(DbConfig.ConnString))
            {
                conn.Open();
                var cmd = new OleDbCommand("DELETE FROM Сотрудники WHERE КодСотрудника = ?", conn);
                cmd.Parameters.AddWithValue("?", id);
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }
    }
}