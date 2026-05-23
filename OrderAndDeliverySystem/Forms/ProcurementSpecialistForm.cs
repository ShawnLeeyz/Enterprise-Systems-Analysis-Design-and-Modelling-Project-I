using System;
using System.Windows.Forms;
using OrderAndDeliverySystem.Services;
using OrderAndDeliverySystem.Models.People;
using OrderAndDeliverySystem.Models.Reports;

namespace OrderAndDeliverySystem.Forms
{
    public partial class ProcurementSpecialistForm : Form
    {
        private ReportService reportService;
        private ProcurementSpecialist procurementSpecialist;

        public ProcurementSpecialistForm(Staff staff)
        {
            InitializeComponent();
            reportService = new ReportService();
            procurementSpecialist = (ProcurementSpecialist)staff;
        }

        // Report button functionality where it generates an procurement report using the Factory Method pattern via ReportService and displays it
        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            // Factory Method Pattern, ReportService delegates to ProcurementReportCreator
            Report report = reportService.GenerateReport("Procurement");
            ProcurementReport procurementReport = (ProcurementReport)report;

            // Get input from fields and set to report
            procurementReport.StockLevels = txtStockLevels.Text.Trim();

            // Apply the decorators
            Report decoratedReport = reportService.DecorateProcurementReport(procurementReport, cbDemandTrends.Checked, txtDemandTrends.Text.Trim(),
                cbOutstandingPOs.Checked, txtOutstandingPOs.Text.Trim());


            // Generate and display the report
            rtbOutput.AppendText($"Creator Used : InventoryReportCreator\r\n");
            rtbOutput.AppendText($"Generated At : {DateTime.Now:dd MMM yyyy HH:mm:ss}\r\n");
            rtbOutput.AppendText($"─────────────────────────────────────────\r\n");
            rtbOutput.AppendText(decoratedReport.Generate());
            rtbOutput.AppendText("\n\n");
        }

    }
}