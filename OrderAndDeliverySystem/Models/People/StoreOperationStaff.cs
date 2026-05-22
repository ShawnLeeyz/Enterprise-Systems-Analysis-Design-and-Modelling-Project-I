using OrderAndDeliverySystem.Models.Store;


namespace OrderAndDeliverySystem.Models.People
{
    // Store operations staff class has existing attributes from Person and Staff class but also has assignedTask attribute to track tasks
    public class StoreOperationStaff : Staff
    {
        private List<StaffTask> assignedTasks;

        public StoreOperationStaff(int personID, string name, string email, string password,
                                    int staffID, bool isAvailable)
            : base(personID, name, email, password, staffID, "StoreOperations", isAvailable)
        {
            assignedTasks = new List<StaffTask>();
        }

        public void UpdateOrderStatus(StaffTask task, string status)
        {
            task.Status = status;
        }
        public List<StaffTask> GetAssignedTasks()
        {
            return assignedTasks;
        }
    }
}
