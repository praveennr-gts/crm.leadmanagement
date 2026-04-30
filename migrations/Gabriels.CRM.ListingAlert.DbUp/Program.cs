using DbUp;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true)
    .AddEnvironmentVariables()
    .Build();

var connectionString = config.GetConnectionString("ListingAlert")
    ?? throw new InvalidOperationException(
        "Connection string 'ListingAlert' is not configured. " +
        "Set it via appsettings.json or the ConnectionStrings__ListingAlert environment variable.");

Console.WriteLine($"Target: {MaskPassword(connectionString)}");

EnsureDatabase.For.SqlDatabase(connectionString);

var upgrader = DeployChanges.To
    .SqlDatabase(connectionString)
    .WithScriptsEmbeddedInAssembly(typeof(Program).Assembly)
    .WithTransactionPerScript()
    .LogToConsole()
    .Build();

if (!upgrader.IsUpgradeRequired())
{
    Console.WriteLine("ListingAlert database is already up to date.");
    return 0;
}

Console.WriteLine("Running ListingAlert database migrations...");
var result = upgrader.PerformUpgrade();

if (!result.Successful)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.Error.WriteLine($"Migration failed: {result.Error}");
    Console.ResetColor();
    return 1;
}

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine($"ListingAlert migrations completed. Scripts executed: {result.Scripts.Count()}");
Console.ResetColor();
return 0;

static string MaskPassword(string cs)
{
    return System.Text.RegularExpressions.Regex.Replace(
        cs, @"(?i)(Password|PWD)=[^;]*", "$1=***");
}
