//using System.Web;
//using Gabriels.CRM.BusinessLayer.Account;
//using Gabriels.CRM.BusinessLayer.Entities.Account;
//using Gabriels.CRM.Common.Authorization;
//using Gabriels.CRM.Common.ContextDataProvider;
//using Gabriels.CRM.Common.Logging;
//using Gabriels.CRM.ModuleContainer;

//namespace Gabriels.CRM.ApplicationService
//{
//	public class ContactsApiApplicationUserProvider : IApplicationUserProvider
//	{
//		private readonly IAccountBL _accountBL;
//		private readonly IDynamicDataProviderFactory _dynamicDataProviderFactory;

//		public ContactsApiApplicationUserProvider(IAccountBL accountBL,
//			IDynamicDataProviderFactory dynamicDataProviderFactory)
//		{
//			_accountBL = accountBL;
//			_dynamicDataProviderFactory = dynamicDataProviderFactory;
//		}

//		public ApplicationUser GetApplicationUser()
//		{
//			if (HttpContext.Current != null)
//			{
//				var requestQueryString = HttpContext.Current.Request.QueryString;
//				if (requestQueryString.HasKeys() && !string.IsNullOrEmpty(requestQueryString["AuthenticationToken"]))
//				{
//					var authenticationToken = requestQueryString["AuthenticationToken"];
//					return GetApplicationUserFromCache(authenticationToken);
//				}
//			}

//			return null;
//		}

//		private ApplicationUser GetApplicationUserFromCache(string authenticationToken)
//		{
//			if (string.IsNullOrWhiteSpace(authenticationToken))
//			{
//				return null;
//			}

//			//try authentication and get of application user
//			var applicationUser = (ApplicationUser) _dynamicDataProviderFactory.CacheDataProvider[
//				$"applicationUser_{authenticationToken}"];
//			if (applicationUser == null)
//			{
//				throw new CRMException("Authentication token is incorrect.");
//			}

//			return applicationUser;
//		}

//		public ApplicationUser GetApplicationUser(string authenticationToken)
//		{
//			return GetApplicationUserFromCache(authenticationToken);
//		}
//	}
//}