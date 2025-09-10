using Elele.Hrm.Application.DTOs;
using Elele.Hrm.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Elele.Hrm.WebUI.Models.ViewModels.LeaveRequest;
namespace Elele.Hrm.WebUI.Controllers
{
    [Authorize]
    public class LeaveRequestController : Controller
    {
        private readonly ILeaveRequestService _leaveService;

        public LeaveRequestController(ILeaveRequestService leaveService)
        {
            _leaveService = leaveService;
        }

        // Tüm izinler
        public async Task<IActionResult> Index()
        {
            var list = await _leaveService.GetAllAsync();
            return View(list);
        }

        // Çalışanın kendi izinleri
        public async Task<IActionResult> MyLeaveRequests()
        {
            var userId = User.FindFirst("sub")?.Value;
            if (userId == null) return RedirectToAction("Login", "Account");

            var myRequests = await _leaveService.GetByEmployeeIdAsync(userId);
            return View(myRequests);
        }

        // Admin için izin tablosu
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminApproval()
        {
            var all = await _leaveService.GetAllAsync();
            return View(all);
        }

        // Manager için izin onay ekranı
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> ManagerApproval()
        {
            var managerId = User.FindFirst("sub")?.Value;
            var all = await _leaveService.GetAllAsync();
            var filtered = all.Where(x => x.ManagerId == managerId && x.Status == Domain.Enums.LeaveStatus.Pending).ToList();
            return View(filtered);
        }

        // Onay / Reddet
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Approve(string id)
        {
            await _leaveService.ApproveLeaveRequestAsync(id);
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Reject(string id)
        {
            await _leaveService.RejectLeaveRequestAsync(id);
            return RedirectToAction("Index");
        }
    }
}
