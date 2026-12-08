using MediatR;

using TBSCore.Domain.Common;

namespace TBSCore.Application.Common;

public sealed record DomainEventNotification<TDomainEvent>(TDomainEvent DomainEvent) : INotification
    where TDomainEvent : IDomainEvent;