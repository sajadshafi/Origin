using Origin.SharedKernel.Results;

namespace Origin.Domain.Todos;

public static class TodoErrors
{
    public static readonly Error TitleRequired = Error.Validation("Todo.TitleRequired", "Todo title is required.");
}
