namespace _11._2
{
    partial class Reports
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.agencyDataSet = new _11._2.AgencyDataSet();
            this.объектыНедвижимостиBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.объектыНедвижимостиTableAdapter = new _11._2.AgencyDataSetTableAdapters.ОбъектыНедвижимостиTableAdapter();
            this.tableAdapterManager = new _11._2.AgencyDataSetTableAdapters.TableAdapterManager();
            ((System.ComponentModel.ISupportInitialize)(this.agencyDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.объектыНедвижимостиBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer1.LocalReport.ReportPath = "Report1.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "ReportViewer";
            this.reportViewer1.Size = new System.Drawing.Size(396, 246);
            this.reportViewer1.TabIndex = 0;
            // 
            // agencyDataSet
            // 
            this.agencyDataSet.DataSetName = "AgencyDataSet";
            this.agencyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // объектыНедвижимостиBindingSource
            // 
            this.объектыНедвижимостиBindingSource.DataMember = "ОбъектыНедвижимости";
            this.объектыНедвижимостиBindingSource.DataSource = this.agencyDataSet;
            // 
            // объектыНедвижимостиTableAdapter
            // 
            this.объектыНедвижимостиTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = _11._2.AgencyDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.КлиентыTableAdapter = null;
            this.tableAdapterManager.ОбъектыНедвижимостиTableAdapter = this.объектыНедвижимостиTableAdapter;
            this.tableAdapterManager.РиелторыTableAdapter = null;
            this.tableAdapterManager.СделкиTableAdapter = null;
            this.tableAdapterManager.ТипыНедвижимостиTableAdapter = null;
            // 
            // Reports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(673, 376);
            this.Name = "Reports";
            this.Text = "Каталог доступных объектов";
            this.Load += new System.EventHandler(this.Reports_Load);
            ((System.ComponentModel.ISupportInitialize)(this.agencyDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.объектыНедвижимостиBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private AgencyDataSet agencyDataSet;
        private System.Windows.Forms.BindingSource объектыНедвижимостиBindingSource;
        private AgencyDataSetTableAdapters.ОбъектыНедвижимостиTableAdapter объектыНедвижимостиTableAdapter;
        private AgencyDataSetTableAdapters.TableAdapterManager tableAdapterManager;
    }
}