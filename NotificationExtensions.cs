using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

public static class NotificationExtensions
{
    public static void SetNotification(this Controller controller, string message, string type = "success")
    {
        controller.TempData["NotificationMessage"] = message;
        controller.TempData["NotificationType"] = type;
    }

    public static string GetNotificationMessage(this ITempDataDictionary tempData)
    {
        return tempData["NotificationMessage"]?.ToString() ?? string.Empty;
    }

    public static string GetNotificationType(this ITempDataDictionary tempData)
    {
        return tempData["NotificationType"]?.ToString() ?? "info";
    }
}
