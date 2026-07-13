using System.Collections.Concurrent;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Origin.SharedKernel.Abstractions;

namespace Origin.Infrastructure.Persistence;

public class DomainEventDispatcher(IServiceProvider serviceProvider) : IDomainEventDispatcher
{
    private static readonly ConcurrentDictionary<Type, (Type HandlerType, MethodInfo HandleAsyncMethod)> HandlerMetadataCache = new();

    public async Task DispatchAsync(IEnumerable<object> domainEvents, CancellationToken cancellationToken = default)
    {
        foreach (var domainEvent in domainEvents)
        {
            var (handlerType, handleAsyncMethod) = HandlerMetadataCache.GetOrAdd(domainEvent.GetType(), BuildHandlerMetadata);
            var handlers = serviceProvider.GetServices(handlerType);

            foreach (var handler in handlers)
            {
                if (handler is null)
                {
                    continue;
                }

                await (Task)handleAsyncMethod.Invoke(handler, [domainEvent, cancellationToken])!;
            }
        }
    }

    private static (Type HandlerType, MethodInfo HandleAsyncMethod) BuildHandlerMetadata(Type eventType)
    {
        var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(eventType);
        var method = handlerType.GetMethod(nameof(IDomainEventHandler<object>.HandleAsync))
            ?? throw new InvalidOperationException($"{handlerType} does not declare {nameof(IDomainEventHandler<object>.HandleAsync)}.");

        return (handlerType, method);
    }
}
