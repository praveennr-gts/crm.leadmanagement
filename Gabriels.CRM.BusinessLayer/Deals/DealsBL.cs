using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Deals;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Deals;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.Common.Utilities;

namespace Gabriels.CRM.BusinessLayer.Deals
{
	public class DealsBL : BaseBL, IDealsBL
	{
		private readonly IDealsDAL _dealsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IContactsByContactIdsAllFieldsResultGetter _contactsByContactIdsAllFieldsResultGetter;
		private readonly IContactInfoByContactESInfoGetter _contactInfoByContactESInfoGetter;

		public DealsBL(IDealsDAL dealsDAL, IApplicationUserProvider applicationUserProvider)
		{
			_dealsDAL = dealsDAL;
			_applicationUserProvider = applicationUserProvider;
		}
		public DealsBL(IDealsDAL dealsDAL, IApplicationUserProvider applicationUserProvider, IContactsByContactIdsAllFieldsResultGetter contactsByContactIdsAllFieldsResultGetter, IContactInfoByContactESInfoGetter contactInfoByContactESInfoGetter)
		{
			_dealsDAL = dealsDAL;
			_applicationUserProvider = applicationUserProvider;
			_contactsByContactIdsAllFieldsResultGetter = contactsByContactIdsAllFieldsResultGetter;
			_contactInfoByContactESInfoGetter = contactInfoByContactESInfoGetter;

		}

		public async Task<IEnumerable<DealType>> GetDealTypesStatusesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return Mapper.Map<IEnumerable<DealType>>(await _dealsDAL.GetDealTypesStatusesAsync(user.Website.IdWebsite));
		}

		public async Task<Deal> GetDealByIdDealAsync(int idDeal)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _dealsDAL.GetDealByIdDealAsync(idDeal, user.Token);
			
			var deal = Mapper.Map<Deal>(result);

			if (result.IdContact.HasValue && result.IdContact.Value != 0)
			{
				var contacts = await _contactsByContactIdsAllFieldsResultGetter.GetAsync(new List<int> { result.IdContact.Value });
				
				var contactInfoCollection = await Task.WhenAll(contacts.ToList().ConvertAll(async item => await _contactInfoByContactESInfoGetter.GetRecordAsync(item)));
				

				if (contactInfoCollection.FirstOrDefault() != null) {

					var leadContactData = Mapper.Map<Contact>(contactInfoCollection.FirstOrDefault());
					if (leadContactData != null)
					{
						deal.LeadContactData = leadContactData;
						deal.LeadName = StringFormatters.JoinStrings(new[] { leadContactData.FirstName, leadContactData.LastName });
					}

				}					

			}

			return deal;	


		}
	}
}