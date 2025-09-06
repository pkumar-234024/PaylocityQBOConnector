using Ardalis.SharedKernel;
using PaylocityQBOConnector.Core.ContributorAggregate;
using PaylocityQBOConnector.UseCases.Contributors.Create;
using MediatR;
using System.Reflection;

namespace PaylocityQBOConnector.Web.Configurations;

public static class MediatrConfigs
{
  public static IServiceCollection AddMediatrConfigs(this IServiceCollection services)
  {
    var mediatRAssemblies = new[]
      {
        Assembly.GetAssembly(typeof(Contributor)), // Core
        Assembly.GetAssembly(typeof(CreateContributorCommand)) // UseCases
      };

    // Do not register Ardalis.SharedKernel.LoggingBehavior here because it may be compiled against a different MediatR version
    // which can cause a MissingMethodException at runtime. If you want pipeline logging, implement a local IPipelineBehavior compatible
    // with the MediatR package version used in this project.
    services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(mediatRAssemblies!))
            .AddScoped<IDomainEventDispatcher, MediatRDomainEventDispatcher>();

    return services;
  }
}
