using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace RestaurantApp
{
    public partial class FormBludaEdit : Form
    {
        private int? id;

        public FormBludaEdit(int? id)
        {
            InitializeComponent();
            this.id = id;
            if (id.HasValue)
                LoadRecord(id.Value);
        }

        private void LoadRecord(int id)
        {
            using (var conn = new OleDbConnection(DbConfig.ConnString))
            {
                conn.Open();
                var cmd = new OleDbCommand("SELECT * FROM Блюда WHERE КодБлюда = ?", conn);
                cmd.Parameters.AddWithValue("?", id);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        txtName.Text = r["НазваниеБлюда"].ToString();
                        txtProducts.Text = r["ПереченьПродуктов"].ToString();
                        txtNorm.Text = r["НормаРасхода"].ToString();
                        txtCost.Text = r["Стоимость"].ToString();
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
                        "UPDATE Блюда SET НазваниеБлюда=?, ПереченьПродуктов=?, НормаРасхода=?, Стоимость=? WHERE КодБлюда=?", conn);
                    cmd.Parameters.AddWithValue("?", txtName.Text);
                    cmd.Parameters.AddWithValue("?", txtProducts.Text);
                    cmd.Parameters.AddWithValue("?", txtNorm.Text);
                    cmd.Parameters.AddWithValue("?", txtCost.Text);
                    cmd.Parameters.AddWithValue("?", id.Value);
                }
                else
                {
                    cmd = new OleDbCommand(
                        "INSERT INTO Блюда (НазваниеБлюда, ПереченьПродуктов, НормаРасхода, Стоимость) VALUES (?, ?, ?, ?)", conn);
                    cmd.Parameters.AddWithValue("?", txtName.Text);
                    cmd.Parameters.AddWithValue("?", txtProducts.Text);
                    cmd.Parameters.AddWithValue("?", txtNorm.Text);
                    cmd.Parameters.AddWithValue("?", txtCost.Text);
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