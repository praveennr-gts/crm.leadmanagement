using FluentValidation;
using Gabriels.CRM.Application.Behaviors;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Gabriels.CRM.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers MediatR pipeline + FluentValidation.
    /// Replaces Autofac ModuleContainer with all AOP interceptors.
    /// Pipeline order: Logging → Authorization → Validation → Caching → Transaction → Handler
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        // MediatR 12 — built-in DI registration (no external extension package)
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);

            // Pipeline behaviors in execution order (replaces Castle DynamicProxy interceptors)
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(CachingBehavior<,>));
            // InvalidationBehavior registered before Transaction so it wraps it:
            // on return path → Transaction commits first, then cache tags are cleared.
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(InvalidationBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
        });

        // FluentValidation — scan all validators in Application assembly
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
