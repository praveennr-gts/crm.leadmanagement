using Autofac.Integration.WebApi;
using AutoMapper;
using Gabriels.CRM.ApplicationService.Models.ContactsApi;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.ModuleContainer;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web.Http;
using Gabriels.CRM.ApplicationService.Controllers.FilterAttributes;

namespace Gabriels.CRM.ApplicationService.Controllers
{
	[Throttle(Name ="ContactsAPI", Seconds = 60)]
	public class ContactsController : ApiController
	{
		private const int PageStart = 0;
		private const int PageSize = 100;
		private static readonly ILog Logger = LogManager.GetLogger("ApplicationServiceExceptionLogger");

		private readonly IMapper _mapper;
		private readonly IContactsBL _contactsBL;
		private readonly IAccountBL _accountBL;
		private readonly IDynamicDataProviderFactory _dynamicDataProviderFactory;

		/// <summary>
		/// Contacts API controller's constructor.
		/// where we inject the necessary DLLs
		/// </summary>
		/// <param name="contactsBL"></param>
		/// <param name="accountBL"></param>
		/// <param name="dynamicDataProviderFactory"></param>
		public ContactsController(IContactsBL contactsBL, IAccountBL accountBL,
			IDynamicDataProviderFactory dynamicDataProviderFactory)
		{
			_contactsBL = contactsBL;
			_accountBL = accountBL;
			_dynamicDataProviderFactory = dynamicDataProviderFactory;

			var contactProfile = new ContactsMapperProfile();
			var mapperConfiguration = new MapperConfiguration(cfg =>
			{
				cfg.AddProfile(contactProfile);
				cfg.ValidateInlineMaps = false;
			});

			_mapper = mapperConfiguration.CreateMapper();
		}

		#region GetContacts API calls

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// If agent's email is preset, the contacts will be limited to that agent.
		/// </summary>
		/// <param name="authenticationToken"></param>
		/// <param name="startDate"></param>
		/// <param name="agentEmail"></param>
		/// <returns></returns>
		public async Task<ProcessActionResult> Get(string authenticationToken, DateTime startDate,
			string agentEmail = "") => await Get(authenticationToken, agentEmail, startDate, DateTime.Now);

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// If agent's email is preset, the contacts will be limited to that agent.
		/// </summary>
		/// <param name="authenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <param name="endDate"></param>
		/// <returns></returns>
		public async Task<ProcessActionResult> Get(string authenticationToken, string agentEmail, DateTime startDate,
			DateTime endDate) => await GetPaginatedContacts(authenticationToken, agentEmail, startDate, endDate);

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// If agent's email is preset, the contacts will be limited to that agent.
		/// </summary>
		/// <param name="authenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <param name="endDate"></param>
		/// <param name="pageStart"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		public async Task<ProcessActionResult> GetPaginatedContacts(string authenticationToken, string agentEmail,
			DateTime startDate, DateTime endDate, int pageStart = PageStart, int pageSize = PageSize)
		{
			Logger.Info("Contacts API :: GetPaginatedContacts :: Parameters" + Environment.NewLine +
			            $"    Authentication Token :: {authenticationToken} ::" + Environment.NewLine +
			            $"    Agent Email :: {agentEmail} ::" + Environment.NewLine +
			            $"    Start Date :: {startDate} ::" + Environment.NewLine +
			            $"    End Date :: {endDate} ::" + Environment.NewLine +
			            $"    Page Start :: {pageStart} ::" + Environment.NewLine +
			            $"    Page Size :: {pageSize} ::" + Environment.NewLine);
			try
			{
				var isAuthenticated = await AuthenticateApiUserByToken(authenticationToken);
				if (isAuthenticated)
				{
					var applicationUser = GetApplicationUserFromCache(authenticationToken);
					var result = await _contactsBL.GetContactsAsync(applicationUser.AccountHierarchy, agentEmail,
						startDate, endDate, pageStart, pageSize);

					var contacts = (result.Item1.Any()
						? await ProcessContactsESInfo(result.Item1.ToList())
						: new List<Contact>()).ToList();

					return new ProcessActionResult
					{
						Data = new
						{
							Contacts = contacts,
							Total = contacts.ToList().Count,
							ScrollId = !string.IsNullOrWhiteSpace(result.Item2) ? result.Item2 : string.Empty
						},
						SuccessStatus = true
					};
				}
				else
				{
					Logger.Error("Contacts API Error :: Authentication failed.");
					return new ProcessActionResult
					{
						Message = "Contacts API Error :: Authentication failed.",
						SuccessStatus = false
					};
				}
			}
			catch (Exception ex)
			{
				Logger.Error($"Contacts API Error :: {ex.Message}");
				return new ProcessActionResult
				{
					Message = $"Contacts API Error :: {ex.Message}",
					SuccessStatus = false
				};
			}
		}

		public async Task<ProcessActionResult> GetWithScrolling(string authenticationToken, string scrollId)
		{
			Logger.Info("Contacts API :: GetPaginatedContacts :: Parameters" + Environment.NewLine +
			            $"    Authentication Token :: {authenticationToken} ::" + Environment.NewLine +
			            $"    ScrolId :: {scrollId} ::" + Environment.NewLine);
			try
			{
				var isAuthenticated = await AuthenticateApiUserByToken(authenticationToken);
				if (isAuthenticated)
				{
					var applicationUser = GetApplicationUserFromCache(authenticationToken);
					var result = await _contactsBL.GetContactsWithScrollAsync(scrollId);

					var contacts = (result.Item1.Any()
						? await ProcessContactsESInfo(result.Item1.ToList())
						: new List<Contact>()).ToList();

					return new ProcessActionResult
					{
						Data = new
						{
							Contacts = contacts,
							Total = contacts.ToList().Count,
							ScrollId = !string.IsNullOrWhiteSpace(result.Item2) ? result.Item2 : string.Empty
						},
						SuccessStatus = false
					};
				}
				else
				{
					Logger.Error("Contacts API Error :: Authentication failed.");
					return new ProcessActionResult
					{
						Message = "Contacts API Error :: Authentication failed.",
						SuccessStatus = false
					};
				}
			}
			catch (Exception ex)
			{
				Logger.Error($"Contacts API Error :: {ex.Message}");
				return new ProcessActionResult
				{
					Message = $"Contacts API Error :: {ex.Message}",
					SuccessStatus = false
				};
			}
		}

		#endregion GetContacts API calls

		#region GetDeletedContacts API calls

		public async Task<ProcessActionResult> GetDeleted(string authenticationToken, DateTime startDate,
			string agentEmail = "") => await GetDeleted(authenticationToken, agentEmail, startDate, DateTime.Now);

		public async Task<ProcessActionResult> GetDeleted(string authenticationToken, string agentEmail, DateTime startDate,
			DateTime endDate) => await GetPaginatedDeletedContacts(authenticationToken, agentEmail, startDate, endDate);

		public async Task<ProcessActionResult> GetPaginatedDeletedContacts(string authenticationToken, string agentEmail,
			DateTime startDate, DateTime endDate, int pageStart = PageStart, int pageSize = PageSize)
		{
			Logger.Info("Contacts API :: GetPaginatedDeletedContacts :: Parameters" + Environment.NewLine +
			            $"    Authentication Token :: {authenticationToken} ::" + Environment.NewLine +
			            $"    Agent Email :: {agentEmail} ::" + Environment.NewLine +
			            $"    Start Date :: {startDate} ::" + Environment.NewLine +
			            $"    End Date :: {endDate} ::" + Environment.NewLine +
			            $"    Page Start :: {pageStart} ::" + Environment.NewLine +
			            $"    Page Size :: {pageSize} ::" + Environment.NewLine);
			try
			{
				var isAuthenticated = await AuthenticateApiUserByToken(authenticationToken);
				if (isAuthenticated)
				{
					var applicationUser = GetApplicationUserFromCache(authenticationToken);
					var result = (await _contactsBL.GetDeletedContactsAsync(
						             applicationUser.CurrentContext.IdAppUserContext, agentEmail,
						             startDate, endDate, pageStart, pageSize))?.ToList() ?? new List<int>();
					
					return new ProcessActionResult
					{
						Data = new
						{
							DeletedContacts = result,
							Total = result.Count,
							PageStart = pageStart,
							PageSize = pageSize
						},
						SuccessStatus = true
					};
				}
				else
				{
					Logger.Error("Contacts API Error :: Authentication failed.");
					return new ProcessActionResult
					{
						Message = "Contacts API Error :: Authentication failed.",
						SuccessStatus = false
					};
				}
			}
			catch (Exception ex)
			{
				Logger.Error($"Contacts API Error :: {ex.Message}");
				return new ProcessActionResult
				{
					Message = $"Contacts API Error :: {ex.Message}",
					SuccessStatus = false
				};
			}

			Logger.Error("Contacts API Error :: Unknown errors.");
			return new ProcessActionResult
			{
				Message = "Contacts API Error :: Unknown errors.",
				SuccessStatus = false
			};
		}

		#endregion GetDeletedContacts API calls

		#region Helper methods

		private async Task<bool> AuthenticateApiUserByToken(string authenticationToken)
		{
			if (string.IsNullOrEmpty(authenticationToken))
			{
				Logger.Error("Contacts API Error :: AuthenticateApiUserByToken :: Missing authentication token parameter.");
				throw new Exception("Missing authentication token parameter.");
			}

			//try authentication and set of application user
			var applicationUser = (ApplicationUser) _dynamicDataProviderFactory.CacheDataProvider[$"applicationUser_{authenticationToken}"];
			if (applicationUser == null)
			{
				applicationUser = await _accountBL.GetApplicationUserInfoByExternalTokenAsync(authenticationToken);
				if (applicationUser == null)
				{
					Logger.Error($"Contacts API Error :: AuthenticateApiUserByToken :: Authentication token is incorrect :: {authenticationToken}");
					throw new Exception("Authentication token is incorrect.");
				}
				_dynamicDataProviderFactory.CacheDataProvider[$"applicationUser_{authenticationToken}"] = applicationUser;
			}

			if (applicationUser == null)
			{
				Logger.Error($"Contacts API Error :: AuthenticateApiUserByToken :: Authentication failed for token ${authenticationToken}.");
				throw new Exception($"Authentication failed for token ${authenticationToken}.");
			}
				
			// Get your HttpConfiguration.
			var config = GlobalConfiguration.Configuration;

			var container = Container.Initialize(new List<Autofac.Module> { new ContactServiceModule() },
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

			return true;
		}

		private ApplicationUser GetApplicationUserFromCache(string authenticationToken)
		{
			if (string.IsNullOrWhiteSpace(authenticationToken))
			{
				return null;
			}

			//try authentication and get of application user
			var applicationUser = (ApplicationUser)_dynamicDataProviderFactory.CacheDataProvider[
				$"applicationUser_{authenticationToken}"];
			if (applicationUser == null)
			{
				Logger.Error("Contacts API Error :: GetApplicationUserFromCache :: Authentication token is incorrect.");
				throw new Exception("Authentication token is incorrect.");
			}

			return applicationUser;
		}

		private async Task<IEnumerable<Contact>> ProcessContactsESInfo(IEnumerable<ContactESInfo> list)
		{
			if (list == null)
			{
				return null;
			}

			var contactESInfos = list.ToList();
			if (!contactESInfos.Any())
			{
				return new List<Contact>();
			}

			var idAgents = contactESInfos.Select(contact => contact.IdAgent);
			var appUserLookup = (await _accountBL.GetApplicationUsersByIdAgentsAsync(idAgents))?.ToList();

			if (appUserLookup == null || !appUserLookup.Any())
			{
				return _mapper.Map<List<Contact>>(contactESInfos);
			}

			var processedContacts = new List<Contact>();
			foreach (var contactESInfo in contactESInfos)
			{
				var contact = _mapper.Map<Contact>(contactESInfo);
				var item = appUserLookup.FirstOrDefault(rec => string.Equals(rec.IdAgent, contactESInfo.IdAgent,
					StringComparison.CurrentCultureIgnoreCase));
				if (item != null)
				{
					contact.AgentEmail = item.Name;
				}

				processedContacts.Add(contact);
			}

			return processedContacts;
		}

		#endregion Helper methods
	}
}
