namespace OrderAndDeliverySystem.Models.Reports
{
    // This is the concrete decorator class for adding ranked products information to the inventory report
    public class RankedProductsDecorator : ReportDecorator
    {
        private string rankedProducts;

        public RankedProductsDecorator(Report report, string rankedProducts) : base(report)
        {
            this.rankedProducts = rankedProducts;
        }

        public override string Generate()
        {
            return baseReport.Generate() + "\n" + "Ranked Products: " + rankedProducts;
        }
    } 
}