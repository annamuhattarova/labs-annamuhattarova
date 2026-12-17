namespace RestaurantApp
{
    partial class FormZakazyEdit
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
            this.txtDate = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtOfic = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSotr = new System.Windows.Forms.TextBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.AutoSize = true;
            this.label1.Text = "Дата заказа";
            this.txtDate.Location = new System.Drawing.Point(120, 17);
            this.txtDate.Name = "txtDate";
            this.txtDate.Size = new System.Drawing.Size(250, 20);
            this.label2.Location = new System.Drawing.Point(20, 50);
            this.label2.AutoSize = true;
            this.label2.Text = "Код официанта";
            this.txtOfic.Location = new System.Drawing.Point(120, 47);
            this.txtOfic.Name = "txtOfic";
            this.txtOfic.Size = new System.Drawing.Size(250, 20);
            this.label3.Location = new System.Drawing.Point(20, 80);
            this.label3.AutoSize = true;
            this.label3.Text = "Код сотрудника";
            this.txtSotr.Location = new System.Drawing.Point(120, 77);
            this.txtSotr.Name = "txtSotr";
            this.txtSotr.Size = new System.Drawing.Size(250, 20);
            this.btnOk.Location = new System.Drawing.Point(120, 120);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(90, 25);
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            this.btnCancel.Location = new System.Drawing.Point(280, 120);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 25);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 170);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.txtSotr);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtOfic);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtDate);
            this.Controls.Add(this.label1);
            this.Name = "FormZakazyEdit";
            this.Text = "Заказ";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtOfic;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSotr;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}