using AutoMapper;
using Gabriels.CRM.ApplicationService.Controllers.FilterAttributes;
using Gabriels.CRM.ApplicationService.Models;
using Gabriels.CRM.ApplicationService.Models.ContactsApi;
using Gabriels.CRM.ApplicationService.Utilities;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace Gabriels.CRM.ApplicationService.Controllers
{
	[Throttle(Name = "ContactsAPI-Contacts", Seconds = 2)]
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
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="startDate"></param>
		/// <returns></returns>
		public async Task<ProcessResultContacts> Get(string externalAuthenticationToken, DateTime startDate)
			=> await Get(externalAuthenticationToken, "", startDate, DateTime.Now, PageStart, PageSize);

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <returns></returns>
		public async Task<ProcessResultContacts> Get(string externalAuthenticationToken, string agentEmail,
			DateTime startDate)
			=> await Get(externalAuthenticationToken, agentEmail, startDate, DateTime.Now, PageStart, PageSize);
		
		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// If agent's email is preset, the contacts will be limited to that agent.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <param name="endDate"></param>
		/// <returns></returns>
		public async Task<ProcessResultContacts> Get(string externalAuthenticationToken, string agentEmail,
			DateTime startDate, DateTime endDate)
			=> await Get(externalAuthenticationToken, agentEmail, startDate, endDate, PageStart, PageSize);

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="startDate"></param>
		/// <param name="pageStart"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		public async Task<ProcessResultContacts> Get(string externalAuthenticationToken, DateTime startDate,
			int pageStart, int pageSize)
			=> await Get(externalAuthenticationToken, "", startDate, DateTime.Now, pageStart, pageSize);

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// If agent's email is preset, the contacts will be limited to that agent.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <param name="pageStart"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		public async Task<ProcessResultContacts> Get(string externalAuthenticationToken, string agentEmail,
			DateTime startDate, int pageStart, int pageSize)
			=> await Get(externalAuthenticationToken, agentEmail, startDate, DateTime.Now, pageStart, pageSize);
		
		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// If agent's email is preset, the contacts will be limited to that agent.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <param name="endDate"></param>
		/// <param name="pageStart"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		public async Task<ProcessResultContacts> Get(string externalAuthenticationToken, string agentEmail,
			DateTime startDate, DateTime endDate, int pageStart, int pageSize)
		{
			Logger.Info("Contacts API :: GetPaginated :: Parameters" + Environment.NewLine +
			            $"    Authentication Token :: {externalAuthenticationToken} ::" + Environment.NewLine +
			            $"    Agent Email :: {agentEmail} ::" + Environment.NewLine +
			            $"    Start Date :: {startDate} ::" + Environment.NewLine +
			            $"    End Date :: {endDate} ::" + Environment.NewLine +
			            $"    Page Start :: {pageStart} ::" + Environment.NewLine +
			            $"    Page Size :: {pageSize} ::" + Environment.NewLine);
			try
			{
				var isAuthenticated = await AuthenticationManager.AuthenticateApiUserByExternalToken(Logger,
					_dynamicDataProviderFactory, _accountBL, externalAuthenticationToken);
				if (isAuthenticated)
				{
					var applicationUser = AuthenticationManager.GetApplicationUserFromCache(Logger,
						_dynamicDataProviderFactory, externalAuthenticationToken);
					var result = await _contactsBL.GetContactsAsync(applicationUser.AccountHierarchy, agentEmail,
						startDate, endDate, pageStart, pageSize);

					var contacts = (result?.Item1 != null && result.Item1.Any()
						? await ProcessContactsESInfo(result.Item1.ToList())
						: new List<Contact>()).ToList();
					var total = contacts.Count;
					var scrollId = !string.IsNullOrWhiteSpace(result?.Item2) ? result.Item2 : string.Empty;

					return new ProcessResultContacts
					{
						Data = contacts,
						RetrievedContacts = total,
						TotalContacts = result.Item3,
						ScrollId = scrollId,
						SuccessStatus = true
					};
				}
				else
				{
					Logger.Error("Contacts API Error :: Authentication failed.");
					return new ProcessResultContacts
					{
						Message = "Contacts API Error :: Authentication failed.",
						SuccessStatus = false
					};
				}
			}
			catch (Exception ex)
			{
				Logger.Error($"Contacts API Error :: {ex.Message}");
				return new ProcessResultContacts
				{
					Message = $"Contacts API Error :: {ex.Message}",
					SuccessStatus = false
				};
			}
		}

		/// <summary>
		/// Get contacts for scrollId sent as parameter.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="scrollId"></param>
		/// <returns></returns>
		public async Task<ProcessResultContacts> GetWithScrolling(string externalAuthenticationToken, string scrollId)
		{
			Logger.Info("Contacts API :: GetPaginated :: Parameters" + Environment.NewLine +
			            $"    Authentication Token :: {externalAuthenticationToken} ::" + Environment.NewLine +
			            $"    ScrolId :: {scrollId} ::" + Environment.NewLine);
			try
			{
				var isAuthenticated = await AuthenticationManager.AuthenticateApiUserByExternalToken(Logger,
					_dynamicDataProviderFactory, _accountBL, externalAuthenticationToken);
				if (isAuthenticated)
				{
					var result = await _contactsBL.GetContactsWithScrollAsync(scrollId);

					var contacts = (result.Item1.Any()
						? await ProcessContactsESInfo(result.Item1.ToList())
						: new List<Contact>()).ToList();

					return new ProcessResultContacts
					{
						Data = contacts,
						RetrievedContacts = contacts.ToList().Count,
						TotalContacts = result.Item3,
						ScrollId = !string.IsNullOrWhiteSpace(result.Item2) ? result.Item2 : string.Empty,
						SuccessStatus = true
					};
				}
				else
				{
					Logger.Error("Contacts API Error :: Authentication failed.");
					return new ProcessResultContacts
					{
						Message = "Contacts API Error :: Authentication failed.",
						SuccessStatus = false
					};
				}
			}
			catch (Exception ex)
			{
				Logger.Error($"Contacts API Error :: {ex.Message}");
				return new ProcessResultContacts
				{
					Message = $"Contacts API Error :: {ex.Message}",
					SuccessStatus = false
				};
			}
		}

		#endregion GetContacts API calls

		#region Helper methods

		/// <summary>
		/// Add agent info to the contacts from result.
		/// </summary>
		/// <param name="list"></param>
		/// <returns></returns>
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
					contact.AgentEmail = item.Email;
				}

				processedContacts.Add(contact);
			}

			return processedContacts;
		}

		#endregion Helper methods
	}
}
