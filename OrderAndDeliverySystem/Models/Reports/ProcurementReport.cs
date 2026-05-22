using System;
using System.Collections.Generic;
using OrderAndDeliverySystem.Models.People;

namespace OrderAndDeliverySystem.Models.Reports
{
    // The ProcurementReport class has all the necessary properties for a procurement report
    public class ProcurementReport : Report
    {
        private string stockLevels;

        // Default constructor for the ProcurementReportCreator class, since in factory method,
        // the createReport method needs to have no parameters could its the base template method for initalizing the reports
        public ProcurementReport() : base(){}

        public ProcurementReport(int reportID, Staff generatedBy, string title, string stockLevels)
            : base(reportID, generatedBy, title, string.Empty)
        {
            this.stockLevels = stockLevels;
        }

        public string StockLevels
        {
            get { return stockLevels; }
            set { stockLevels = value; }
        }   

        // The Generate method compiles the procurement report data into a formatted string, this is the base component
        public override string Generate()
        {
            return "Stock Levels: " + stockLevels;
        }
    }
}
