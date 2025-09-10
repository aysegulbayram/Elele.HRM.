using Elele.Hrm.Application.DTOs;
using Elele.Hrm.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elele.Hrm.WebUI.Controllers
{
    [Authorize(Roles = "Manager")]
    public class ManagerController : Controller
    {
        private readonly IManagerService _managerService;
        private readonly ILeaveRequestService _leaveRequestService;

        public ManagerController(IManagerService managerService, ILeaveRequestService leaveRequestService)
        {
            _managerService = managerService;
            _leaveRequestService = leaveRequestService;
        }

        public async Task<IActionResult> Index()
        {
            var currentUserId = User.FindFirst("sub")?.Value;
            if (currentUserId == null) return RedirectToAction("Login", "Account");

            var manager = await _managerService.GetByIdWithEmployeesAsync(currentUserId);
            return View(manager);
        }

        public async Task<IActionResult> PendingRequests()
        {
            var currentUserId = User.FindFirst("sub")?.Value;
            var allRequests = await _leaveRequestService.GetAllAsync();
            var myPending = allRequests
                .Where(r => r.ManagerId == currentUserId && r.Status == Domain.Enums.LeaveStatus.Pending)
                .ToList();

            return View(myPending);
        }

        public async Task<IActionResult> Approve(string id)
        {
            await _leaveRequestService.ApproveLeaveRequestAsync(id);
            return RedirectToAction("PendingRequests");
        }

        public async Task<IActionResult> Reject(string id)
        {
            await _leaveRequestService.RejectLeaveRequestAsync(id);
            return RedirectToAction("PendingRequests");
        }

        public async Task<IActionResult> LeaveReview(string id)
        {
            var leave = await _leaveRequestService.GetByIdAsync(id);
            return View(leave);
        }
    }
}
