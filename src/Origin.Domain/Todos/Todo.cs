using Origin.SharedKernel.Entities;
using Origin.SharedKernel.Guards;
using Origin.SharedKernel.Results;

namespace Origin.Domain.Todos;

/// <summary>
/// Intentionally the simplest possible aggregate in this template - a single string field
/// and a completion flag - so it reads clearly as a worked example of the
/// factory-method-plus-behavior-methods pattern: a static <c>Create</c> factory and
/// behavior methods (<c>Rename</c>/<c>Complete</c>/<c>Reopen</c>) that return
/// <see cref="Result"/>, raise domain events, and enforce invariants. Copy this shape when
/// adding your own feature/aggregate.
/// </summary>
public class Todo : BaseEntity<Guid>
{
    // Required by EF Core
    private Todo() { }

    public string Title { get; private set; } = string.Empty;
    public bool IsCompleted { get; private set; }

    public static Result<Todo> Create(TodoDefinition definition)
    {
        definition.ThrowIfNull(nameof(definition));

        if (string.IsNullOrWhiteSpace(definition.Title))
        {
            return Result.Failure<Todo>(TodoErrors.TitleRequired);
        }

        var todo = new Todo
        {
            Id = Guid.NewGuid(),
            Title = Truncate(definition.Title.Trim(), TodoConstants.MaxTitleLength),
            IsCompleted = false
        };

        todo.AddDomainEvent(new TodoCreatedEvent(todo.Id, todo.Title));

        return todo;
    }

    public Result Rename(string newTitle)
    {
        if (string.IsNullOrWhiteSpace(newTitle))
        {
            return Result.Failure(TodoErrors.TitleRequired);
        }

        Title = Truncate(newTitle.Trim(), TodoConstants.MaxTitleLength);
        return Result.Success();
    }

    public void Complete()
    {
        if (IsCompleted)
        {
            return;
        }

        IsCompleted = true;
        AddDomainEvent(new TodoCompletedEvent(Id));
    }

    public void Reopen() => IsCompleted = false;

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];
}
