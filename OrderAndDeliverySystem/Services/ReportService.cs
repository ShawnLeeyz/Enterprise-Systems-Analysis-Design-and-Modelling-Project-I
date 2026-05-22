using OrderAndDeliverySystem.Models.Reports;

namespace OrderAndDeliverySystem.Services
{
    // This class is the mediator between the UI and the factory creators,
    // containing the business logic for generating reports
    public class ReportService
    {
        // Generates an InventoryReport using the Factory Method pattern
        public Report GenerateInventoryReport()
        {
            ReportCreator creator = new InventoryReportCreator();
            return creator.CreateReport();
        }

        // Generates a ProcurementReport using the Factory Method pattern
        public Report GenerateProcurementReport()
        {
            ReportCreator creator = new ProcurementReportCreator();
            return creator.CreateReport();
        }

        // Decorator method for Procurement Report which implements a concrete decorator to the procurement report
        public Report DecorateProcurementReport(Report report, bool demandTrendTrue, string demandTrend, bool outstandingPOsTrue, string outstandingPOs)
        {
            if (demandTrendTrue)
            {
                report = new DemandTrendsDecorator(report, demandTrend);
            }
            if (outstandingPOsTrue)
            {
                report = new OutstandingPOsDecorator(report, outstandingPOs);
            }
            return report;
        }

        // Decorator method for Inventory Report which implements a concrete decorator to the inventory report
        public Report DecorateInventoryReport(Report report, bool rankedProductsTrue, string rankedProducts, bool restockFrequencyTrue, string restockFrequency)
        {
            if (rankedProductsTrue)
            {
                report = new RankedProductsDecorator(report, rankedProducts);
            }
            if (restockFrequencyTrue)
            {
                report = new RestockFrequencyDecorator(report, restockFrequency);
            }
            return report;
        }
    }
}