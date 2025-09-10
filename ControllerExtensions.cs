using Microsoft.AspNetCore.Mvc;

public static class ControllerExtensions
{
    public static IActionResult ToJsonResult(this Controller controller, bool success, string message)
    {
        return controller.Json(new
        {
            Success = success,
            Message = message
        });
    }

    public static void AddModelErrors(this Controller controller, IEnumerable<string> errors)
    {
        foreach (var error in errors)
        {
            controller.ModelState.AddModelError(string.Empty, error);
        }
    }
}
