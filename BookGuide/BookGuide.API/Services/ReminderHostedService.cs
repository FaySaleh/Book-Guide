using BookGuide.API.Data;
using BookGuide.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BookGuide.API.Services
{
    public class ReminderHostedService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public ReminderHostedService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                await Run(stoppingToken);
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
        }

        private async Task Run(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<BookGuideDbContext>();
            var notifications = scope.ServiceProvider.GetRequiredService<NotificationsService>();

            const int days = 3;
            var threshold = DateTime.UtcNow.AddDays(-days);

            var books = await db.UserBooks
                .Where(ub =>
                    ub.Status == (int)ReadingStatus.Reading &&
                    (ub.LastReadAt == null || ub.LastReadAt < threshold))
                .Select(ub => new
                {
                    ub.Id,
                    ub.UserId,
                    ub.Title
                })
                .ToListAsync(ct);

            foreach (var ub in books)
            {
                var alreadySent = await db.Notifications.AnyAsync(n =>
                    n.UserId == ub.UserId &&
                    n.UserBookId == ub.Id &&
                    n.Type == "ReadingReminder" &&
                    n.CreatedAt >= threshold,
                    ct);

                if (alreadySent) continue;

                await notifications.CreateAsync(
                    userId: ub.UserId,
                    title: "Reading reminder",
                    message: $"Three days have passed, and you haven't read  \"{ub.Title}\" ",
                    userBookId: ub.Id
                );
            }
        }
    }
}
