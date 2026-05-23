using Backend.Modules.Analytics.Infrastructure.Data;
using Backend.Shared.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Analytics.Handlers;

public class PlanUncompletedHandler(AnalyticsDbContext db) : INotificationHandler<PlanUncompletedEvent>
{
    public async Task Handle(PlanUncompletedEvent notification, CancellationToken cancellationToken)
    {
        await db.PlanAnalytics
            .Where(pa => pa.PlanId == notification.PlanId)
            .ExecuteDeleteAsync(cancellationToken);
    }
}
