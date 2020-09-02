using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.ListingNotes;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.ListingNotes;

namespace Gabriels.CRM.BusinessLayer.ListingNotes
{
	public class ListingNotesBL: BaseBL, IListingNotesBL
	{
		private readonly IListingNotesDAL _listingNotesDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IConfigurationBL _configurationBL;
		private readonly IListingsBL _listingsBL;

		public ListingNotesBL(IListingNotesDAL listingNotesDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL, IConfigurationBL configurationBL, IListingsBL listingsBL)
		{
			_listingNotesDAL = listingNotesDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
			_configurationBL = configurationBL;
			_listingsBL = listingsBL;

		}

		public async Task<bool> AddListingNoteAsync(string note, string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _listingNotesDAL.AddListingNoteAsync(idListing, note, user.IdUser);
			return result > 0;
		}
		public async Task<bool> DeleteListingNoteAsync(int idNote, string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var idAgents = new List<StringValueInfo>();

			if (_configurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableListingNotesSharing))
			{

				var idAgentsShared = await _listingsBL.GetListingIdAgentsSharedAsync(idListing);
				idAgents = (idAgentsShared != null && idAgentsShared.Any() ? idAgentsShared : new List<String>()).Select(id => new StringValueInfo { Value = id }).ToList();

			}

			var result = await _listingNotesDAL.DeleteListingNoteAsync(idNote, user.CurrentContext.IdAppUserContext, idAgents);
			return result > 0;


		}
		public async Task<bool> UpdateListingNoteAsync(int idNote, string note, string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var idAppUser = user.IdAppUser; // should we update to use IdAppUser?

			var idAgents = new List<StringValueInfo>();

			if (_configurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableListingNotesSharing))
			{

				var idAgentsShared = await _listingsBL.GetListingIdAgentsSharedAsync(idListing);
				idAgents = (idAgentsShared != null && idAgentsShared.Any() ? idAgentsShared : new List<String>()).Select(id => new StringValueInfo { Value = id }).ToList();

			}
			var result = await _listingNotesDAL.UpdateListingNoteAsync(idNote, note, idAppUser, idAgents);
			return result > 0;
		}

		public async Task<IEnumerable<ListingNote>> GetListingNotesAsync(string idListing)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			
			var result = await _listingNotesDAL.GetListingNotesAsync(idListing);

			var notes = Mapper.Map<IEnumerable<ListingNote>>(result);

			if (notes == null || !notes.Any())
			{
				return new List<ListingNote>();
			}

			foreach (ListingNote n in notes)
			{
				n.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
						n.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;

			}
			return notes;

		}

	}
}
