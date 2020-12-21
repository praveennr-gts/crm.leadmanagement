using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Autofac.Integration.WebApi;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.ModuleContainer;
using log4net;
using log4net.Repository.Hierarchy;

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
			var applicationUser = (ApplicationUser) dynamicDataProviderFactory
				.CacheDataProvider[$"applicationUser_{externalAuthenticationToken}"];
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

				dynamicDataProviderFactory.CacheDataProvider[$"applicationUser_{externalAuthenticationToken}"] =
					applicationUser;
			}

			if (applicationUser == null)
			{
				logger.Error(
					$"Contacts API Error :: AuthenticateApiUserByToken :: Authentication failed for token ${externalAuthenticationToken}.");
				throw new Exception($"Authentication failed for token ${externalAuthenticationToken}.");
			}

			InitializeContactsContainer();

			return true;
		}

		private static void InitializeContactsContainer()
		{
			// Get your HttpConfiguration.
			var config = GlobalConfiguration.Configuration;

			var container = Container.Initialize(new List<Autofac.Module> {new ContactServiceModule()},
				builder =>
				{
					// Register your Web API controllers.
					builder.RegisterApiControllers(Assembly.GetExecutingAssembly());

					// OPTIONAL: Register the Auto-fac filter provider.
					builder.RegisterWebApiFilterProvider(config);

					// OPTIONAL: Register the Auto-fac model binder provider.
					builder.RegisterWebApiModelBinderProvider();
				});

			GlobalConfiguration.Configuration.DependencyResolver = new AutofacWebApiDependencyResolver(container);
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

		internal static bool SetApplicationUserToCache(ILog logger,
			IDynamicDataProviderFactory dynamicDataProviderFactory, ApplicationUser applicationUser,
			string externalAuthenticationToken)
		{
			if (string.IsNullOrEmpty(externalAuthenticationToken))
			{
				logger.Error(
					"Contacts API Error :: AuthenticateApiUserByToken :: Missing authentication token parameter.");
				throw new Exception("Missing authentication token parameter.");
			}
			if (applicationUser == null)
			{
				logger.Error(
					$"Contacts API Error :: AuthenticateApiUserByToken :: Authentication failed for token :: {externalAuthenticationToken}");
				throw new Exception("Authentication token is incorrect.");
			}

			dynamicDataProviderFactory.CacheDataProvider[$"applicationUser_{externalAuthenticationToken}"] =
				applicationUser;
			
			return true;
		}
	}
}
