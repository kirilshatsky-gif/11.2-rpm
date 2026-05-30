using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _11._2
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void объектыНедвижимостиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.объектыНедвижимостиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.agencyDataSet);

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "agencyDataSet.ОбъектыНедвижимости". При необходимости она может быть перемещена или удалена.
            this.объектыНедвижимостиTableAdapter.Fill(this.agencyDataSet.ОбъектыНедвижимости);

        }
    }
}
