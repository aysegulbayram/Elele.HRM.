using System.Collections.Generic;
using Elele.Hrm.WebUI.Models.ViewModels.LeaveRequest;

namespace Elele.Hrm.WebUI.Models.ViewModels.LeaveRequest
{
    public class LeaveTableViewModel
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; }
        public string LeaveType { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public string Status { get; set; } // "Pending", "Approved", "Rejected"
    }
}