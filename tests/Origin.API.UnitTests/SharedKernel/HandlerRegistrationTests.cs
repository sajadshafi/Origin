using FluentAssertions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Origin.SharedKernel.Abstractions;
using Origin.SharedKernel.Reflection;
using Origin.SharedKernel.Results;

namespace Origin.API.UnitTests.SharedKernel;

public class HandlerRegistrationTests
{
    public record SampleRequest(string Name);

    public class SampleValidator : AbstractValidator<SampleRequest>
    {
        public SampleValidator() => RuleFor(x => x.Name).NotEmpty();
    }

    public class SampleHandler(IValidator<SampleRequest> validator) : IHandler
    {
        public async Task<Result<string>> HandleAsync(SampleRequest request, CancellationToken cancellationToken = default)
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => Error.Validation(e.PropertyName, e.ErrorMessage));
                return Result.Failure<string>(errors);
            }

            return Result.Success($"hello {request.Name}");
        }
    }

    private static IServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        var assembly = typeof(HandlerRegistrationTests).Assembly;

        services
            .AddLogging()
            .AddOriginHandlers(assembly)
            .AddOriginValidators(assembly);

        return services.BuildServiceProvider();
    }

    [Fact]
    public void AddOriginHandlers_RegistersConcreteHandlerType_ResolvableDirectly()
    {
        var provider = BuildProvider();

        var handler = provider.GetRequiredService<SampleHandler>();

        handler.Should().NotBeNull();
    }

    [Fact]
    public async Task ResolvedHandler_WithValidRequest_Succeeds()
    {
        var provider = BuildProvider();
        var handler = provider.GetRequiredService<SampleHandler>();

        var result = await handler.HandleAsync(new SampleRequest("world"));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("hello world");
    }

    [Fact]
    public async Task ResolvedHandler_WithInvalidRequest_ReturnsValidationFailure()
    {
        var provider = BuildProvider();
        var handler = provider.GetRequiredService<SampleHandler>();

        var result = await handler.HandleAsync(new SampleRequest(string.Empty));

        result.IsFailure.Should().BeTrue();
        result.Errors.Should().ContainSingle(e => e.Type == ErrorType.Validation);
    }
}
