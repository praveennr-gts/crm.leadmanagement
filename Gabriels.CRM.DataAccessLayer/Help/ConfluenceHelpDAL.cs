using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;
using Dapplo.Confluence;
using Dapplo.Confluence.Query;
using Gabriels.CRM.Common.Interceptors.Attributes;
using Gabriels.CRM.DataAccessLayerContracts.Help;

namespace Gabriels.CRM.DataAccessLayer.Help
{
	class ConfluenceHelpDAL : IConfluenceHelpDAL
	{
		private string _uri;

		private string _username;

		private string _password;

		private readonly IEnumerable<string> _expandSearch = new List<string> { "body.storage" };

		public ConfluenceHelpDAL()
		{
			//TODO - Refactor ConfigurationManager.AppSettings usage: This needs to be moved in a Configuration Provider => see CRMListingsSqlConfigurationProvider as an example

			_uri = ConfigurationManager.AppSettings["ConfluenceUri"];

			_username = ConfigurationManager.AppSettings["ConfluenceUsername"];

			_password = ConfigurationManager.AppSettings["ConfluencePassword"];
		}

		[BypassCacheAttribute]
		public async Task<string> GetHelpPageAsync(string pageTitle)
		{
			var confluenceClient = ConfluenceClient.Create(new Uri(_uri));
			confluenceClient.SetBasicAuthentication(_username, _password);
			var query = Where.And(Where.Type.IsPage, Where.Title.Is(pageTitle));
			var searchResult = await confluenceClient.Content.SearchAsync(query, expandSearch: _expandSearch);

			foreach (var content in searchResult.Results)
			{
				return content.Body.Storage.Value;
			}

			return null;
		}
	}
}
