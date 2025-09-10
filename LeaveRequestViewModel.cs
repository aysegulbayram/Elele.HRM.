using System;
using System.ComponentModel.DataAnnotations;

namespace Elele.Hrm.WebUI.Models.ViewModels.LeaveRequest
{
    public class LeaveRequestViewModel
    {
        public int Id { get; set; }

        public string EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public string Status { get; set; } // Pending, Approved, Rejected

        public string ManagerName { get; set; }

        public string AdminNote { get; set; }
    }
}
