namespace OrderAndDeliverySystem.Models.Reports
{
    // This class the is the base decorator class for reports
    public abstract class ReportDecorator : Report
    {
        protected Report baseReport; //Reference to the report being decorated

        // The constructor initializes the decorator with the report it will wrap, this is the base component of the decorator pattern
        public ReportDecorator(Report report) : base()
        {
            this.baseReport = report;
        }


        public override string Generate()
        {
            return baseReport.Generate();
        }
    }
}