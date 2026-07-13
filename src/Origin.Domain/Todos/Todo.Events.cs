namespace Origin.Domain.Todos;

public record TodoCreatedEvent(Guid TodoId, string Title);

public record TodoCompletedEvent(Guid TodoId);
