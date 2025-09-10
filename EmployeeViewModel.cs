using System;

namespace Elele.Hrm.WebUI.Models.ViewModels.Employee
{
    public class EmployeeViewModel
    {
        public string Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }
       
        public string Department { get; set; }
        public string ManagerName { get; set; }

        public DateTime StartDate { get; set; }

        public int TotalLeaveDays { get; set; }

        public int RemainingLeaveDays { get; set; }
    }
}
