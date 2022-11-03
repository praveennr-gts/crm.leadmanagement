using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.EnterListings;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.EnterListings;
using Gabriels.CRM.DataAccessLayerContracts.EnterListings;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.EnterListings
{
    public class EnterListingsBL : BaseBL, IEnterListingsBL
    {
        private readonly IEnterListingsDAL _enterListingsDAL;
        private readonly IApplicationUserProvider _applicationUserProvider;

        public EnterListingsBL(IEnterListingsDAL enterListingsDAL, IApplicationUserProvider applicationUserProvider)
        {
            _enterListingsDAL = enterListingsDAL;
            _applicationUserProvider = applicationUserProvider;
        }

        public async Task<IEnumerable<ListingType>> GetListingTypesAsync()
        {
            return Mapper.Map<IEnumerable<ListingType>>(await _enterListingsDAL.GetListingTypesAsync());
        }
        public async Task<IEnumerable<ListingStatus>> GetListingStatusAsync()
        {
            return Mapper.Map<IEnumerable<ListingStatus>>(await _enterListingsDAL.GetListingStatusAsync());
        }

        public async Task<IEnumerable<ListingPropertyType>> GetPropertyTypesAsync()
        {
            return Mapper.Map<IEnumerable<ListingPropertyType>>(await _enterListingsDAL.GetPropertyTypesAsync());
        }

        public async Task<IEnumerable<FinancialTimePeriod>> GetFinancialTimePeriodsAsync()
        {
            return Mapper.Map<IEnumerable<FinancialTimePeriod>>(await _enterListingsDAL.GetFinancialTimePeriodsAsync());
        }
        public async Task<IEnumerable<OpenhouseTime>> GetOpenhouseTimesAsync()
        {
            return Mapper.Map<IEnumerable<OpenhouseTime>>(await _enterListingsDAL.GetOpenhouseTimesAsync());
        }
        public async Task<IEnumerable<OpenhouseType>> GetOpenhouseTypesAsync()
        {
            return Mapper.Map<IEnumerable<OpenhouseType>>(await _enterListingsDAL.GetOpenhouseTypesAsync());
        }
        public async Task<IEnumerable<PhoneType>> GetPhoneTypesAsync()
        {
            return Mapper.Map<IEnumerable<PhoneType>>(await _enterListingsDAL.GetPhoneTypesAsync());
        }

        public async Task<IEnumerable<Language>> GetLanguagesAsync()
        {
            return Mapper.Map<IEnumerable<Language>>(await _enterListingsDAL.GetLanguagesAsync());
        }

        public async Task<bool> SaveEnterListingAsync(EnterListing enterListing)
        {
            var currentUser = _applicationUserProvider.GetApplicationUser();
            enterListing.IdAccount = currentUser.CurrentContext.IdAccount;
            enterListing.IdAccountGroup = currentUser.CurrentContext.IdAccountGroup;
            var enterListingInfo = Mapper.Map<EnterListingInfo>(enterListing);
            return await _enterListingsDAL.SaveEnterListingAsync(enterListingInfo) > 0;
        }

        public async Task<EnterListing> GetEnterListingByIdListingAsync(string idListing)
        {
            var result = await _enterListingsDAL.GetEnterListingByIdListingAsync(idListing);
            return Mapper.Map<EnterListing>(result);
        }
    }
}
