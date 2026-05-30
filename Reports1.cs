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
    public partial class Reports1 : Form
    {
        public Reports1()
        {
            InitializeComponent();
            this.Controls.Add(reportViewer1);
            reportViewer1.Dock = DockStyle.Fill;
        }

        private void риелторыBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.риелторыBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.agencyDataSet);

        }

        private void Reports1_Load(object sender, EventArgs e)
        {
            try
            {
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.ReportPath = "Report2.rdlc";
                this.риелторыTableAdapter.Fill(this.agencyDataSet.Риелторы);
                ReportDataSource rds = new ReportDataSource("DataSet1", (DataTable)this.agencyDataSet.Риелторы);
                reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке отчета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
