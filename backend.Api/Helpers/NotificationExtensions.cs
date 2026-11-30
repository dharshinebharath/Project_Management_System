using backend.Api.Data;
using backend.Api.Models;

namespace backend.Api.Helpers;

public static class NotificationExtensions
{
    public static void Notify(this AppDbContext db, int? userId, int projectId, int? taskId, string kind, string message)
    {
        if (userId is int recipient)
            db.Notifications.Add(new UserNotification
            {
                UserId = recipient, ProjectId = projectId, TaskId = taskId, Kind = kind, Message = message
            });
    }
}
