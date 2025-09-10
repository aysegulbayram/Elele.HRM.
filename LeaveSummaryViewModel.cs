using System;
namespace Elele.Hrm.WebUI.Models.ViewModels.LeaveRequest
{
    public class LeaveSummaryViewModel
    {
        public string EmployeeName { get; set; }

        public int RemainingLeaveDays { get; set; }
        public int TotalLeave { get; set; }
        public int UsedLeave { get; set; }

        public int RemainingLeave => TotalLeave - UsedLeave;
    }
}
