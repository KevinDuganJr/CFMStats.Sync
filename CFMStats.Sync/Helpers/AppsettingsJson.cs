using System.IO;
using System.Reflection;
using Microsoft.Extensions.Configuration;

namespace CFMStats.Sync.Helpers
{
    public static class AppSettingsJson
    {
        public static string ApplicationExeDirectory()
        {
            var location = Assembly.GetExecutingAssembly().Location;
            var appRoot = Path.GetDirectoryName(location);

            return appRoot;
        }

        public static IConfigurationRoot GetAppSettings()
        {
            var applicationExeDirectory = ApplicationExeDirectory();

            var builder = new ConfigurationBuilder()
                .SetBasePath(applicationExeDirectory)
                .AddJsonFile("appsettings.json");

            //return builder.Build();

            return new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();
        }
    }
}