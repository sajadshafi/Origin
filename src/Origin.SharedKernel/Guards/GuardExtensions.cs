namespace Origin.SharedKernel.Guards;

/// <summary>
/// Fluent-style guard clauses that can be chained directly off a value.
/// </summary>
public static class GuardExtensions
{
    public static T ThrowIfNull<T>(this T? value, string parameterName) where T : class =>
        Guard.NotNull(value, parameterName);

    public static string ThrowIfNullOrWhiteSpace(this string? value, string parameterName) =>
        Guard.NotEmpty(value, parameterName);
}
