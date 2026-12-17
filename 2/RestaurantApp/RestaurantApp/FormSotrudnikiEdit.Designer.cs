namespace RestaurantApp
{
    partial class FormSotrudnikiEdit
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtFam = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtImya = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtOtch = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDate = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTel = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtDolzhn = new System.Windows.Forms.TextBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.AutoSize = true;
            this.label1.Text = "Фамилия";
            this.txtFam.Location = new System.Drawing.Point(120, 17);
            this.txtFam.Name = "txtFam";
            this.txtFam.Size = new System.Drawing.Size(250, 20);
            this.label2.Location = new System.Drawing.Point(20, 50);
            this.label2.AutoSize = true;
            this.label2.Text = "Имя";
            this.txtImya.Location = new System.Drawing.Point(120, 47);
            this.txtImya.Name = "txtImya";
            this.txtImya.Size = new System.Drawing.Size(250, 20);
            this.label3.Location = new System.Drawing.Point(20, 80);
            this.label3.AutoSize = true;
            this.label3.Text = "Отчество";
            this.txtOtch.Location = new System.Drawing.Point(120, 77);
            this.txtOtch.Name = "txtOtch";
            this.txtOtch.Size = new System.Drawing.Size(250, 20);
            this.label4.Location = new System.Drawing.Point(20, 110);
            this.label4.AutoSize = true;
            this.label4.Text = "Дата рождения";
            this.txtDate.Location = new System.Drawing.Point(120, 107);
            this.txtDate.Name = "txtDate";
            this.txtDate.Size = new System.Drawing.Size(250, 20);
            this.label5.Location = new System.Drawing.Point(20, 140);
            this.label5.AutoSize = true;
            this.label5.Text = "Адрес";
            this.txtAdres.Location = new System.Drawing.Point(120, 137);
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.Size = new System.Drawing.Size(250, 20);
            this.label6.Location = new System.Drawing.Point(20, 170);
            this.label6.AutoSize = true;
            this.label6.Text = "Телефон";
            this.txtTel.Location = new System.Drawing.Point(120, 167);
            this.txtTel.Name = "txtTel";
            this.txtTel.Size = new System.Drawing.Size(250, 20);
            this.label7.Location = new System.Drawing.Point(20, 200);
            this.label7.AutoSize = true;
            this.label7.Text = "Должность";
            this.txtDolzhn.Location = new System.Drawing.Point(120, 197);
            this.txtDolzhn.Name = "txtDolzhn";
            this.txtDolzhn.Size = new System.Drawing.Size(250, 20);
            this.btnOk.Location = new System.Drawing.Point(120, 240);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(90, 25);
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            this.btnCancel.Location = new System.Drawing.Point(280, 240);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 25);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 290);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.txtDolzhn);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtTel);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtAdres);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtDate);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtOtch);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtImya);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtFam);
            this.Controls.Add(this.label1);
            this.Name = "FormSotrudnikiEdit";
            this.Text = "Сотрудник";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFam;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtImya;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtOtch;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtTel;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtDolzhn;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}