namespace Elele.Hrm.WebUI.Models.ViewModels.LeaveRequest
{
    public class ApproveRejectViewModel
    {
        public int RequestId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; } // Pending, Approved, Rejected

        public string? AdminNote { get; set; } // Formdan gelen not alanı
    }
}
