using Microsoft.Extensions.Configuration;

namespace SMS.Util
{
    public class PropertyUtil
    {
        private static IConfiguration configuration;

        static PropertyUtil()
        {
            configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();
        }

        public static string GetConnectionString()
        {
            return configuration.GetConnectionString("connection");
        }
    }
}
