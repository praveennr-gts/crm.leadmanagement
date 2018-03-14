using System;
using System.Reflection;
using DbUp;
using DbUp.Helpers;

namespace Gabriels.CRM.DbUp
{
	public class DbUpRunner
	{
		private readonly string connectionString;
		private readonly Action<string, bool> logger;

		public DbUpRunner(string connectionString, Action<string, bool> logger)
		{
			this.connectionString = connectionString;
			this.logger = logger;
		}

		public bool ExecuteAll()
		{
			if (Execute("start", false))
				if (Execute("sys.objects", true))
					if (Execute("migration", false))
						if (Execute("end", true))
							return true;

			return false;
		}

		private bool Execute(string folder, bool executeAlways)
		{
			logger(string.Format("Started executing scripts from folder {0}. Execute always - {1}", folder, executeAlways), false);

			var upgrader = DeployChanges.To
				.SqlDatabase(connectionString)
				.WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly(), name => name.ToLower().Contains(folder.ToLower()))
				.WithTransaction()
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
