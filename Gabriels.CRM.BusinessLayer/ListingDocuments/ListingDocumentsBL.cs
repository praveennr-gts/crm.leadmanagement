using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.ListingDocuments;

namespace Gabriels.CRM.BusinessLayer.ListingDocuments
{
	public class ListingDocumentsBL : BaseBL, IListingDocumentsBL
	{
		private readonly IListingDocumentsDAL _listingDocumentsDAL;

		public ListingDocumentsBL(IListingDocumentsDAL listingDocumentsDAL)
		{
			_listingDocumentsDAL = listingDocumentsDAL;
		}
		public async Task<bool> DeleteMkAutomationListingDocumentsAsync(int idMkAutomationPackage)
		{
			return (await _listingDocumentsDAL.DeleteMkAutomationListingDocumentsAsync(idMkAutomationPackage)) > 0;
		}
	}
}

