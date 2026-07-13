using FluentValidation.TestHelper;
using Origin.API.Features.Todos.CreateTodo;
using Origin.API.Features.Todos.UpdateTodo;
using Origin.Domain.Todos;

namespace Origin.API.UnitTests.Features.Todos;

public class CreateTodoValidatorTests
{
    private readonly CreateTodoValidator _validator = new();

    [Fact]
    public void Validate_WithValidTitle_HasNoErrors()
    {
        var result = _validator.TestValidate(new CreateTodoRequest("Buy milk"));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyTitle_HasErrorForTitle()
    {
        var result = _validator.TestValidate(new CreateTodoRequest(""));

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Validate_WithTitleLongerThanMax_HasErrorForTitle()
    {
        var result = _validator.TestValidate(new CreateTodoRequest(new string('a', TodoConstants.MaxTitleLength + 1)));

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }
}

public class UpdateTodoValidatorTests
{
    private readonly UpdateTodoValidator _validator = new();

    private static UpdateTodoRequest ValidRequest() => new(Guid.NewGuid(), "Buy milk", false);

    [Fact]
    public void Validate_WithValidRequest_HasNoErrors()
    {
        var result = _validator.TestValidate(ValidRequest());

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyId_HasErrorForId()
    {
        var result = _validator.TestValidate(ValidRequest() with { Id = Guid.Empty });

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Validate_WithEmptyTitle_HasErrorForTitle()
    {
        var result = _validator.TestValidate(ValidRequest() with { Title = "" });

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }
}
