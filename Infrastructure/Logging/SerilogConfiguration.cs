using Serilog;

namespace Infrastructure.Logging
{
    public static class SerilogConfiguration
    {
        public static void ConfigureLogging()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .WriteTo.File(
                    "Logs/log-.txt",
                    rollingInterval: RollingInterval.Day,
                    shared: true)
                .CreateLogger();
        }
    }
}