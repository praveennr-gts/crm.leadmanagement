using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.ListingDocuments;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayer.Entities.ListingDocuments;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Utilities;

namespace Gabriels.CRM.DataAccessLayer.ListingDocuments
{
	class ListingDocumentsDAL : BaseDataAccessLayer, IListingDocumentsDAL
	{
		public ListingDocumentsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<int> DeleteMkAutomationListingDocumentsAsync(int idMkAutomationPackage)
		{
			return await ExecuteAsync("usp_DeleteMkAutomationListingDocuments", new { IdMkAutomationPackage = idMkAutomationPackage });
		}

		public async Task<IEnumerable<ListingDocumentInfo>> GetListingDocumentsAsync(string idListing, int idDocumentType, int recordsFrom, int? recordsTo, string orderBy, bool orderAscending, string searchTerm, bool returnListingMarketingTemplates, int idAppUser, IEnumerable<StringValueInfo> idAgentsShared)
		{
			return await QueryAsync<ListingDocumentInfo>("usp_Listing_GetListingDocument", new
			{
				IdListing = idListing,
				IdDocumentType = idDocumentType,
				IdAppUser = idAppUser,
				IdAgents = (idAgentsShared ?? new List<StringValueInfo>())
					.AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType),
				RecordsFrom = recordsFrom,
				RecordsTo = recordsTo,
				SearchTerm = searchTerm,
				OrderBy = orderBy,
				OrderAscending = orderAscending,
				ReturnListingMarketingTemplates = returnListingMarketingTemplates
			});
		}

	}
}