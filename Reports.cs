using Microsoft.Reporting.WinForms;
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
    public partial class Reports : Form
    {
        public Reports()
        {
            InitializeComponent();
            this.Controls.Add(reportViewer1);
            reportViewer1.Dock = DockStyle.Fill; // Растягиваем на всё окно
        }

        private void Reports_Load(object sender, EventArgs e)
        {
            try
            {
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.ReportPath = "Report1.rdlc";
                this.объектыНедвижимостиTableAdapter.Fill(this.agencyDataSet.ОбъектыНедвижимости);
                ReportDataSource rds = new ReportDataSource("dsProperties", (DataTable)this.agencyDataSet.ОбъектыНедвижимости);
                reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке отчета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void объектыНедвижимостиBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.объектыНедвижимостиBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.agencyDataSet);

        }
    }
}
