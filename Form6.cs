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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void типыНедвижимостиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.типыНедвижимостиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.agencyDataSet);

        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "agencyDataSet.ТипыНедвижимости". При необходимости она может быть перемещена или удалена.
            this.типыНедвижимостиTableAdapter.Fill(this.agencyDataSet.ТипыНедвижимости);

        }
    }
}
