using PaylocityQBOConnector.Core.Interfaces;
using PaylocityQBOConnector.Infrastructure;
using PaylocityQBOConnector.Infrastructure.Data.Queries;
using PaylocityQBOConnector.Infrastructure.Email;
using PaylocityQBOConnector.UseCases.Contributors.List;

namespace PaylocityQBOConnector.Web.Configurations;

public static class ServiceConfigs
{
  public static IServiceCollection AddServiceConfigs(this IServiceCollection services, Microsoft.Extensions.Logging.ILogger logger, WebApplicationBuilder builder)
  {
    services.AddInfrastructureServices(builder.Configuration, logger)
            .AddMediatrConfigs();


    if (builder.Environment.IsDevelopment())
    {
      // Use a local test email server
      // See: https://ardalis.com/configuring-a-local-test-email-server/
      services.AddScoped<IEmailSender, MimeKitEmailSender>();
      services.AddScoped<IListContributorsQueryService, FakeListContributorsQueryService>();

      // Otherwise use this:
      //builder.Services.AddScoped<IEmailSender, FakeEmailSender>();

    }
    else
    {
      services.AddScoped<IEmailSender, MimeKitEmailSender>();
      services.AddScoped<IListContributorsQueryService, FakeListContributorsQueryService>();
    }

    logger.LogInformation("{Project} services registered", "Mediatr and Email Sender");

    return services;
  }


}
