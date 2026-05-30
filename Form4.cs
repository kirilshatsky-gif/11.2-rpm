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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void риелторыBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.риелторыBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.agencyDataSet);

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "agencyDataSet.Риелторы". При необходимости она может быть перемещена или удалена.
            this.риелторыTableAdapter.Fill(this.agencyDataSet.Риелторы);

        }
    }
}
