using System;
using System.Configuration;
using System.Transactions;

namespace Gabriels.CRM.DbUp
{
	class Program
	{
		static int Main(string[] args)
		{
			var connectionString = ConfigurationManager.ConnectionStrings["CRM"].ConnectionString;
			var sqlExecutionTimeout = int.Parse(ConfigurationManager.AppSettings["SqlExecutionTimeout"]);
			var transactionScopeTimeout = int.Parse(ConfigurationManager.AppSettings["TransactionScopeTimeout"]);
			var listingsDatabase = ConfigurationManager.AppSettings["ListingsDatabase"];
			var listingsLinkedServer = ConfigurationManager.AppSettings["ListingsLinkedServer"];
			var listingsAlertLinkedServer = ConfigurationManager.AppSettings["ListingsAlertLinkedServer"];

			var runner = new DbUpRunner(connectionString, sqlExecutionTimeout, listingsDatabase, listingsLinkedServer, listingsAlertLinkedServer, ConsoleLogger);

			var testModeEnabled = args != null && args.Length > 0 && string.Equals(args[0], "test");
			Console.WriteLine("Test mode: " + testModeEnabled);

			bool result;
			using (var transactionScope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(transactionScopeTimeout)))
			{
				result = runner.ExecuteAll();

				if (!testModeEnabled) transactionScope.Complete();
			}
#if DEBUG
			var unattendedModeEnabled = args != null && args.Length > 1 && string.Equals(args[1], "unattended");
			if (unattendedModeEnabled == false)
			{
				Console.ReadLine();
			}
#endif

			return result ? 0 : -1;

		}

		private static void ConsoleLogger(string message, bool isError)
		{
			if (isError)
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine(message);
				Console.ResetColor();
#if DEBUG
				Console.ReadLine();
#endif
			}
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine(message);
			Console.ResetColor();
		}
	}
}
