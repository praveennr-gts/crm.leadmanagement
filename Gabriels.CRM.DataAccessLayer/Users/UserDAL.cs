using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Users;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Users;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Users
{
	class UserDAL : BaseDataAccessLayer, IUserDAL
	{
		public UserDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<PaymentInfo>> GetAppUserRecurringPaymentsAsync(int idAppUser)
		{
			return await QueryAsync<PaymentInfo>("usp_CRM_GetAppUserRecurringPayments", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<IEnumerable<PaymentInfo>> GetMyActiveSubscriptionsAsync(int idAppUser)
		{
			return await QueryAsync<PaymentInfo>("usp_CRM_GetActiveSubscriptionsByIdAppUser", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<ApplicationUserInfo> RegisterCityHomesUserAsync(string name, string email, string password, string phone, IList<ServiceAreaInfo> serviceAreas)
		{
			return await QueryFirstOrDefaultAsync<ApplicationUserInfo>("usp_CRM_RegisterCityHomesUser", new
			{
				Name = name,
				Email = email,
				Password = password,
				Phone = phone,
				ServiceAreas = (serviceAreas ?? new List<ServiceAreaInfo>()).AsTableValuedParameter(
						TVPType.ServiceArea, TVPColumnDefinition.ServiceAreaType)
			});
		}

		public async Task<int> SetCityHomesUserActiveAsync(int idAppUser, string packageType)
		{
			return await ExecuteAsync("usp_Admin_SetCityHomesUserActive", new
			{
				IdAppUser = idAppUser,
				PackageType = packageType
			});
		}

		public async Task<int> CheckAppUserIsActive(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<int>("usp_CRM_CheckAppUserIsActive", new { IdAppUser = idAppUser });
		}

		public async Task<int> MarkPrimaryEmailAsVerified(int idAppUserContext)
		{
			return await QueryFirstOrDefaultAsync<int>("usp_CRM_MarkPrimaryEmailAsVerified", new
			{
				IdAppUserContext = idAppUserContext
			});
		}

        public async Task<bool> IsDisplayFeedbackModelByProductAsync(int idAppUser, int idProduct)
        {
            return await QueryFirstOrDefaultAsync<bool>("usp_CRM_IsDisplayFeedbackModelByProduct", new
            {
                IdAppUser = idAppUser,
                IdProduct = idProduct
            });
        }

        public async Task<int> SaveFeedbackAsync(int idAppUser, int idProduct, int rating, string comment, string idListing)
        {
            return await ExecuteAsync("usp_CRM_SaveUserFeedback", new
            {
                IdAppUser = idAppUser,				
                IdProduct = idProduct,
                Rating = rating,
                Comment = comment,
                IdListing = idListing
            });
        }
    }
}
