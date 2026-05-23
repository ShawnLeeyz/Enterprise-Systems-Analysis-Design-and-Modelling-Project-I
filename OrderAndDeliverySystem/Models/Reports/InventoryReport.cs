using System;
using System.Collections.Generic;
using OrderAndDeliverySystem.Models.People;

namespace OrderAndDeliverySystem.Models.Reports
{
    // InventoryReport class inherits from Report and includes specific properties related to inventory management
    public class InventoryReport : Report
    {
        private string currentStockSummary;
        private string storeLocations;


        // Default constructor for the InventoryReportCreator class, since in factory method,
        // the createReport method needs to have no parameters could its the base template method for initalizing the reports
        public InventoryReport() : base(){}

        public InventoryReport(int reportID, Staff generatedBy, string title, string currentStockSummary, string storeLocations)
        : base(reportID, generatedBy, title, string.Empty)
        {
            this.currentStockSummary = currentStockSummary;
            this.storeLocations = storeLocations;
        }

        public string CurrentStockSummary
        {
            get { return currentStockSummary; }
            set { currentStockSummary = value; }
        }

        public string StoreLocations
        {
            get { return storeLocations; }
            set { storeLocations = value; }
        }

        // The Generate method compiles the inventory report data into a formatted string, this is the base component
        public override string Generate()
        {
            return "Current Stock Summary: " + currentStockSummary + "\n" +
                "Store Locations: " + storeLocations;
        }
        

    }
}
