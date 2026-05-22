namespace OrderAndDeliverySystem.Models.Reports
{
    // This is the concrete decorator class for adding demand trends to the procurement report
    public class DemandTrendsDecorator : ReportDecorator
    {
        private string demandTrends;

        public DemandTrendsDecorator(Report report, string demandTrends) : base(report)
        {
            this.demandTrends = demandTrends;
        }

        public override string Generate()
        {
            return baseReport.Generate() + "\n" + "Demand Trends: " + demandTrends;
        }
    } 
}