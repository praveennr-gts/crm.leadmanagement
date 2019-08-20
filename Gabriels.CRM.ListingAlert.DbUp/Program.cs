using Gabriels.DbUp;
using System.Collections.Generic;
using System.Configuration;

namespace Gabriels.CRM.ListingAlert.DbUp
{
	class Program
	{
		static int Main(string[] args)
		{
			var connectionString = ConfigurationManager.ConnectionStrings["CRMListingAlert"].ConnectionString;

			Dictionary<string, string> variables = new Dictionary<string, string>
			{
			};

			var runner = new Runner(connectionString, variables);

			return runner.Run(args);
		}
	}
}
