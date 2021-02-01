using System.Collections.Generic;
using System.Configuration;
using Gabriels.DbUp;

namespace Gabriels.CRM.DbUp.Tests
{
	static class Program
	{
		static int Main(string[] args)
		{
			var connectionString = ConfigurationManager.ConnectionStrings["CRM"].ConnectionString;

			var variables = new Dictionary<string, string>
			{
				{ "ListingsDatabase" , ConfigurationManager.AppSettings["ListingsDatabase"] },
			};

			var runner = new Runner(connectionString, variables);

			return runner.Run(args);
		}
	}
}
