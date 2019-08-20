using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Deals;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Deals.Processsors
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
			_contactsByContactIdsAllFieldsResultGetter = contactsByContactIdsAllFieldsResultGetter;
			_contactInfoByContactESInfoGetter = contactInfoByContactESInfoGetter;
		}

		public async Task ProcessAsync(IEnumerable<Deal> deals)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			if (deals.Any())
			{
				// we need to hit the ES once, get all contacts and match deals with contacts by id
				// then we can build the rest of the logic

				foreach (var deal in deals)
				{
					deal.StartDate = _timeZoneBL.ConvertDateTimeToString(
						_timeZoneBL.ConvertToLocalDateTime(deal.StartDate, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;

					deal.PaidDate = _timeZoneBL.ConvertDateTimeToString(
							_timeZoneBL.ConvertToLocalDateTime(deal.PaidDate, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;

					deal.ClosingDate = _timeZoneBL.ConvertDateTimeToString(
							_timeZoneBL.ConvertToLocalDateTime(deal.ClosingDate, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;

					deal.DateCreated = _timeZoneBL.ConvertDateTimeToString(
							_timeZoneBL.ConvertToLocalDateTime(deal.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;

					if(!String.IsNullOrEmpty(deal.IdListing)) 
					{
						deal.SeoURL = deal.IdListing.ToLower().Contains("manual") ? "#" : String.Format("http://{0}/id/{1}", user.Website.WebsiteUrl, deal.IdListing);
					}
					else
					{
						deal.SeoURL = "";
					}

					if (deal.IdContact > 0)
					{
						var contacts = await _contactsByContactIdsAllFieldsResultGetter.GetAsync(new List<int> { deal.IdContact });

						var contactInfoCollection = await Task.WhenAll(contacts.ToList().ConvertAll(async item => await _contactInfoByContactESInfoGetter.GetRecordAsync(item)));


						if (contactInfoCollection.FirstOrDefault() != null)
						{

							var leadContactData = Mapper.Map<Contact>(contactInfoCollection.FirstOrDefault());
							if (leadContactData != null)
							{
								deal.LeadContactData = leadContactData;
								deal.LeadName = StringFormatters.JoinStrings(new[] { leadContactData.FirstName, leadContactData.LastName });
							}

						}

					}
				}
			}
		}		
	}
}
