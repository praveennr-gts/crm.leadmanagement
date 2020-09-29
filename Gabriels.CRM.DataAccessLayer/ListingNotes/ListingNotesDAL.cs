using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.ListingNotes;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayer.Entities.ListingNotes;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Utilities;

namespace Gabriels.CRM.DataAccessLayer.ListingNotes
{
	class ListingNotesDAL : BaseDataAccessLayer, IListingNotesDAL
	{
		public ListingNotesDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<int> DeleteListingNoteAsync(int idNote, int idAppUserContext, IEnumerable<StringValueInfo> idAgentsShared)
		{
			return await ExecuteAsync("usp_CRM_DeleteListingNote", new { 
			IdNote = idNote,
			IdAppUserContext = idAppUserContext,
			IdAgents = (idAgentsShared ?? new List<StringValueInfo>())
					.AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType)
			});
		}
		public async Task<int> AddListingNoteAsync(string idListing, string note, string idAgent)
		{
			return await ExecuteAsync("usp_CRM_CreateListingNote", new { 
				IdListing = idListing, 
				Note = note,
				IdAgent = idAgent
			});
			// should we pass IdAppUser instead?
		}
		public async Task<int> UpdateListingNoteAsync(int idNote, string note, int idAppUserContext, IEnumerable<StringValueInfo> idAgentsShared)
		{
			return await ExecuteAsync("usp_CRM_UpdateListingNote", new {
			IdNote = idNote,
			Note = note,
			IdAppUserContext = idAppUserContext,
			IdAgents = (idAgentsShared ?? new List<StringValueInfo>())
					.AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType)
			});
		}

		public async Task<IEnumerable<ListingNoteInfo>> GetListingNotesAsync(string idListing)
		{
			return await QueryAsync<ListingNoteInfo>("usp_CRM_GetListingNoteById", new
			{
				IdListing = idListing
			});
			//should we rename the procedure - usp_CRM_GetListingNotesByIdListing?
		}

	}
}
