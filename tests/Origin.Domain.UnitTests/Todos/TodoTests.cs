using FluentAssertions;
using Origin.Domain.Todos;

namespace Origin.Domain.UnitTests.Todos;

public class TodoTests
{
    private static TodoDefinition ValidDefinition() => new(Title: "Buy milk");

    [Fact]
    public void Create_WithValidDefinition_ReturnsSuccessAndIncompleteTodo()
    {
        var result = Todo.Create(ValidDefinition());

        result.IsSuccess.Should().BeTrue();
        result.Value.Title.Should().Be("Buy milk");
        result.Value.IsCompleted.Should().BeFalse();
        result.Value.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<TodoCreatedEvent>();
    }

    [Fact]
    public void Create_WithEmptyTitle_ReturnsTitleRequiredError()
    {
        var result = Todo.Create(ValidDefinition() with { Title = "  " });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(TodoErrors.TitleRequired);
    }

    [Fact]
    public void Create_TitleLongerThanMax_IsTruncated()
    {
        var definition = ValidDefinition() with { Title = new string('a', TodoConstants.MaxTitleLength + 50) };

        var result = Todo.Create(definition);

        result.IsSuccess.Should().BeTrue();
        result.Value.Title.Length.Should().Be(TodoConstants.MaxTitleLength);
    }

    [Fact]
    public void Create_WithNullDefinition_ThrowsArgumentNullException()
    {
        var act = () => Todo.Create(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Rename_WithValidTitle_UpdatesTitle()
    {
        var todo = Todo.Create(ValidDefinition()).Value;

        var result = todo.Rename("Buy oat milk");

        result.IsSuccess.Should().BeTrue();
        todo.Title.Should().Be("Buy oat milk");
    }

    [Fact]
    public void Rename_WithEmptyTitle_ReturnsFailureAndDoesNotChangeTitle()
    {
        var todo = Todo.Create(ValidDefinition()).Value;

        var result = todo.Rename(string.Empty);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(TodoErrors.TitleRequired);
        todo.Title.Should().Be("Buy milk");
    }

    [Fact]
    public void Rename_TitleLongerThanMax_IsTruncated()
    {
        var todo = Todo.Create(ValidDefinition()).Value;

        todo.Rename(new string('b', TodoConstants.MaxTitleLength + 50));

        todo.Title.Length.Should().Be(TodoConstants.MaxTitleLength);
    }

    [Fact]
    public void Complete_SetsIsCompletedTrueAndRaisesEvent()
    {
        var todo = Todo.Create(ValidDefinition()).Value;

        todo.Complete();

        todo.IsCompleted.Should().BeTrue();
        todo.DomainEvents.Should().Contain(e => e is TodoCompletedEvent);
    }

    [Fact]
    public void Complete_WhenAlreadyCompleted_DoesNotRaiseASecondEvent()
    {
        var todo = Todo.Create(ValidDefinition()).Value;
        todo.Complete();

        todo.Complete();

        todo.DomainEvents.OfType<TodoCompletedEvent>().Should().ContainSingle();
    }

    [Fact]
    public void Reopen_SetsIsCompletedFalse()
    {
        var todo = Todo.Create(ValidDefinition()).Value;
        todo.Complete();

        todo.Reopen();

        todo.IsCompleted.Should().BeFalse();
    }
}
