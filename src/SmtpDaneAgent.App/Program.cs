using SmtpDaneAgent.App.OptionsSetup;
using SmtpDaneAgent.Core.Abstractions;
using SmtpDaneAgent.Core.Engine;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SmtpDaneAgent.App;

class Program
{
    static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        builder.Configuration
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false);

        builder.Services.ConfigureOptions<ApiBaseUrlsSetup>();
        
        builder.Services.AddHostedService<RotationWorker>();
        builder.Services.AddTransient<IRotationEngine, RotationEngine>();

        builder.Logging.AddConsole();

        var host = builder.Build();

        await host.RunAsync();
    }
}
