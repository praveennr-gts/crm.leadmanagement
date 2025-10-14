using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Transactions;
using DbUp;
using DbUp.Helpers;

namespace Gabriels.DbUp
{
	public class Runner
	{
		private readonly string _connectionString;
		private readonly int _sqlExecutionTimeout;
		private readonly int _transactionScopeTimeout;

		private readonly Dictionary<string, string> _variables;

		private const string TablesFolder = "Tables";

		public Runner(string connectionString, Dictionary<string, string> variables)
		{
			_connectionString = connectionString;

			//TODO - Refactor ConfigurationManager.AppSettings usage: This needs to be moved in a Configuration Provider => see CRMListingsSqlConfigurationProvider as an example
			_sqlExecutionTimeout = int.Parse(ConfigurationManager.AppSettings["SqlExecutionTimeout"]);
			_transactionScopeTimeout = int.Parse(ConfigurationManager.AppSettings["TransactionScopeTimeout"]);
			_variables = variables;
		}

		public int Run(string[] args)
		{
			var connection = new SqlConnection(_connectionString);
			Console.WriteLine($"Server: {connection.DataSource}");
			Console.WriteLine($"Database: {connection.Database}");

			var testModeEnabled = args != null && args.Length > 0 && string.Equals(args[0], "test");
			Console.WriteLine("Test mode: " + testModeEnabled);

			bool result;
			using (var transactionScope = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(_transactionScopeTimeout)))
			{
				result = ExecuteAll();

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

		private bool ExecuteAll()
		{
			if (Execute("1.start", false))
				if (Execute("2.sys.objects\\views", true))
					if (Execute("2.sys.objects\\functions", true))
						if (Execute("2.sys.objects\\procedures", true))
							if (Execute("2.sys.objects\\triggers", true))
								if (Execute("3.migration", false))
									if (Execute("4.end", true))
										return true;

			return false;
		}

		private bool Execute(string folder, bool executeAlways)
		{
			ConsoleLogger(string.Format("Started executing scripts from folder {0}. Execute always - {1}", folder, executeAlways), false);
			var path = Path.Combine(Environment.CurrentDirectory, "scripts", folder);

			var upgrader = DeployChanges.To
				.SqlDatabase(_connectionString)
				.WithScripts(new RecursiveFileSystemScriptProvider(path, name =>
				{
					return name.ToLower().Contains(folder.ToLower())
							&& !name.Split(Path.DirectorySeparatorChar).Contains(TablesFolder);
				}))
				.WithTransaction()
				.WithExecutionTimeout(TimeSpan.FromSeconds(_sqlExecutionTimeout))
				.WithVariables(_variables)
				.LogToConsole();


			upgrader = executeAlways ? upgrader.JournalTo(new NullJournal()) : upgrader.JournalToSqlTable("dbo", "DbUpSchemaVersions");

			var result = upgrader.Build().PerformUpgrade();
			if (!result.Successful)
			{
				ConsoleLogger(string.Format("Error occured: {0}", result.Error.Message), true);
			}

			ConsoleLogger(string.Format("Finished executing scripts from folder {0}. Execution Result - {1}", folder, result.Successful), false);

			return result.Successful;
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
