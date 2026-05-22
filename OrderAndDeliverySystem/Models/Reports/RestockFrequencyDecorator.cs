namespace OrderAndDeliverySystem.Models.Reports
{
    // This is the concrete decorator class for adding restock frequency information to the inventory report
    public class RestockFrequencyDecorator : ReportDecorator
    {
        private string restockFrequency;

        public RestockFrequencyDecorator(Report report, string restockFrequency) : base(report)
        {
            this.restockFrequency = restockFrequency;
        }

        public override string Generate()
        {
            return baseReport.Generate() + "\n" + "Restock Frequency: " + restockFrequency;
        }
    } 
}