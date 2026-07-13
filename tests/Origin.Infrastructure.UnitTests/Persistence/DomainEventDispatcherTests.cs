using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Origin.Infrastructure.Persistence;
using Origin.SharedKernel.Abstractions;

namespace Origin.Infrastructure.UnitTests.Persistence;

public class DomainEventDispatcherTests
{
    private record FirstEvent(string Payload);

    private record SecondEvent(int Payload);

    private class FirstEventHandler(List<object> received) : IDomainEventHandler<FirstEvent>
    {
        public Task HandleAsync(FirstEvent domainEvent, CancellationToken cancellationToken)
        {
            received.Add(domainEvent);
            return Task.CompletedTask;
        }
    }

    private class SecondEventHandler(List<object> received) : IDomainEventHandler<SecondEvent>
    {
        public Task HandleAsync(SecondEvent domainEvent, CancellationToken cancellationToken)
        {
            received.Add(domainEvent);
            return Task.CompletedTask;
        }
    }

    private static (DomainEventDispatcher Dispatcher, List<object> Received) CreateDispatcher()
    {
        var received = new List<object>();
        var services = new ServiceCollection();
        services.AddSingleton<IDomainEventHandler<FirstEvent>>(new FirstEventHandler(received));
        services.AddSingleton<IDomainEventHandler<SecondEvent>>(new SecondEventHandler(received));
        var provider = services.BuildServiceProvider();

        return (new DomainEventDispatcher(provider), received);
    }

    [Fact]
    public async Task DispatchAsync_RoutesEventToItsMatchingHandler()
    {
        var (dispatcher, received) = CreateDispatcher();
        var domainEvent = new FirstEvent("hello");

        await dispatcher.DispatchAsync([domainEvent]);

        received.Should().ContainSingle().Which.Should().Be(domainEvent);
    }

    [Fact]
    public async Task DispatchAsync_WithMultipleDifferentEventTypes_RoutesEachToItsOwnHandler()
    {
        var (dispatcher, received) = CreateDispatcher();
        var first = new FirstEvent("hello");
        var second = new SecondEvent(42);

        await dispatcher.DispatchAsync([first, second]);

        received.Should().BeEquivalentTo(new object[] { first, second });
    }

    [Fact]
    public async Task DispatchAsync_CalledRepeatedlyForSameEventType_ReusesCachedHandlerMetadataAndStillDispatches()
    {
        var (dispatcher, received) = CreateDispatcher();

        // Exercises the ConcurrentDictionary-cached reflection path across multiple calls.
        await dispatcher.DispatchAsync([new FirstEvent("one")]);
        await dispatcher.DispatchAsync([new FirstEvent("two")]);
        await dispatcher.DispatchAsync([new FirstEvent("three")]);

        received.Should().HaveCount(3);
    }

    [Fact]
    public async Task DispatchAsync_WithEventThatHasNoRegisteredHandler_DoesNotThrow()
    {
        var (dispatcher, received) = CreateDispatcher();

        var act = async () => await dispatcher.DispatchAsync([new object()]);

        await act.Should().NotThrowAsync();
        received.Should().BeEmpty();
    }
}
