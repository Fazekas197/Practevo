namespace Backend.Shared.Events;

using MediatR;

public record PlanUncompletedEvent(long PlanId) : INotification;
