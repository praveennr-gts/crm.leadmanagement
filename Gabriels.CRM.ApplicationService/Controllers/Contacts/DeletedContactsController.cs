using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;
using Gabriels.CRM.ApplicationService.Filters;
using Gabriels.CRM.ApplicationService.Responses;
using Gabriels.CRM.ApplicationService.Responses.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Api;
using Gabriels.CRM.Common.Authorization;
using log4net;

namespace Gabriels.CRM.ApplicationService.Controllers.Contacts
{
	[Throttle(Name = "ContactsAPI-DeletedContacts", Seconds = 2)]
	public class DeletedContactsController : ApiController
	{
		private const int From = 0;
		private const int Size = 100;
		private static readonly ILog Logger = LogManager.GetLogger("ApplicationServiceExceptionLogger");

		private IApplicationUserProvider ApplicationUserProvider { get; }

		private IContactsApiBL ContactsApiBL { get; }

		public DeletedContactsController(IApplicationUserProvider applicationUserProvider, IContactsApiBL contactsApiBL)
		{
			ApplicationUserProvider = applicationUserProvider;
			ContactsApiBL = contactsApiBL;
		}

		#region GetDeletedContacts API calls

		/// <summary>
		/// Get deleted contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="startDate"></param>
		/// <returns></returns>
		public async Task<DeletedContactsResponseMessage> Get(string externalAuthenticationToken, DateTime startDate)
			=> await Get(externalAuthenticationToken, "", startDate, DateTime.Now, From, Size);

		/// <summary>
		/// Get deleted contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="startDate"></param>
		/// <param name="endDate"></param>
		/// <returns></returns>
		public async Task<DeletedContactsResponseMessage> Get(string externalAuthenticationToken, DateTime startDate,
			DateTime endDate)
			=> await Get(externalAuthenticationToken, "", startDate, endDate, From, Size);

		/// <summary>
		/// Get deleted contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="startDate"></param>
		/// <param name="from"></param>
		/// <param name="size"></param>
		/// <returns></returns>
		public async Task<DeletedContactsResponseMessage> Get(string externalAuthenticationToken, DateTime startDate,
			int from, int size)
			=> await Get(externalAuthenticationToken, "", startDate, DateTime.Now, from, size);

		/// <summary>
		/// Get deleted contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="startDate"></param>
		/// <param name="endDate"></param>
		/// <param name="from"></param>
		/// <param name="size"></param>
		/// <returns></returns>
		public async Task<DeletedContactsResponseMessage> Get(string externalAuthenticationToken, DateTime startDate,
			DateTime endDate, int from, int size)
			=> await Get(externalAuthenticationToken, "", startDate, endDate, from, size);

		/// <summary>
		/// Get deleted contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <returns></returns>
		public async Task<DeletedContactsResponseMessage> Get(string externalAuthenticationToken, string agentEmail,
			DateTime startDate)
			=> await Get(externalAuthenticationToken, agentEmail, startDate, DateTime.Now, From, Size);

		/// <summary>
		/// Get deleted contacts for a time frame, starting with the mentioned DateTime variable.
		/// If agent's email is preset, the contacts will be limited to that agent.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <param name="endDate"></param>
		/// <returns></returns>
		public async Task<DeletedContactsResponseMessage> Get(string externalAuthenticationToken, string agentEmail,
			DateTime startDate, DateTime endDate)
			=> await Get(externalAuthenticationToken, agentEmail, startDate, endDate, From, Size);

		/// <summary>
		/// Get deleted contacts for a time frame, starting with the mentioned DateTime variable.
		/// If agent's email is preset, the contacts will be limited to that agent.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <param name="from"></param>
		/// <param name="size"></param>
		/// <returns></returns>
		public async Task<DeletedContactsResponseMessage> Get(string externalAuthenticationToken, string agentEmail,
			DateTime startDate, int from, int size)
			=> await Get(externalAuthenticationToken, agentEmail, startDate, DateTime.Now, from, size);

		/// <summary>
		/// Get deleted contacts for a time frame, starting with the mentioned DateTime variable.
		/// If agent's email is preset, the contacts will be limited to that agent.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <param name="endDate"></param>
		/// <param name="from"></param>
		/// <param name="size"></param>
		/// <returns></returns>
		public async Task<DeletedContactsResponseMessage> Get(string externalAuthenticationToken, string agentEmail,
			DateTime startDate, DateTime endDate, int from, int size)
		{
			Logger.Info("Contacts API :: GetPaginatedDeletedContacts :: Parameters" + Environment.NewLine +
			            $"    Authentication Token :: {externalAuthenticationToken} ::" + Environment.NewLine +
			            $"    Agent Email :: {agentEmail} ::" + Environment.NewLine +
			            $"    Start Date :: {startDate} ::" + Environment.NewLine +
			            $"    End Date :: {endDate} ::" + Environment.NewLine +
			            $"    Page Start :: {from} ::" + Environment.NewLine +
			            $"    Page Size :: {size} ::" + Environment.NewLine);
			try
			{
				var applicationUser = ApplicationUserProvider.GetApplicationUser();
				if (applicationUser?.CurrentContext != null)
				{
					startDate = startDate.Date;
					endDate = endDate.Date;

					var result = await ContactsApiBL.GetDeletedContactsAsync(applicationUser.CurrentContext
						.IdAppUserContext, agentEmail, startDate, endDate, from, size);

					var deletedContacts = result.Item1?.ToList() ?? new List<int>();
					var total = deletedContacts.Count;

					return new DeletedContactsResponseMessage
					{
						Data = deletedContacts,
						RetrievedContacts = total,
						TotalContacts = (long) result?.Item2,
						SuccessStatus = true
					};
				}
				else
				{
					Logger.Error("Contacts API Error :: Authentication failed.");
					return new DeletedContactsResponseMessage
					{
						Message = "Contacts API Error :: Authentication failed.",
						SuccessStatus = false
					};
				}
			}
			catch (Exception ex)
			{
				Logger.Error($"Contacts API Error :: {ex.Message}");
				return new DeletedContactsResponseMessage
				{
					Message = $"Contacts API Error :: {ex.Message}",
					SuccessStatus = false
				};
			}
		}

		#endregion GetDeletedContacts API calls
	}
}
