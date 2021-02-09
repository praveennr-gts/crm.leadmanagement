using Autofac.Integration.WebApi;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.ModuleContainer;
using log4net;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using System.Web.Http;

namespace Gabriels.CRM.ApplicationService.Utilities
{
	public class AuthenticationManager
	{
		internal static async Task<bool> AuthenticateApiUserByExternalToken(ILog logger,
			IDynamicDataProviderFactory dynamicDataProviderFactory, IAccountBL accountProvider,
			string externalAuthenticationToken)
		{
			if (string.IsNullOrEmpty(externalAuthenticationToken))
			{
				logger.Error(
					"Contacts API Error :: AuthenticateApiUserByToken :: Missing authentication token parameter.");
				throw new Exception("Missing authentication token parameter.");
			}

			//try authentication and set of application user
			var applicationUser = (ApplicationUser) dynamicDataProviderFactory.CacheDataProvider[$"applicationUser_{externalAuthenticationToken}"];
			if (applicationUser == null)
			{
				applicationUser = await accountProvider
					.GetApplicationUserInfoByExternalTokenAsync(externalAuthenticationToken);
				if (applicationUser == null)
				{
					logger.Error(
						$"Contacts API Error :: AuthenticateApiUserByToken :: Authentication token is incorrect :: {externalAuthenticationToken}");
					throw new Exception("Authentication token is incorrect.");
				}

				dynamicDataProviderFactory.CacheDataProvider[$"applicationUser_{externalAuthenticationToken}"] = applicationUser;
			}

			if (applicationUser == null)
			{
				logger.Error(
					$"Contacts API Error :: AuthenticateApiUserByToken :: Authentication failed for token ${externalAuthenticationToken}.");
				throw new Exception($"Authentication failed for token ${externalAuthenticationToken}.");
			}

			return true;
		}

		internal static ApplicationUser GetApplicationUserFromCache(ILog logger,
			IDynamicDataProviderFactory dynamicDataProviderFactory, 
			string externalAuthenticationToken)
		{
			if (string.IsNullOrWhiteSpace(externalAuthenticationToken))
			{
				return null;
			}

			//try authentication and get of application user
			var applicationUser = (ApplicationUser) dynamicDataProviderFactory
				.CacheDataProvider[$"applicationUser_{externalAuthenticationToken}"];
			if (applicationUser == null)
			{
				logger.Error("Contacts API Error :: GetApplicationUserFromCache :: Authentication token is incorrect.");
				throw new Exception("Authentication token is incorrect.");
			}

			return applicationUser;
		}
	}
}
