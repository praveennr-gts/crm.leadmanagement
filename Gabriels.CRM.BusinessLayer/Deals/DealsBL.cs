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
using System;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.BusinessLayer.Deals.Processsors;

namespace Gabriels.CRM.BusinessLayer.Deals
{
	public class DealsBL : BaseBL, IDealsBL
	{
		private readonly IDealsDAL _dealsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IDealCollectionProcessor _dealCollectionProcessor; 

		public DealsBL(IDealsDAL dealsDAL, IApplicationUserProvider applicationUserProvider)
		{
			_dealsDAL = dealsDAL;
			_applicationUserProvider = applicationUserProvider;
		}
		public DealsBL(IDealsDAL dealsDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL, IDealCollectionProcessor dealCollectionProcessor)
		{
			_dealsDAL = dealsDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
			_dealCollectionProcessor = dealCollectionProcessor;

		}

		public async Task<IEnumerable<DealType>> GetDealTypesStatusesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return Mapper.Map<IEnumerable<DealType>>(await _dealsDAL.GetDealTypesStatusesAsync(user.Website.IdWebsite));
		}
		
		public async Task<IEnumerable<DealSide>> GetDealSidesStatusesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			return Mapper.Map<IEnumerable<DealSide>>(await _dealsDAL.GetDealSidesStatusesAsync(user.Website.IdWebsite));
		}

		public async Task<Deal> GetDealByIdDealAsync(int idDeal)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			
			var result = await _dealsDAL.GetDealByIdDealAsync(idDeal, user.Token);
			
			var deal = Mapper.Map<Deal>(result);

			if (deal != null)
			{
				await _dealCollectionProcessor.ProcessAsync(new List<Deal> { deal });
			}
				
			return deal;

		}

		public async Task<Tuple<IEnumerable<Deal>, int>> GetDealsAsync(int? recordsFrom, int? recordsTo, string searchTerm, string orderBy,
			bool? orderAscending, int? idDealStatus, int? idDealType, DateTime? startDate, DateTime? endDate,
			IEnumerable<ContactType> contactTypes)
			{
				var user = _applicationUserProvider.GetApplicationUser();

				
				var result = await _dealsDAL.GetDealsAsync(user.IdAppUser, recordsFrom, recordsTo, searchTerm, orderBy, orderAscending,
					idDealStatus, idDealType, _timeZoneBL.ConvertToServerTimeZone(startDate, user.UTCOffsetMinutes), _timeZoneBL.ConvertToServerTimeZone(endDate, user.UTCOffsetMinutes), Mapper.Map<IEnumerable<ContactTypeInfo>>(contactTypes));
				
				var deals = Mapper.Map<IEnumerable<Deal>>(result.Item1);
				
				var count = result.Item2;

				await _dealCollectionProcessor.ProcessAsync(deals);

				return new Tuple<IEnumerable<Deal>, int>(deals, count);	
				
			}
	}
}