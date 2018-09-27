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
		private readonly string _sirEndecaServer;
		private readonly string _sirEndecaDbName;
		private readonly string _cireEndecaServer;
		private readonly string _cireEndecaDbName;
		private readonly string _deEndecaServer;
		private readonly string _deEndecaDbName;
		private readonly string _ttrEndecaServer;
		private readonly string _ttrEndecaDbName;
		private readonly string _ibEndecaServer;
		private readonly string _ibEndecaDbName;

		private readonly Action<string, bool> logger;
		private const string tablesFolder = "Tables";

		public DbUpRunner(string connectionString, int sqlExecutionTimeout, string listingsDatabase, string listingsLinkedServer, string listingsAlertLinkedServer, string sirEndecaServer, string sirEndecaDbName, string cireEndecaServer, string cireEndecaDbName, string deEndecaServer, string deEndecaDbName, string ttrEndecaServer, string ttrEndecaDbName, string ibEndecaServer, string ibEndecaDbName, Action<string, bool> logger)
		{
			_connectionString = connectionString;
			_sqlExecutionTimeout = sqlExecutionTimeout;
			_listingsDatabase = listingsDatabase;
			_listingsLinkedServer = listingsLinkedServer;
			_listingsAlertLinkedServer = listingsAlertLinkedServer;
			_sirEndecaServer = sirEndecaServer;
			_sirEndecaDbName = sirEndecaDbName;
			_cireEndecaServer = cireEndecaServer;
			_cireEndecaDbName = cireEndecaDbName;
			_deEndecaServer = deEndecaServer;
			_deEndecaDbName = deEndecaDbName;
			_ttrEndecaServer = ttrEndecaServer;
			_ttrEndecaDbName = ttrEndecaDbName;
			_ibEndecaServer = ibEndecaServer;
			_ibEndecaDbName = ibEndecaDbName;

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
				.WithVariable("SIREndecaServer", _sirEndecaServer)
				.WithVariable("SIREndecaDBName", _sirEndecaDbName)
				.WithVariable("CIREEndecaServer", _cireEndecaServer)
				.WithVariable("CIREEndecaDBName", _cireEndecaDbName)
				.WithVariable("DEEndecaServer", _deEndecaServer)
				.WithVariable("DEEndecaDBName", _deEndecaDbName)
				.WithVariable("TTREndecaServer", _ttrEndecaServer)
				.WithVariable("TTREndecaDBName", _ttrEndecaDbName)
				.WithVariable("IBEndecaServer", _ibEndecaServer)
				.WithVariable("IBEndecaDBName", _ibEndecaDbName)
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
