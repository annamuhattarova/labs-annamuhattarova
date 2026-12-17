using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace RestaurantApp
{
    public partial class FormSotrudnikiEdit : Form
    {
        private int? id;
        public FormSotrudnikiEdit(int? id)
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
                var cmd = new OleDbCommand("SELECT * FROM Сотрудники WHERE КодСотрудника = ?", conn);
                cmd.Parameters.AddWithValue("?", id);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        txtFam.Text = r["Фамилия"].ToString();
                        txtImya.Text = r["Имя"].ToString();
                        txtOtch.Text = r["Отчество"].ToString();
                        txtDate.Text = r["ДатаРождения"].ToString();
                        txtAdres.Text = r["Адрес"].ToString();
                        txtTel.Text = r["Телефон"].ToString();
                        txtDolzhn.Text = r["Должность"].ToString();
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
                        "UPDATE Сотрудники SET Фамилия=?, Имя=?, Отчество=?, ДатаРождения=?, Адрес=?, Телефон=?, Должность=? WHERE КодСотрудника=?", conn);
                    cmd.Parameters.AddWithValue("?", txtFam.Text);
                    cmd.Parameters.AddWithValue("?", txtImya.Text);
                    cmd.Parameters.AddWithValue("?", txtOtch.Text);
                    cmd.Parameters.AddWithValue("?", txtDate.Text);
                    cmd.Parameters.AddWithValue("?", txtAdres.Text);
                    cmd.Parameters.AddWithValue("?", txtTel.Text);
                    cmd.Parameters.AddWithValue("?", txtDolzhn.Text);
                    cmd.Parameters.AddWithValue("?", id.Value);
                }
                else
                {
                    cmd = new OleDbCommand(
                        "INSERT INTO Сотрудники (Фамилия, Имя, Отчество, ДатаРождения, Адрес, Телефон, Должность) VALUES (?, ?, ?, ?, ?, ?, ?)", conn);
                    cmd.Parameters.AddWithValue("?", txtFam.Text);
                    cmd.Parameters.AddWithValue("?", txtImya.Text);
                    cmd.Parameters.AddWithValue("?", txtOtch.Text);
                    cmd.Parameters.AddWithValue("?", txtDate.Text);
                    cmd.Parameters.AddWithValue("?", txtAdres.Text);
                    cmd.Parameters.AddWithValue("?", txtTel.Text);
                    cmd.Parameters.AddWithValue("?", txtDolzhn.Text);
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