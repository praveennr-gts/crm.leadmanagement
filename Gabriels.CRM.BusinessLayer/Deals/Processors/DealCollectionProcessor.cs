using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Deals;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Deals.Processors
{
	public class DealCollectionProcessor : BaseBL, IDealCollectionProcessor
	{
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IContactsByContactIdsAllFieldsResultGetter _contactsByContactIdsAllFieldsResultGetter;
		private readonly IContactInfoByContactESInfoGetter _contactInfoByContactESInfoGetter;

		public DealCollectionProcessor(IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL, IContactsByContactIdsAllFieldsResultGetter contactsByContactIdsAllFieldsResultGetter, IContactInfoByContactESInfoGetter contactInfoByContactESInfoGetter)
		{
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
			_contactsByContactIdsAllFieldsResultGetter = contactsByContactIdsAllFieldsResultGetter;
			_contactInfoByContactESInfoGetter = contactInfoByContactESInfoGetter;
		}

		public async Task ProcessAsync(IEnumerable<Deal> deals)
		{
			var dealsList = deals.ToList();
			if (!dealsList.Any())
			{
				return;
			}

			// we need to hit the ES once, get all contacts and match deals with contacts by id
			// then we can build the rest of the logic
			IEnumerable<ContactInfo> contactInfoCollection = new List<ContactInfo>();
			var ids = dealsList.Where(d => d.IdContact > 0).Select(d => d.IdContact).ToList();
			if (ids.Any())
			{
				var contacts = await _contactsByContactIdsAllFieldsResultGetter.GetAsync(ids);
				contactInfoCollection = await Task.WhenAll(contacts.ToList().ConvertAll(async item =>
					await _contactInfoByContactESInfoGetter.GetRecordAsync(item)));
			}

			var user = _applicationUserProvider.GetApplicationUser();
			foreach (var deal in dealsList)
			{
				deal.StartDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
									deal.StartDate, user.UTCOffsetMinutes), DateTimeFormat) ?? string.Empty;
				deal.ClosingDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
										deal.ClosingDate, user.UTCOffsetMinutes), DateTimeFormat) ?? string.Empty;
				deal.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
										deal.DateCreated, user.UTCOffsetMinutes), DateTimeFormat) ?? string.Empty;
				//gts commission new parameter
				deal.PaidDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
									deal.PaidDate, user.UTCOffsetMinutes), DateFormat) ?? string.Empty;

				deal.SeoURL = string.IsNullOrEmpty(deal.IdListing)
					? string.Empty
					: deal.IdListing.ToLower().Contains("manual")
						? "#"
						: $"/ListingDetail/{deal.IdListing}";

				switch (deal.IdDealSide)
				{
					case 1:
						deal.DealSide = "Buy";
						break;
					case 2:
						deal.DealSide = "List";
						break;
					case 3:
						deal.DealSide = "Both";
						break;
				}

				if (deal.IdContact > 0 && contactInfoCollection.Any())
				{
					var leadContactData = Mapper.Map<Contact>(contactInfoCollection.ToList()
						.Find(c => c.IdContact == deal.IdContact));
					if (leadContactData != null)
					{
						deal.LeadContactData = leadContactData;
						deal.LeadName = StringFormatters.JoinStrings(new[]
							{leadContactData.FirstName, leadContactData.LastName});
					}
					else
					{
						deal.LeadName = "-";
					}
				}

				deal.LeadName = deal.LeadName ?? string.Empty;
				deal.DisplayAddress = deal.DisplayAddress ?? string.Empty;
				deal.IdListing = deal.IdListing ?? string.Empty;
				deal.Channel = deal.Channel ?? string.Empty;
				deal.MLSId = deal.MLSId ?? string.Empty;
				deal.PropertyThumbnail = deal.PropertyThumbnail ?? string.Empty;
				deal.IdsAgentBuy = deal.IdsAgentBuy ?? string.Empty;
				deal.NamesAgentBuy = deal.NamesAgentBuy ?? string.Empty;
				deal.IdsAgentList = deal.IdsAgentList ?? string.Empty;
				deal.NamesAgentList = deal.NamesAgentList ?? string.Empty;
				deal.CreatedBy = deal.CreatedBy ?? string.Empty;
			}
		}		
	}
}
