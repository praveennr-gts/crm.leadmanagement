using Gabriels.CRM.ApplicationService.Models;
using Gabriels.CRM.BusinessLayer.Contacts.Api;
using Gabriels.CRM.Common.Authorization;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;
using Gabriels.CRM.ApplicationService.Filters;
using Gabriels.CRM.ApplicationService.Models.Contacts;
using Gabriels.CRM.ApplicationService.Processors;
using Gabriels.CRM.ApplicationService.Responses;
using Gabriels.CRM.ApplicationService.Responses.Contacts;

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

		public IElasticSearchContactsProcessor ElasticSearchContactsProcessor { get; set; }

		public IExternalAuthorizationBL ExternalAuthorizationBL { get; set; }

		/// <summary>
		/// Contacts API controller's constructor.
		/// where we inject the necessary DLLs
		/// </summary>
		/// <param name="contactsApiBL"></param>
		/// <param name="applicationUserProvider"></param>
		/// <param name="externalAuthorizationBL"></param>
		public ContactsController(IContactsApiBL contactsApiBL, IApplicationUserProvider applicationUserProvider,
			IExternalAuthorizationBL externalAuthorizationBL)
		{
			ContactsApiBL = contactsApiBL;
			ApplicationUserProvider = applicationUserProvider;
			ExternalAuthorizationBL = externalAuthorizationBL;

			ElasticSearchContactsProcessor = new ElasticSearchContactsProcessor(ExternalAuthorizationBL);
		}

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="startDate"></param>
		/// <returns></returns>
		public async Task<ContactsResultsResponseMessage> Get(string externalAuthenticationToken, DateTime startDate)
			=> await Get(externalAuthenticationToken, "", startDate, DateTime.Now, From, Size);

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="startDate"></param>
		/// <param name="endDate"></param>
		/// <returns></returns>
		public async Task<ContactsResultsResponseMessage> Get(string externalAuthenticationToken, DateTime startDate,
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
		public async Task<ContactsResultsResponseMessage> Get(string externalAuthenticationToken, DateTime startDate,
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
		public async Task<ContactsResultsResponseMessage> Get(string externalAuthenticationToken, DateTime startDate,
			DateTime endDate, int from, int size)
			=> await Get(externalAuthenticationToken, "", startDate, endDate, from, size);

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <returns></returns>
		public async Task<ContactsResultsResponseMessage> Get(string externalAuthenticationToken, string agentEmail,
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
		public async Task<ContactsResultsResponseMessage> Get(string externalAuthenticationToken, string agentEmail,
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
		public async Task<ContactsResultsResponseMessage> Get(string externalAuthenticationToken, string agentEmail,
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
		public async Task<ContactsResultsResponseMessage> Get(string externalAuthenticationToken, string agentEmail,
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
				if (applicationUser?.AccountHierarchy != null)
				{
					startDate = startDate.Date;
					endDate = endDate.Date;

					var result = await ContactsApiBL.GetContactsAsync(applicationUser.AccountHierarchy, agentEmail,
						startDate, endDate, from, size);

					var contacts = (result?.Item1 != null && result.Item1.Any()
						? await ElasticSearchContactsProcessor.ProcessContactsESInfo(result.Item1.ToList())
						: new List<Contact>()).ToList();
					var total = contacts.Count;
					var scrollId = !string.IsNullOrWhiteSpace(result?.Item2) ? result.Item2 : string.Empty;

					return new ContactsResultsResponseMessage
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
					return new ContactsResultsResponseMessage
					{
						Message = "Contacts API Error :: Authentication failed.",
						SuccessStatus = false
					};
				}
			}
			catch (Exception ex)
			{
				Logger.Error($"Contacts API Error :: {ex.Message}");
				return new ContactsResultsResponseMessage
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
		public async Task<ContactsResultsResponseMessage> GetWithScrolling(string externalAuthenticationToken, string scrollId)
		{
			Logger.Info("Contacts API :: GetPaginated :: Parameters" + Environment.NewLine +
			            $"    Authentication Token :: {externalAuthenticationToken} ::" + Environment.NewLine +
			            $"    ScrollId :: {scrollId} ::" + Environment.NewLine);
			try
			{
				var applicationUser = ApplicationUserProvider.GetApplicationUser();
				if (applicationUser != null)
				{
					var result = await ContactsApiBL.GetContactsWithScrollAsync(scrollId);

					var contacts = (result.Item1.Any()
						? await ElasticSearchContactsProcessor.ProcessContactsESInfo(result.Item1.ToList())
						: new List<Contact>()).ToList();

					return new ContactsResultsResponseMessage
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
					return new ContactsResultsResponseMessage
					{
						Message = "Contacts API Error :: Authentication failed.",
						SuccessStatus = false
					};
				}
			}
			catch (Exception ex)
			{
				Logger.Error($"Contacts API Error :: {ex.Message}");
				return new ContactsResultsResponseMessage
				{
					Message = $"Contacts API Error :: {ex.Message}",
					SuccessStatus = false
				};
			}
		}
	}
}
