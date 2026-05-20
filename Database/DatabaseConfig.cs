using System.Configuration;

namespace BloodConnect.Data;

public static class DatabaseConfig
{
    private const string ConnectionStringName = "BloodConnectDbConnectionString";

    // Fallback string keeps the app usable if App.config is missing.
    private const string FallbackConnectionString =
        "Server=localhost\\SQLEXPRESS;Database=BloodConnectDb;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=True;TrustServerCertificate=True";

    public static string ConnectionString
    {
        get
        {
            var value = ConfigurationManager.ConnectionStrings[ConnectionStringName]?.ConnectionString;
            return string.IsNullOrWhiteSpace(value) ? FallbackConnectionString : value;
        }
    }
}
