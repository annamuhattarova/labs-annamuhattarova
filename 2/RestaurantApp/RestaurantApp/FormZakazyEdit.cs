using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace RestaurantApp
{
    public partial class FormZakazyEdit : Form
    {
        private int? id;
        public FormZakazyEdit(int? id)
        {
            InitializeComponent();
            this.id = id;
            if (id.HasValue) LoadRecord(id.Value);
        }

        private void LoadRecord(int id)
        {
            using (var conn = new OleDbConnection(DbConfig.ConnString))
            {
                conn.Open();
                var cmd = new OleDbCommand("SELECT * FROM Заказы WHERE КодЗаказа = ?", conn);
                cmd.Parameters.AddWithValue("?", id);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        txtDate.Text = r["ДатаЗаказа"].ToString();
                        txtOfic.Text = r["КодОфицианта"].ToString();
                        txtSotr.Text = r["КодСотрудника"].ToString();
                    }
                }
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            using (var conn = new OleDbConnection(DbConfig.ConnString))
            {
                conn.Open();
                OleDbCommand cmd;
                if (id.HasValue)
                {
                    cmd = new OleDbCommand(
                        "UPDATE Заказы SET ДатаЗаказа=?, КодОфицианта=?, КодСотрудника=? WHERE КодЗаказа=?", conn);
                    cmd.Parameters.AddWithValue("?", txtDate.Text);
                    cmd.Parameters.AddWithValue("?", txtOfic.Text);
                    cmd.Parameters.AddWithValue("?", txtSotr.Text);
                    cmd.Parameters.AddWithValue("?", id.Value);
                }
                else
                {
                    cmd = new OleDbCommand(
                        "INSERT INTO Заказы (ДатаЗаказа, КодОфицианта, КодСотрудника) VALUES (?, ?, ?)", conn);
                    cmd.Parameters.AddWithValue("?", txtDate.Text);
                    cmd.Parameters.AddWithValue("?", txtOfic.Text);
                    cmd.Parameters.AddWithValue("?", txtSotr.Text);
                }
                cmd.ExecuteNonQuery();
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}