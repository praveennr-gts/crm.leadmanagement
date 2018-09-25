using System;
using System.IO;
using System.Linq;
using DbUp;
using DbUp.Helpers;

namespace Gabriels.CRM.DbUp
{
	public class DbUpRunner
	{
		private readonly string _connectionString;
		private readonly int _sqlExecutionTimeout;
		private readonly string _listingsDatabase;
		private readonly string _listingsLinkedServer;
		private readonly string _listingsAlertLinkedServer;

		private readonly Action<string, bool> logger;
		private const string tablesFolder = "Tables";

		public DbUpRunner(string connectionString, int sqlExecutionTimeout, string listingsDatabase, string listingsLinkedServer, string listingsAlertLinkedServer, Action<string, bool> logger)
		{
			_connectionString = connectionString;
			_sqlExecutionTimeout = sqlExecutionTimeout;
			_listingsDatabase = listingsDatabase;
			_listingsLinkedServer = listingsLinkedServer;
			_listingsAlertLinkedServer = listingsAlertLinkedServer;

			this.logger = logger;
		}

		public bool ExecuteAll()
		{
			if (Execute("1.start", false))
				if (Execute("2.sys.objects", true))
					if (Execute("3.migration", false))
						if (Execute("4.end", true))
							return true;

			return false;
		}

		private bool Execute(string folder, bool executeAlways)
		{
			logger(string.Format("Started executing scripts from folder {0}. Execute always - {1}", folder, executeAlways), false);
			var path = Path.Combine(Environment.CurrentDirectory, "scripts", folder);

			var upgrader = DeployChanges.To
				.SqlDatabase(_connectionString)
				.WithScripts(new RecursiveFileSystemScriptProvider(path, name =>
				{
					return name.ToLower().Contains(folder.ToLower())
							&& !name.Split(Path.DirectorySeparatorChar).Contains(tablesFolder);
				}))
				.WithTransaction()
				.WithExecutionTimeout(TimeSpan.FromSeconds(_sqlExecutionTimeout))
				.WithVariable("ListingsDatabase", _listingsDatabase)
				.WithVariable("ListingsLinkedServer", _listingsLinkedServer)
				.WithVariable("ListingsAlertLinkedServer", _listingsAlertLinkedServer)
				.LogToConsole();


			upgrader = executeAlways ? upgrader.JournalTo(new NullJournal()) : upgrader.JournalToSqlTable("dbo", "DbUpSchemaVersions");

			var result = upgrader.Build().PerformUpgrade();
			if (!result.Successful)
			{
				logger(string.Format("Error occured: {0}", result.Error.Message), true);
			}

			logger(string.Format("Finished executing scripts from folder {0}. Execution Result - {1}", folder, result.Successful), false);


			return result.Successful;
		}
	}
}
