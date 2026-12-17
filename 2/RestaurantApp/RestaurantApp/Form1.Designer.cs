namespace RestaurantApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.файлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.справкаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.оПрограммеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buttonbludo = new System.Windows.Forms.Button();
            this.buttonzakaz = new System.Windows.Forms.Button();
            this.buttonsostavzakaz = new System.Windows.Forms.Button();
            this.buttonsotrudniki = new System.Windows.Forms.Button();
            this.buttonotchet = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.файлToolStripMenuItem,
            this.справкаToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            // 
            // файлToolStripMenuItem
            // 
            this.файлToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.выходToolStripMenuItem});
            this.файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            this.файлToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
            this.файлToolStripMenuItem.Text = "Файл";
            // 
            // выходToolStripMenuItem
            // 
            this.выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            this.выходToolStripMenuItem.Size = new System.Drawing.Size(108, 22);
            this.выходToolStripMenuItem.Text = "Выход";
            this.выходToolStripMenuItem.Click += new System.EventHandler(this.выходToolStripMenuItem_Click);
            // 
            // справкаToolStripMenuItem
            // 
            this.справкаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.оПрограммеToolStripMenuItem});
            this.справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            this.справкаToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.справкаToolStripMenuItem.Text = "Справка";
            // 
            // оПрограммеToolStripMenuItem
            // 
            this.оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            this.оПрограммеToolStripMenuItem.Size = new System.Drawing.Size(149, 22);
            this.оПрограммеToolStripMenuItem.Text = "О программе";
            this.оПрограммеToolStripMenuItem.Click += new System.EventHandler(this.оПрограммеToolStripMenuItem_Click);
            // 
            // buttonbludo
            // 
            this.buttonbludo.Location = new System.Drawing.Point(118, 128);
            this.buttonbludo.Name = "buttonbludo";
            this.buttonbludo.Size = new System.Drawing.Size(75, 23);
            this.buttonbludo.TabIndex = 1;
            this.buttonbludo.Text = "блюда";
            this.buttonbludo.UseVisualStyleBackColor = true;
            this.buttonbludo.Click += new System.EventHandler(this.buttonbludo_Click);
            // 
            // buttonzakaz
            // 
            this.buttonzakaz.Location = new System.Drawing.Point(467, 128);
            this.buttonzakaz.Name = "buttonzakaz";
            this.buttonzakaz.Size = new System.Drawing.Size(75, 23);
            this.buttonzakaz.TabIndex = 2;
            this.buttonzakaz.Text = "заказ";
            this.buttonzakaz.UseVisualStyleBackColor = true;
            this.buttonzakaz.Click += new System.EventHandler(this.buttonzakaz_Click);
            // 
            // buttonsostavzakaz
            // 
            this.buttonsostavzakaz.Location = new System.Drawing.Point(467, 211);
            this.buttonsostavzakaz.Name = "buttonsostavzakaz";
            this.buttonsostavzakaz.Size = new System.Drawing.Size(75, 23);
            this.buttonsostavzakaz.TabIndex = 3;
            this.buttonsostavzakaz.Text = "состав заказа";
            this.buttonsostavzakaz.UseVisualStyleBackColor = true;
            this.buttonsostavzakaz.Click += new System.EventHandler(this.buttonsostavzakaz_Click);
            // 
            // buttonsotrudniki
            // 
            this.buttonsotrudniki.Location = new System.Drawing.Point(118, 211);
            this.buttonsotrudniki.Name = "buttonsotrudniki";
            this.buttonsotrudniki.Size = new System.Drawing.Size(75, 23);
            this.buttonsotrudniki.TabIndex = 4;
            this.buttonsotrudniki.Text = "сотрудники";
            this.buttonsotrudniki.UseVisualStyleBackColor = true;
            this.buttonsotrudniki.Click += new System.EventHandler(this.buttonsotrudniki_Click);
            // 
            // buttonotchet
            // 
            this.buttonotchet.Location = new System.Drawing.Point(296, 332);
            this.buttonotchet.Name = "buttonotchet";
            this.buttonotchet.Size = new System.Drawing.Size(75, 23);
            this.buttonotchet.TabIndex = 5;
            this.buttonotchet.Text = "отчёт";
            this.buttonotchet.UseVisualStyleBackColor = true;
            this.buttonotchet.Click += new System.EventHandler(this.buttonotchet_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonotchet);
            this.Controls.Add(this.buttonsotrudniki);
            this.Controls.Add(this.buttonsostavzakaz);
            this.Controls.Add(this.buttonzakaz);
            this.Controls.Add(this.buttonbludo);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Ресторан - Главное меню";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem файлToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem выходToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem справкаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem оПрограммеToolStripMenuItem;
        private System.Windows.Forms.Button buttonbludo;
        private System.Windows.Forms.Button buttonzakaz;
        private System.Windows.Forms.Button buttonsostavzakaz;
        private System.Windows.Forms.Button buttonsotrudniki;
        private System.Windows.Forms.Button buttonotchet;
    }
}