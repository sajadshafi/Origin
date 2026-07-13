using FluentValidation;
using Origin.Domain.Todos;

namespace Origin.API.Features.Todos.UpdateTodo;

public class UpdateTodoValidator : AbstractValidator<UpdateTodoRequest>
{
    public UpdateTodoValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id is required.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(TodoConstants.MaxTitleLength).WithMessage($"Title cannot exceed {TodoConstants.MaxTitleLength} characters.");
    }
}
