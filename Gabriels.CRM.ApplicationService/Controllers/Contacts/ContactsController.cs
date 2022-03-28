using Gabriels.CRM.ApplicationService.Filters;
using Gabriels.CRM.ApplicationService.Models.Contacts;
using Gabriels.CRM.ApplicationService.Processors;
using Gabriels.CRM.ApplicationService.Responses.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Api;
using Gabriels.CRM.Common.Authorization;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;

namespace Gabriels.CRM.ApplicationService.Controllers
{
	[Throttle(Name = "ContactsAPI-Contacts", Seconds = 2)]
	public class ContactsController : ApiController
	{
		private const int From = 0;
		private const int Size = 100;
		private static readonly ILog Logger = LogManager.GetLogger("ApplicationServiceExceptionLogger");

		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public IContactsApiBL ContactsApiBL { get; set; }

		public IContactsApiDAL ContactsApiDAL { get; set; }

		public IElasticSearchContactsProcessor ElasticSearchContactsProcessor { get; set; }

		public IDatabaseContactsProcessor DatabaseContactsProcessor { get; set; }

		public IExternalAuthorizationBL ExternalAuthorizationBL { get; set; }

		/// <summary>
		/// Contacts API controller's constructor.
		/// where we inject the necessary DLLs
		/// </summary>
		/// <param name="contactsApiBL"></param>
		/// <param name="applicationUserProvider"></param>
		/// <param name="externalAuthorizationBL"></param>
		public ContactsController(IContactsApiBL contactsApiBL, IApplicationUserProvider applicationUserProvider,
			IExternalAuthorizationBL externalAuthorizationBL, IContactsApiDAL contactsApiDAL)
		{
			ApplicationUserProvider = applicationUserProvider;
			ContactsApiBL = contactsApiBL;

			ContactsApiDAL = contactsApiDAL;
			DatabaseContactsProcessor = new DatabaseContactsProcessor(contactsApiDAL);

			ExternalAuthorizationBL = externalAuthorizationBL;
			ElasticSearchContactsProcessor = new ElasticSearchContactsProcessor(ExternalAuthorizationBL);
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
				var applicationUser = ApplicationUserProvider.GetApplicationUser();
				if (applicationUser?.CurrentContext.AccountHierarchy != null)
				{
					startDate = startDate.Date;
					endDate = endDate.Date;

					var result = await ContactsApiBL.GetContactsAsync(applicationUser.CurrentContext.AccountHierarchy, agentEmail,
						startDate, endDate, from, size);

					var contacts = (result?.Item1 != null && result.Item1.Any()
						? await ElasticSearchContactsProcessor.ProcessContactsESInfo(result.Item1.ToList())
						: new List<Contact>()).ToList();

					if (contacts.Count > 0)
					{
						contacts = (await DatabaseContactsProcessor.MergeDatabaseInfoInExistingContacts(contacts)).ToList();
					}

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
				var applicationUser = ApplicationUserProvider.GetApplicationUser();
				if (applicationUser != null)
				{
					var (contactESInfoList, nextScrollId, totalContacts) = await ContactsApiBL.GetContactsWithScrollAsync(scrollId);

					var contacts = (contactESInfoList.Any()
						? await ElasticSearchContactsProcessor.ProcessContactsESInfo(contactESInfoList.ToList())
						: new List<Contact>()).ToList();

					if (contacts.Count > 0)
					{
						contacts = (await DatabaseContactsProcessor.MergeDatabaseInfoInExistingContacts(contacts)).ToList();
					}

					return new ProcessResultContacts
					{
						Data = contacts,
						RetrievedContacts = contacts.ToList().Count,
						TotalContacts = totalContacts,
						ScrollId = !string.IsNullOrWhiteSpace(nextScrollId) ? nextScrollId : string.Empty,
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
