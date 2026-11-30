using backend.Api.Data;
using backend.Api.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Api.Controllers;

[ApiController, Route("api/notifications"), Authorize]
public sealed class NotificationsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var inbox = db.Notifications.Where(item => item.UserId == User.UserId());
        return Ok(new
        {
            unread = await inbox.CountAsync(item => item.ReadAt == null),
            items = await inbox.OrderByDescending(item => item.Id).Take(100)
                .Select(item => new { item.Id, item.ProjectId, item.TaskId, item.Kind, item.Message, item.CreatedAt, item.ReadAt })
                .ToListAsync()
        });
    }

    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> Read(int id)
    {
        await db.Notifications.Where(item => item.UserId == User.UserId() && item.Id == id && item.ReadAt == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(item => item.ReadAt, DateTime.UtcNow));
        return NoContent();
    }

    [HttpPut("read-all")]
    public async Task<IActionResult> ReadAll()
    {
        await db.Notifications.Where(item => item.UserId == User.UserId() && item.ReadAt == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(item => item.ReadAt, DateTime.UtcNow));
        return NoContent();
    }
}
