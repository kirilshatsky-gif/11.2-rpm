namespace _11._2
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.таблицыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.типыНедвижиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.объектынеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.клиентыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.риелторыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сделкиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.отчетыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.каталогДоступныхОбъектовToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.каталогРиелторовToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.таблицыToolStripMenuItem,
            this.отчетыToolStripMenuItem,
            this.выходToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(289, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // таблицыToolStripMenuItem
            // 
            this.таблицыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.типыНедвижиToolStripMenuItem,
            this.объектынеToolStripMenuItem,
            this.клиентыToolStripMenuItem,
            this.риелторыToolStripMenuItem,
            this.сделкиToolStripMenuItem});
            this.таблицыToolStripMenuItem.Name = "таблицыToolStripMenuItem";
            this.таблицыToolStripMenuItem.Size = new System.Drawing.Size(69, 20);
            this.таблицыToolStripMenuItem.Text = "Таблицы";
            // 
            // типыНедвижиToolStripMenuItem
            // 
            this.типыНедвижиToolStripMenuItem.Name = "типыНедвижиToolStripMenuItem";
            this.типыНедвижиToolStripMenuItem.Size = new System.Drawing.Size(212, 22);
            this.типыНедвижиToolStripMenuItem.Text = "Типы_Недвижимости";
            this.типыНедвижиToolStripMenuItem.Click += new System.EventHandler(this.типыНедвижиToolStripMenuItem_Click);
            // 
            // объектынеToolStripMenuItem
            // 
            this.объектынеToolStripMenuItem.Name = "объектынеToolStripMenuItem";
            this.объектынеToolStripMenuItem.Size = new System.Drawing.Size(212, 22);
            this.объектынеToolStripMenuItem.Text = "Объекты_Недвижимости";
            this.объектынеToolStripMenuItem.Click += new System.EventHandler(this.объектынеToolStripMenuItem_Click);
            // 
            // клиентыToolStripMenuItem
            // 
            this.клиентыToolStripMenuItem.Name = "клиентыToolStripMenuItem";
            this.клиентыToolStripMenuItem.Size = new System.Drawing.Size(212, 22);
            this.клиентыToolStripMenuItem.Text = "Клиенты";
            this.клиентыToolStripMenuItem.Click += new System.EventHandler(this.клиентыToolStripMenuItem_Click);
            // 
            // риелторыToolStripMenuItem
            // 
            this.риелторыToolStripMenuItem.Name = "риелторыToolStripMenuItem";
            this.риелторыToolStripMenuItem.Size = new System.Drawing.Size(212, 22);
            this.риелторыToolStripMenuItem.Text = "Риелторы";
            this.риелторыToolStripMenuItem.Click += new System.EventHandler(this.риелторыToolStripMenuItem_Click);
            // 
            // сделкиToolStripMenuItem
            // 
            this.сделкиToolStripMenuItem.Name = "сделкиToolStripMenuItem";
            this.сделкиToolStripMenuItem.Size = new System.Drawing.Size(212, 22);
            this.сделкиToolStripMenuItem.Text = "Сделки";
            this.сделкиToolStripMenuItem.Click += new System.EventHandler(this.сделкиToolStripMenuItem_Click);
            // 
            // отчетыToolStripMenuItem
            // 
            this.отчетыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.каталогДоступныхОбъектовToolStripMenuItem,
            this.каталогРиелторовToolStripMenuItem});
            this.отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            this.отчетыToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.отчетыToolStripMenuItem.Text = "Отчеты";
            // 
            // каталогДоступныхОбъектовToolStripMenuItem
            // 
            this.каталогДоступныхОбъектовToolStripMenuItem.Name = "каталогДоступныхОбъектовToolStripMenuItem";
            this.каталогДоступныхОбъектовToolStripMenuItem.Size = new System.Drawing.Size(232, 22);
            this.каталогДоступныхОбъектовToolStripMenuItem.Text = "Каталог доступных объектов";
            this.каталогДоступныхОбъектовToolStripMenuItem.Click += new System.EventHandler(this.каталогДоступныхОбъектовToolStripMenuItem_Click);
            // 
            // выходToolStripMenuItem
            // 
            this.выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            this.выходToolStripMenuItem.Size = new System.Drawing.Size(53, 20);
            this.выходToolStripMenuItem.Text = "Выход";
            this.выходToolStripMenuItem.Click += new System.EventHandler(this.выходToolStripMenuItem_Click);
            // 
            // каталогРиелторовToolStripMenuItem
            // 
            this.каталогРиелторовToolStripMenuItem.Name = "каталогРиелторовToolStripMenuItem";
            this.каталогРиелторовToolStripMenuItem.Size = new System.Drawing.Size(232, 22);
            this.каталогРиелторовToolStripMenuItem.Text = "Каталог риелторов";
            this.каталогРиелторовToolStripMenuItem.Click += new System.EventHandler(this.каталогРиелторовToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(289, 141);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Задание 3";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem таблицыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem типыНедвижиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem объектынеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem клиентыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem риелторыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сделкиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem отчетыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem выходToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem каталогДоступныхОбъектовToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem каталогРиелторовToolStripMenuItem;
    }
}

