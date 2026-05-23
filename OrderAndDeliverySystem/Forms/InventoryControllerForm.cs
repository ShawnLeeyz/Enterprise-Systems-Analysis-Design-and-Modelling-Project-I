using System;
using System.Windows.Forms;
using OrderAndDeliverySystem.Services;
using OrderAndDeliverySystem.Models.People;
using OrderAndDeliverySystem.Models.Reports;
using System.Runtime.CompilerServices;

namespace OrderAndDeliverySystem.Forms
{
    public partial class InventoryControllerForm : Form
    {
        private ReportService reportService;
        private InventoryController inventoryController;

        public InventoryControllerForm(Staff staff)
        {
            InitializeComponent();
            reportService = new ReportService();
            inventoryController = (InventoryController)staff;
        }

        // Report button functionality where it generates an InventoryReport using the Factory Method pattern via ReportService and displays it
        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            // Factory Method Pattern - ReportService delegates to InventoryReportCreator
            Report report = reportService.GenerateReport("Inventory");
            InventoryReport inventoryReport = (InventoryReport)report;

            // Get input from fields and set to report
            inventoryReport.CurrentStockSummary = txtCurrentStockSummary.Text.Trim();
            inventoryReport.StoreLocations = txtStoreLocations.Text.Trim();

            // Apply the decorators
            Report decoratedReport = reportService.DecorateInventoryReport(inventoryReport, cbRankedProducts.Checked, txtRankedProducts.Text.Trim(), 
                cbRestockFrequency.Checked, txtRestockFrequency.Text.Trim()); 
            

            // Generate and display the report
            rtbOutput.AppendText($"Creator Used : InventoryReportCreator\r\n");
            rtbOutput.AppendText($"Generated At : {DateTime.Now:dd MMM yyyy HH:mm:ss}\r\n");
            rtbOutput.AppendText($"─────────────────────────────────────────\r\n");
            rtbOutput.AppendText(decoratedReport.Generate());
            rtbOutput.AppendText("\n\n");
        }   
    }
}   