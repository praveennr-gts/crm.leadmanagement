using System.Collections.Generic;
using System.Configuration;
using Gabriels.DbUp;

namespace Gabriels.CRM.DbUp
{
	static class Program
	{
		static int Main(string[] args)
		{
			var connectionString = ConfigurationManager.ConnectionStrings["CRM"].ConnectionString;

			Dictionary<string, string> variables = new Dictionary<string, string>
			{
				{ "ListingsDatabase" , ConfigurationManager.AppSettings["ListingsDatabase"] },
				{ "ListingsLinkedServer" , ConfigurationManager.AppSettings["ListingsLinkedServer"] },
				{ "ListingsAlertLinkedServer" , ConfigurationManager.AppSettings["ListingsAlertLinkedServer"] },
				{ "SIREndecaServer" , ConfigurationManager.AppSettings["SIREndecaServer"] },
				{ "SIREndecaDBName" , ConfigurationManager.AppSettings["SIREndecaDBName"] },
				{ "SIREndecaPervLoadDBName" , ConfigurationManager.AppSettings["SIREndecaPervLoadDBName"] },
				{ "CIREEndecaServer" , ConfigurationManager.AppSettings["CIREEndecaServer"] },
				{ "CIREEndecaDBName" , ConfigurationManager.AppSettings["CIREEndecaDBName"] },
				{ "DEEndecaServer" , ConfigurationManager.AppSettings["DEEndecaServer"] },
				{ "DEEndecaDBName" , ConfigurationManager.AppSettings["DEEndecaDBName"] },
				{ "TTREndecaServer" , ConfigurationManager.AppSettings["TTREndecaServer"] },
				{ "TTREndecaDBName" , ConfigurationManager.AppSettings["TTREndecaDBName"] },
				{ "IBEndecaServer" , ConfigurationManager.AppSettings["IBEndecaServer"] },
				{ "IBEndecaDBName" , ConfigurationManager.AppSettings["IBEndecaDBName"] },
				{ "IBG3EndecaServer" , ConfigurationManager.AppSettings["IBG3EndecaServer"] },
				{ "IBG3EndecaDBName" , ConfigurationManager.AppSettings["IBG3EndecaDBName"] },

				{ "CMSDBServer" , ConfigurationManager.AppSettings["CMSDBServer"] },
				{ "CMSDBName" , ConfigurationManager.AppSettings["CMSDBName"] },

				{ "RenoPersonalizationDBServer" , ConfigurationManager.AppSettings["RenoPersonalizationDBServer"] },
				{ "RenoPersonalizationDBName" , ConfigurationManager.AppSettings["RenoPersonalizationDBName"] },
			};

			var runner = new Runner(connectionString, variables);

			return runner.Run(args);
		}
	}
}
