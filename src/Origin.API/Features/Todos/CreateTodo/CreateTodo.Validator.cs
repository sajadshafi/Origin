using Origin.Domain.Todos;

namespace Origin.API.Features.Todos.CreateTodo;

public class CreateTodoValidator : AbstractValidator<CreateTodoRequest>
{
    public CreateTodoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(TodoConstants.MaxTitleLength).WithMessage($"Title cannot exceed {TodoConstants.MaxTitleLength} characters.");
    }
}
