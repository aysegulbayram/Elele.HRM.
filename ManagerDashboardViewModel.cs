using System;

namespace Elele.Hrm.WebUI.Models.ViewModels.Manager
{
    /// <summary>
    /// Manager panelinde gösterilecek özet istatistikleri temsil eder.
    /// </summary>
    public class ManagerDashboardViewModel
    {
        /// <summary>
        /// Manager'ın adı ve soyadı.
        /// </summary>
        public string ManagerName { get; set; }

        /// <summary>
        /// Manager'a bağlı toplam personel sayısı.
        /// </summary>
        public int TotalEmployees { get; set; }

        /// <summary>
        /// Onay bekleyen izin talepleri.
        /// </summary>
        public int PendingRequests { get; set; }

        /// <summary>
        /// Onaylanmış izin talepleri.
        /// </summary>
        public int ApprovedRequests { get; set; }
    }
}
