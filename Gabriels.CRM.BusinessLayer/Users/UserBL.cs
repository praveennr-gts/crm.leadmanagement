using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Users;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayerContracts.Users;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Users
{
	public class UserBL : BaseBL, IUserBL
	{
		private readonly IUserDAL _userDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IMD5Hasher _md5Hasher;

		public UserBL(IUserDAL userDAL, IApplicationUserProvider applicationUserProvider, IMD5Hasher md5Hasher)
		{
			_userDAL = userDAL;
			_applicationUserProvider = applicationUserProvider;
			_md5Hasher = md5Hasher;
		}

		public async Task<IEnumerable<Payment>> GetAppUserRecurringPaymentsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _userDAL.GetAppUserRecurringPaymentsAsync(user.IdAppUser);
			return Mapper.Map<IEnumerable<Payment>>(result);
		}

		public async Task<IEnumerable<Payment>> GetMyActiveSubscriptionsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _userDAL.GetMyActiveSubscriptionsAsync(user.IdAppUser);
			return Mapper.Map<IEnumerable<Payment>>(result);
		}

		public async Task<ApplicationUser> RegisterCityHomesUserAsync(string name, string email, string password, string phone, IList<ServiceArea> serviceAreas)
		{
			var serviceAreasInfo = Mapper.Map<List<ServiceAreaInfo>>(serviceAreas);
			var result = await _userDAL.RegisterCityHomesUserAsync(name, email, _md5Hasher.GetHash(password), phone, serviceAreasInfo);
			return Mapper.Map<ApplicationUser>(result);
		}

		public async Task<bool> SetCityHomesUserActiveAsync(int idAppUser, string packageType)
		{
			return await _userDAL.SetCityHomesUserActiveAsync(idAppUser, packageType) > 0;
		}

		public async Task<bool> CheckAppUserIsActive(int idAppUser)
		{
			return await _userDAL.CheckAppUserIsActive(idAppUser) > 0;
		}

		public async Task<bool> MarkPrimaryEmailAsVerified(int idAppUserContext)
		{
			return await _userDAL.MarkPrimaryEmailAsVerified(idAppUserContext) > 0;
		}

        public async Task<bool> IsDisplayFeedbackModelByProductAsync(int idProduct)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            return await _userDAL.IsDisplayFeedbackModelByProductAsync(user.IdAppUser, idProduct);
        }

        public async Task<bool> SaveFeedbackAsync(int idProduct, int rating, string comment, string idListing)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            return await _userDAL.SaveFeedbackAsync(user.IdAppUser, idProduct, rating, comment, idListing) > 0;
        }
    }
}
