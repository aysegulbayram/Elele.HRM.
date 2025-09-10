using System.Collections.Generic;

namespace Elele.Hrm.WebUI.Models.ViewModels.Employee
{
    public class PersonalDashboardViewModel
    {
        public string WelcomeMessage { get; set; }

        public int DaysWorked { get; set; }

        public int RemainingLeaveDays { get; set; }

        public List<string> Notifications { get; set; } = new();
        public string FullName { get; set; }

 
        public DateTime HireDate { get; set; }

        public string ManagerName { get; set; }

        public int TotalDaysWorked
        {
            get
            {
                return (DateTime.Today - HireDate).Days;
            }
        }
    }
}
