using Elele.Hrm.Application.DTOs;
using Elele.Hrm.Application.Interfaces;
using Elele.Hrm.WebUI.Models.ViewModels.LeaveRequest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Elele.Hrm.WebUI.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly ILeaveRequestService _leaveService;

        public EmployeeController(IEmployeeService employeeService, ILeaveRequestService leaveService)
        {
            _employeeService = employeeService;
            _leaveService = leaveService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst("sub")?.Value;
            var employee = await _employeeService.GetByIdAsync(userId);
            return View(employee);
        }

        public IActionResult About()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CreateLeaveRequest()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateLeaveRequest(LeaveRequestDto request)
        {
            if (ModelState.IsValid)
            {
                request.EmployeeId = User.FindFirst("sub")?.Value!;
                request.CreatedDate = DateTime.Now;
                request.Status = Domain.Enums.LeaveStatus.Pending;
                await _leaveService.CreateAsync(request);
                return RedirectToAction("MyLeaveRequests", "LeaveRequest");
            }

            return View(request);
        }

        public async Task<IActionResult> LeaveSummary()
        {
            var userId = User.FindFirst("sub")?.Value;
            var requests = await _leaveService.GetByEmployeeIdAsync(userId);
            var used = requests.Count(x => x.Status == Domain.Enums.LeaveStatus.Approved);
            var model = new LeaveSummaryViewModel
            {
                TotalLeave = 20,
                UsedLeave = used
            };
            return View(model);
        }
    }
}
