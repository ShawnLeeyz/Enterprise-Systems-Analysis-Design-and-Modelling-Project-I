using OrderAndDeliverySystem.Models.Reports;

namespace OrderAndDeliverySystem.Models.People
{
    public class ProcurementSpecialist : Staff
    {
        private List<int> assignedStoreLocations;

        public ProcurementSpecialist(int personID, string name, string email, string password, int staffID, bool isAvailable)
            : base(personID, name, email, password, staffID, "ProcurementSpecialist", isAvailable)
        {
            assignedStoreLocations = new List<int>();
        }

        public void ViewProductInventory() { }
        public void ViewSupplierData() { }
        public ProcurementReport GenerateReport()
        {
            return null;
        }
        public List<int> GetAssignedStoreLocations()
        {
            return assignedStoreLocations;
        }
    }
}
