using Gabriels.CRM.ApplicationService.Controllers.FilterAttributes;
using Gabriels.CRM.ApplicationService.Models;
using Gabriels.CRM.ApplicationService.Utilities;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.Common.ContextDataProvider;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace Gabriels.CRM.ApplicationService.Controllers
{
	[Throttle(Name = "ContactsAPI-DeletedContacts", Seconds = 2)]
	public class DeletedContactsController : ApiController
	{
		private const int PageStart = 0;
		private const int PageSize = 100;
		private static readonly ILog Logger = LogManager.GetLogger("ApplicationServiceExceptionLogger");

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
		public DeletedContactsController(IContactsBL contactsBL, IAccountBL accountBL,
			IDynamicDataProviderFactory dynamicDataProviderFactory)
		{
			_contactsBL = contactsBL;
			_accountBL = accountBL;
			_dynamicDataProviderFactory = dynamicDataProviderFactory;
		}

		#region GetDeletedContacts API calls
		
		/// <summary>
		/// Get deleted contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="startDate"></param>
		/// <returns></returns>
		public async Task<ProcessResultDeletedContacts> Get(string externalAuthenticationToken, DateTime startDate)
			=> await Get(externalAuthenticationToken, "", startDate, DateTime.Now, PageStart, PageSize);

		/// <summary>
		/// Get deleted contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <returns></returns>
		public async Task<ProcessResultDeletedContacts> Get(string externalAuthenticationToken, string agentEmail,
			DateTime startDate)
			=> await Get(externalAuthenticationToken, agentEmail, startDate, DateTime.Now, PageStart, PageSize);

		/// <summary>
		/// Get deleted contacts for a time frame, starting with the mentioned DateTime variable.
		/// If agent's email is preset, the contacts will be limited to that agent.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <param name="endDate"></param>
		/// <returns></returns>
		public async Task<ProcessResultDeletedContacts> Get(string externalAuthenticationToken, string agentEmail,
			DateTime startDate, DateTime endDate)
			=> await Get(externalAuthenticationToken, agentEmail, startDate, endDate, PageStart, PageSize);

		/// <summary>
		/// Get deleted contacts for a time frame, starting with the mentioned DateTime variable.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="startDate"></param>
		/// <param name="pageStart"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		public async Task<ProcessResultDeletedContacts> Get(string externalAuthenticationToken, DateTime startDate,
			int pageStart, int pageSize)
			=> await Get(externalAuthenticationToken, "", startDate, DateTime.Now, pageStart, pageSize);

		/// <summary>
		/// Get deleted contacts for a time frame, starting with the mentioned DateTime variable.
		/// If agent's email is preset, the contacts will be limited to that agent.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <param name="pageStart"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		public async Task<ProcessResultDeletedContacts> Get(string externalAuthenticationToken, string agentEmail,
			DateTime startDate, int pageStart, int pageSize)
			=> await Get(externalAuthenticationToken, agentEmail, startDate, DateTime.Now, pageStart, pageSize);

		/// <summary>
		/// Get deleted contacts for a time frame, starting with the mentioned DateTime variable.
		/// If agent's email is preset, the contacts will be limited to that agent.
		/// </summary>
		/// <param name="externalAuthenticationToken"></param>
		/// <param name="agentEmail"></param>
		/// <param name="startDate"></param>
		/// <param name="endDate"></param>
		/// <param name="pageStart"></param>
		/// <param name="pageSize"></param>
		/// <returns></returns>
		public async Task<ProcessResultDeletedContacts> Get(string externalAuthenticationToken, string agentEmail,
			DateTime startDate, DateTime endDate, int pageStart, int pageSize)
		{
			Logger.Info("Contacts API :: GetPaginatedDeletedContacts :: Parameters" + Environment.NewLine +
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
					var result = (await _contactsBL.GetDeletedContactsAsync(applicationUser.CurrentContext
						             .IdAppUserContext, agentEmail, startDate, endDate, pageStart, pageSize))
					             ?.ToList() ?? new List<int>();

					return new ProcessResultDeletedContacts
					{
						Data = result,
						Total = result.Count,
						SuccessStatus = true
					};
				}
				else
				{
					Logger.Error("Contacts API Error :: Authentication failed.");
					return new ProcessResultDeletedContacts
					{
						Message = "Contacts API Error :: Authentication failed.",
						SuccessStatus = false
					};
				}
			}
			catch (Exception ex)
			{
				Logger.Error($"Contacts API Error :: {ex.Message}");
				return new ProcessResultDeletedContacts
				{
					Message = $"Contacts API Error :: {ex.Message}",
					SuccessStatus = false
				};
			}
		}

		#endregion GetDeletedContacts API calls
	}
}
