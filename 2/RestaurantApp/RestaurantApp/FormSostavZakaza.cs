using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace RestaurantApp
{
    public partial class FormSostavZakaza : Form
    {
        private DataTable dt;

        public FormSostavZakaza()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var conn = new OleDbConnection(DbConfig.ConnString))
            {
                conn.Open();
                var adapter = new OleDbDataAdapter("SELECT * FROM СоставЗаказа", conn);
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
                : $"Convert(КодЗаказа, 'System.String') LIKE '%{text}%'";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Простое добавление прямо через DataTable
            var row = dt.NewRow();
            row["КодБлюда"] = 0;
            row["Количество"] = 0;
            row["КодЗаказа"] = 0;
            row["Цена"] = 0;
            row["Сумма"] = 0;
            dt.Rows.Add(row);

            using (var conn = new OleDbConnection(DbConfig.ConnString))
            {
                conn.Open();
                var adapter = new OleDbDataAdapter("SELECT * FROM СоставЗаказа", conn);
                var builder = new OleDbCommandBuilder(adapter);
                adapter.Update(dt);
            }
            LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["КодСоставаЗаказа"].Value);

            using (var conn = new OleDbConnection(DbConfig.ConnString))
            {
                conn.Open();
                var adapter = new OleDbDataAdapter("SELECT * FROM СоставЗаказа", conn);
                var builder = new OleDbCommandBuilder(adapter);
                adapter.Update(dt);
            }
            MessageBox.Show("Изменения сохранены.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["КодСоставаЗаказа"].Value);

            if (MessageBox.Show("Удалить запись?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            using (var conn = new OleDbConnection(DbConfig.ConnString))
            {
                conn.Open();
                var cmd = new OleDbCommand("DELETE FROM СоставЗаказа WHERE КодСоставаЗаказа = ?", conn);
                cmd.Parameters.AddWithValue("?", id);
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }
    }
}