using DotNetEnv;
using DotNetEnvSvc;

// Load .env file before building the host
Env.Load();

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((hostContext, services) =>
    {
        services.AddHostedService<Worker>();
    })
    .Build();

host.Run();
    