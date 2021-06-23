using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Users;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Users;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Users
{
	public class UserBL : BaseBL, IUserBL
	{
		private readonly IUserDAL _userDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public UserBL(IUserDAL userDAL, IApplicationUserProvider applicationUserProvider)
		{
			_userDAL = userDAL;
			_applicationUserProvider = applicationUserProvider;
		}


		public async Task<IEnumerable<Payment>> GetAppUserRecurringPaymentsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _userDAL.GetAppUserRecurringPaymentsAsync(user.IdAppUser);

			return Mapper.Map<IEnumerable<Payment>>(result);
		}

		public async Task<ApplicationUser> RegisterCityHomesUserAsync(int? idAgent, string name, string email, string password, string phone)
		{
			var result = await _userDAL.RegisterCityHomesUserAsync(idAgent, name, email, password, phone);

			return Mapper.Map<ApplicationUser>(result);
		}

		public async Task<bool> SetCityHomesUserActiveAsync(int idAppUser)
		{
			return await _userDAL.SetCityHomesUserActiveAsync(idAppUser) > 0;
		}
	}
}
