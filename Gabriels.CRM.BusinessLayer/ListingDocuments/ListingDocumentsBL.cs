using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.ListinDocuments;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.ListingDocuments;

namespace Gabriels.CRM.BusinessLayer.ListingDocuments
{
	public class ListingDocumentsBL : BaseBL, IListingDocumentsBL
	{
		private readonly IListingDocumentsDAL _listingDocumentsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IConfigurationBL _configurationBL;
		private readonly IListingsBL _listingsBL;

		public ListingDocumentsBL(IListingDocumentsDAL listingDocumentsDAL)
		{
			_listingDocumentsDAL = listingDocumentsDAL;
		}

		public ListingDocumentsBL(IListingDocumentsDAL listingDocumentsDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL, IConfigurationBL configurationBL, IListingsBL listingsBL)
		{
			_listingDocumentsDAL = listingDocumentsDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
			_configurationBL = configurationBL;
			_listingsBL = listingsBL;

		}
		public async Task<bool> DeleteMkAutomationListingDocumentsAsync(int idMkAutomationPackage)
		{
			return (await _listingDocumentsDAL.DeleteMkAutomationListingDocumentsAsync(idMkAutomationPackage)) > 0;
		}
		public async Task<IEnumerable<ListingDocument>> GetListingDocumentsAsync(string idListing, int idDocumentType, int recordsFrom, int? recordsTo, string orderBy, bool orderAscending, string searchTerm, bool returnListingMarketingTemplates)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var idAgents = new List<StringValueInfo>();

			if (_configurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableListingDocumentsSharing))
			{

				var idAgentsShared = await _listingsBL.GetListingIdAgentsSharedAsync(idListing);
				idAgents = (idAgentsShared != null && idAgentsShared.Any() ? idAgentsShared : new List<String>()).Select(id => new StringValueInfo { Value = id }).ToList();

			}

			var result = await _listingDocumentsDAL.GetListingDocumentsAsync(idListing, idDocumentType, recordsFrom, recordsTo, orderBy, orderAscending, searchTerm, returnListingMarketingTemplates, user.IdAppUser, idAgents);

			var documents = Mapper.Map<IEnumerable<ListingDocument>>(result);

			if (documents == null || !documents.Any())
			{
				return new List<ListingDocument>();
			}

			foreach (ListingDocument d in documents)
			{
				d.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
						d.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
				d.DateModified = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
						d.DateModified, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;
			}

			return documents;

		}

		public async Task<int> AddListingDocumentAsync(string idListing,
							string idDocumentTemplate,
							int? idDocumentType,
							string documentName,
							string documentContent,
							string documentMetaData,
							string socialMediaShareImageUrl
							)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingDocumentsDAL.AddListingDocumentAsync(idListing,
							idDocumentTemplate,
							idDocumentType,
							documentName,
							documentContent,
							documentMetaData,
							socialMediaShareImageUrl,
							user.CurrentContext.IdAppUserContext);
		}

		public async Task<bool> UpdateListingDocumentAsync(int idDocument,
							string idDocumentTemplate,
							int? idDocumentType,
							string documentName,
							string documentContent,
							string documentMetaData,
							string socialMediaShareImageUrl
							)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingDocumentsDAL.UpdateListingDocumentAsync(idDocument,
							idDocumentTemplate,
							idDocumentType,
							documentName,
							documentContent,
							documentMetaData,
							socialMediaShareImageUrl,
							user.Token
							) > 0;
		}

		public async Task<bool> DeleteListingDocumentAsync(int idDocument)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return await _listingDocumentsDAL.DeleteListingDocumentAsync(idDocument, user.Token) > 0;
		}

		public async Task<IEnumerable<ListingDocumentTypes>> GetListingDocumentTypesAsync()
		{
			var result = await _listingDocumentsDAL.GetListingDocumentTypesAsync();

			var listingDocumentTypes = Mapper.Map<IEnumerable<ListingDocumentTypes>>(result);

			if (listingDocumentTypes == null || !listingDocumentTypes.Any())
			{
				return new List<ListingDocumentTypes>();
			}

			return listingDocumentTypes;
		}
	}
}

