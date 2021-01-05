using Microsoft.Exchange.WebServices.Data;
using System;

namespace Gabriels.CRM.DataAccessLayerContracts.EWS
{
	class EWSDAL : IEWSDAL
	{
		public bool ExistsInboxFolder(string server, string login, string password, string ewsDefaultUrl)
		{
			var service = new ExchangeService();

			service.Credentials = new WebCredentials(login, password);

			service.Url = new Uri(string.Format(ewsDefaultUrl, server));

			var findFoldersResults = service.FindFolders(WellKnownFolderName.Calendar, new FolderView(1) { Traversal = FolderTraversal.Deep });

			return findFoldersResults.TotalCount > 0;
		}		
	}
}