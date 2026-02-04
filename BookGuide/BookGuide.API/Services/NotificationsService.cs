using BookGuide.API.Data;
using BookGuide.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BookGuide.API.Services
{
    public class NotificationsService
    {
        private readonly BookGuideDbContext _db;

        public NotificationsService(BookGuideDbContext db)
        {
            _db = db;
        }

        public async Task CreateAsync(int userId, string title, string message, int? userBookId)
        {
            var userExists = await _db.Users.AnyAsync(u => u.Id == userId);
            if (!userExists) return;

            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                UserBookId = userBookId,
                Type = "ReadingReminder",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            _db.Notifications.Add(notification);
            await _db.SaveChangesAsync();
        }
    }
}
