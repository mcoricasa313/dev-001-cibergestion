using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NPS.Application.Common.Behaviors;

namespace NPS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(typeof(DependencyInjection).Assembly);

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        services.AddAutoMapper(typeof(DependencyInjection).Assembly);

        return services;
    }
}
