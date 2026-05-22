namespace OrderAndDeliverySystem.Models.Reports
{
    // This is the concrete decorator class for adding outstanding POs information to the procurement report
    public class OutstandingPOsDecorator : ReportDecorator
    {
        private string outstandingPOs;

        public OutstandingPOsDecorator(Report report, string outstandingPOs) : base(report)
        {
            this.outstandingPOs = outstandingPOs;
        }

        public override string Generate()
        {
            return baseReport.Generate() + "\n" + "Outstanding POs: " + outstandingPOs;
        }
    } 
}