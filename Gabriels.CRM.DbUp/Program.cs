using System;
using System.Configuration;

namespace Gabriels.CRM.DbUp
{
	class Program
	{
		static int Main()
		{
			var connectionString = ConfigurationManager.ConnectionStrings["CRM"].ConnectionString;
			var sqlExecutionTimeout = int.Parse(ConfigurationManager.AppSettings["SqlExecutionTimeout"]);
			var runner = new DbUpRunner(connectionString, sqlExecutionTimeout, ConsoleLogger);

			var result = runner.ExecuteAll();

#if DEBUG
			Console.ReadLine();
#endif
			return result? 0 : -1;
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
