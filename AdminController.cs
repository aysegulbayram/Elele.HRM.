// AdminController.cs
using Elele.Hrm.Application.DTOs;
using Elele.Hrm.Application.Interfaces;
using Elele.Hrm.Domain.Entities;
using Elele.Hrm.Shared.Constants;
using Elele.Hrm.WebUI.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

[Authorize(Roles = RoleConstants.Admin)]
public class AdminController : Controller
{
    private readonly IEmployeeService _employeeService;
    private readonly ILeaveRequestService _leaveRequestService;
    private readonly IAnnouncementService _announcementService;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(
        IEmployeeService employeeService,
        ILeaveRequestService leaveRequestService,
        IAnnouncementService announcementService,
        UserManager<ApplicationUser> userManager)
    {
        _employeeService = employeeService;
        _leaveRequestService = leaveRequestService;
        _announcementService = announcementService;
        _userManager = userManager;
    }

    public IActionResult Index()
    {
        return View();
    }

    // Kullanıcı Yönetimi
    public async Task<IActionResult> Users()
    {
        var users = await _employeeService.GetAllAsync();
        return View(users);
    }

    [HttpGet]
    public IActionResult CreateUser()
    {
        var model = new CreateUserViewModel
        {
            AvailableRoles = RoleConstants.AllRoles
                .Select(r => new SelectListItem
                {
                    Value = r,
                    Text = RoleConstants.GetRoleDisplayName(r)
                }).ToList()
        };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(CreateUserViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                DepartmentId = model.DepartmentId,
                HireDate = model.HireDate,
                PhoneNumber = model.Phone,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, model.Role);
                return RedirectToAction("Users");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        model.AvailableRoles = RoleConstants.AllRoles
            .Select(r => new SelectListItem
            {
                Value = r,
                Text = RoleConstants.GetRoleDisplayName(r)
            }).ToList();

        return View(model);
    }

    // İzin Yönetimi
    public async Task<IActionResult> LeaveRequests()
    {
        var requests = await _leaveRequestService.GetAllAsync();
        return View(requests);
    }

    [HttpPost]
    public async Task<IActionResult> ApproveLeave(string id)
    {
        await _leaveRequestService.ApproveLeaveRequestAsync(id);
        return RedirectToAction("LeaveRequests");
    }

    [HttpPost]
    public async Task<IActionResult> RejectLeave(string id)
    {
        await _leaveRequestService.RejectLeaveRequestAsync(id);
        return RedirectToAction("LeaveRequests");
    }

    // Duyuru Yönetimi
    public IActionResult Announcements()
    {
        var announcements = _announcementService.GetAll();
        return View(announcements);
    }

    [HttpGet]
    public IActionResult CreateAnnouncement()
    {
        return View();
    }

    [HttpPost]
    public IActionResult CreateAnnouncement(AnnouncementDto model)
    {
        if (ModelState.IsValid)
        {
            _announcementService.AddAnnouncement(model);
            return RedirectToAction("Announcements");
        }
        return View(model);
    }

    // Log Yönetimi
    public async Task<IActionResult> Logs()
    {
        // Logları getirme işlemi buraya eklenecek
        return View();
    }
}