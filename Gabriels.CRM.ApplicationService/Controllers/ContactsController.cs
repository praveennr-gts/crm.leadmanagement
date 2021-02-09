using AutoMapper;
using Gabriels.CRM.ApplicationService.Controllers.FilterAttributes;
using Gabriels.CRM.ApplicationService.Models;
using Gabriels.CRM.ApplicationService.Models.ContactsApi;
using Gabriels.CRM.ApplicationService.Utilities;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Contacts.Api;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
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
		private const int From = 0;
		private const int Size = 100;
		private static readonly ILog Logger = LogManager.GetLogger("ApplicationServiceExceptionLogger");

		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public IAccountBL AccountBL { get; set; }

		public IContactsApiBL ContactsApiBL { get; set; }

		public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }

		public IElasticSearchContactsProcessor ElasticSearchContactsProcessor { get; set; }

		public ContactsController()
		{
		}

		/// <summary>
		/// Contacts API controller's constructor.
		/// where we inject the necessary DLLs
		/// </summary>
		/// <param name="contactsApiBL"></param>
		/// <param name="accountBL"></param>
		/// <param name="dynamicDataProviderFactory"></param>
		public ContactsController(IContactsApiBL contactsApiBL, IAccountBL accountBL,
			IDynamicDataProviderFactory dynamicDataProviderFactory)
		{
			ContactsApiBL = contactsApiBL;
			AccountBL = accountBL;
			DynamicDataProviderFactory = dynamicDataProviderFactory;

			var contactProfile = new ContactsMapperProfile();
			var mapperConfiguration = new MapperConfiguration(cfg =>
			{
				cfg.AddProfile(contactProfile);
				cfg.ValidateInlineMaps = false;
			});

			var mapper = mapperConfiguration.CreateMapper();
			ElasticSearchContactsProcessor = new ElasticSearchContactsProcessor(AccountBL, mapper);
		}

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="startDate"></param>
		/// <returns></returns>
		public async Task<ProcessResultContacts> Get(string externalAuthenticationToken, DateTime startDate)
			=> await Get(externalAuthenticationToken, "", startDate, DateTime.Now, From, Size);

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="startDate"></param>
		/// <param name="endDate"></param>
		/// <returns></returns>
		public async Task<ProcessResultContacts> Get(string externalAuthenticationToken, DateTime startDate,
			DateTime endDate)
			=> await Get(externalAuthenticationToken, "", startDate, endDate, From, Size);

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="startDate"></param>
		/// <param name="from"></param>
		/// <param name="size"></param>
		/// <returns></returns>
		public async Task<ProcessResultContacts> Get(string externalAuthenticationToken, DateTime startDate,
			int from, int size)
			=> await Get(externalAuthenticationToken, "", startDate, DateTime.Now, from, size);

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="startDate"></param>
		/// <param name="endDate"></param>
		/// <param name="from"></param>
		/// <param name="size"></param>
		/// <returns></returns>
		public async Task<ProcessResultContacts> Get(string externalAuthenticationToken, DateTime startDate,
			DateTime endDate, int from, int size)
			=> await Get(externalAuthenticationToken, "", startDate, endDate, from, size);

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <returns></returns>
		public async Task<ProcessResultContacts> Get(string externalAuthenticationToken, string agentEmail,
			DateTime startDate)
			=> await Get(externalAuthenticationToken, agentEmail, startDate, DateTime.Now, From, Size);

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
			=> await Get(externalAuthenticationToken, agentEmail, startDate, endDate, From, Size);

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// If agent's email is preset, the contacts will be limited to that agent.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <param name="from"></param>
		/// <param name="size"></param>
		/// <returns></returns>
		public async Task<ProcessResultContacts> Get(string externalAuthenticationToken, string agentEmail,
			DateTime startDate, int from, int size)
			=> await Get(externalAuthenticationToken, agentEmail, startDate, DateTime.Now, from, size);

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// If agent's email is preset, the contacts will be limited to that agent.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <param name="endDate"></param>
		/// <param name="from"></param>
		/// <param name="size"></param>
		/// <returns></returns>
		public async Task<ProcessResultContacts> Get(string externalAuthenticationToken, string agentEmail,
			DateTime startDate, DateTime endDate, int from, int size)
		{
			Logger.Info("Contacts API :: GetPaginated :: Parameters" + Environment.NewLine +
			            $"    Authentication Token :: {externalAuthenticationToken} ::" + Environment.NewLine +
			            $"    Agent Email :: {agentEmail} ::" + Environment.NewLine +
			            $"    Start Date :: {startDate} ::" + Environment.NewLine +
			            $"    End Date :: {endDate} ::" + Environment.NewLine +
			            $"    Page Start :: {from} ::" + Environment.NewLine +
			            $"    Page Size :: {size} ::" + Environment.NewLine);
			try
			{
				var isAuthenticated = await AuthenticationManager.AuthenticateApiUserByExternalToken(Logger,
					DynamicDataProviderFactory, AccountBL, externalAuthenticationToken);
				if (isAuthenticated)
				{
					var applicationUser = AuthenticationManager.GetApplicationUserFromCache(Logger,
						DynamicDataProviderFactory, externalAuthenticationToken);
					startDate = startDate.Date;
					endDate = endDate.Date;

					var result = await ContactsApiBL.GetContactsAsync(applicationUser.AccountHierarchy, agentEmail,
						startDate, endDate, from, size);

					var contacts = (result?.Item1 != null && result.Item1.Any()
						? await ElasticSearchContactsProcessor.ProcessContactsESInfo(result.Item1.ToList())
						: new List<Contact>()).ToList();
					var total = contacts.Count;
					var scrollId = !string.IsNullOrWhiteSpace(result?.Item2) ? result.Item2 : string.Empty;

					return new ProcessResultContacts
					{
						Data = contacts,
						RetrievedContacts = total,
						TotalContacts = result?.Item3 ?? -1,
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
			            $"    ScrollId :: {scrollId} ::" + Environment.NewLine);
			try
			{
				var isAuthenticated = await AuthenticationManager.AuthenticateApiUserByExternalToken(Logger,
					DynamicDataProviderFactory, AccountBL, externalAuthenticationToken);
				if (isAuthenticated)
				{
					var result = await ContactsApiBL.GetContactsWithScrollAsync(scrollId);

					var contacts = (result.Item1.Any()
						? await ElasticSearchContactsProcessor.ProcessContactsESInfo(result.Item1.ToList())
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
	}
}
