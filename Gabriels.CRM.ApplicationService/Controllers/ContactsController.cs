using AutoMapper;
using Gabriels.CRM.ApplicationService.Models;
using Gabriels.CRM.BusinessLayer.Agents;
using Gabriels.CRM.BusinessLayer.Entities.Agents;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.Common.Enums;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using Gabriels.CRM.ApplicationService.Models.ContactsApi;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.ApplicationService.Controllers
{
	public class ContactsController : ApiController
	{
		private static readonly ILog Logger = LogManager.GetLogger("ApplicationServiceExceptionLogger");

		private readonly IMapper _mapper;
		private readonly IContactsBL _contactsBL;
		private readonly IAgentsBL _agentsBL;
		private readonly IAccountBL _accountBL;

		/// <summary>
		/// Contacts API controller's constructor.
		/// where we inject the necessary dlls
		/// </summary>
		/// <param name="contactsBL"></param>
		/// <param name="agentsBL"></param>
		/// <param name="accountBL"></param>
		public ContactsController(IContactsBL contactsBL, IAgentsBL agentsBL,IAccountBL accountBL)
		{
			_contactsBL = contactsBL;
			_agentsBL = agentsBL;
			_accountBL = accountBL;

			var contactProfile = new Models.ContactsApi.ContactsMapperProfile();
			var mapperConfiguration = new MapperConfiguration(cfg =>
			{
				cfg.AddProfile(contactProfile);
				cfg.ValidateInlineMaps = false;
			});

			_mapper = mapperConfiguration.CreateMapper();
		}

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// If agent's email is preset, the contacts will be limited to that agent.
		/// </summary>
		/// <param name="authenticationToken"></param>
		/// <param name="startTimeFrame"></param>
		/// <param name="agentEmail"></param>
		/// <returns></returns>
		public async Task<ProcessResult> Get(string authenticationToken, DateTime startTimeFrame,
			string agentEmail = "") => await Get(authenticationToken, startTimeFrame, null, agentEmail);

		/// <summary>
		/// Get contacts for a time frame, starting with the mentioned DateTime variable.
		/// If agent's email is preset, the contacts will be limited to that agent.
		/// </summary>
		/// <param name="authenticationToken"></param>
		/// <param name="startTimeFrame"></param>
		/// <param name="endTimeFrame"></param>
		/// <param name="agentEmail"></param>
		/// <returns></returns>
		public async Task<ProcessResult> Get(string authenticationToken, DateTime startTimeFrame,
			DateTime? endTimeFrame, string agentEmail = "")
		{
			try
			{
				var isAuthenticated = await AuthenticateApiUserByToken(authenticationToken);
			}
			catch (Exception ex)
			{
				//
				return new ProcessResult
				{
					Message = $"Contacts API Error :: {ex.Message}",
					Success = false
				};
			}

			return new ProcessResult
			{
				Message = "Error.",
				Success = false
			};
		}

		private async Task<bool> AuthenticateApiUserByToken(string authenticationToken)
		{
			//if (string.IsNullOrEmpty(authenticationToken))
			//{
			//	return new ProcessResult
			//	{
			//		Message = "Missing authentication token parameter.",
			//		Success = false
			//	};
			//}

			//try authentication and set of appusercontext
			ApplicationUser appUser = await _accountBL.GetApplicationUserInfoByExternalTokenAsync(authenticationToken);

			// Initialize base or cache and read it from the cache
			// 

			//check if there are any new contacts

			//return list of contacts
			//try
			//{
			//	if (idContact.Contains("-pocket") || searchType == (int)SearchType.Pocketcontacts)
			//	{
			//		int id;
			//		if (idAppUserContext <= 0 || !int.TryParse(idContact.Replace("-pocket", ""), out id))
			//		{
			//			return new ProcessResult
			//			{
			//				Message = "Invalid parameter(s).",
			//				Success = false
			//			};
			//		}

			//		var pocketcontact = await _contactsBL.GetPocketcontactByIdAsync(id, idAppUserContext);
			//		return new ProcessResult
			//		{
			//			Data = new[] { _mapper.Map<Contact>(pocketcontact) },
			//			Message = "Invalid parameter(s).",
			//			Success = false
			//		};
			//	}

			//	var elasticSearchType = SetElasticSearchType((SearchType)searchType);
			//	var fields = SetFields(recordAttributes);

			//	var contactIds = idContact.Split('|');
			//	if (elasticSearchType == ElasticSearchType.Offlinecontacts)
			//	{
			//		contactIds = contactIds.Select(id => id.Replace("-offline", "")).ToArray();
			//	}

			//	var contactsES = await _contactsBL.GetRecordsByIdsAsync(
			//		accountHierarchy, contactIds, fields, elasticSearchType);
			//	if (contactsES == null || contactsES.Item2 <= 0)
			//	{
			//		return new ProcessResult
			//		{
			//			Message = "No contacts found.",
			//			Success = false
			//		};
			//	}

			//	var contacts = await ProcessEScontacts(contactsES.Item1, elasticSearchType, accountHierarchy);
			//	return new ProcessResult
			//	{
			//		Data = contacts.OrderBy(l => l.Idcontact).ToList(),
			//		Message = contactsES.Item2.ToString(),
			//		Success = true
			//	};
			//}
			//catch (Exception ex)
			//{
			//	Logger.Error("Execute error", ex);
			//	return new ProcessResult
			//	{
			//		Message = "Error.",
			//		Success = false
			//	};
			//}
			return false;
		}

		public async Task<ProcessResult> GetWithScrolling(string authenticationToken, DateTime startTimeFrame,
			DateTime? endTimeFrame, string agentEmail = "")
		{
			return null;
		}

		public async Task<ProcessResult> GetDeleted(string authenticationToken, DateTime startTimeFrame,
			string agentEmail = "") => await GetDeleted(authenticationToken, startTimeFrame, null, agentEmail);

		public async Task<ProcessResult> GetDeleted(string authenticationToken, DateTime startTimeFrame,
			DateTime? endTimeFrame, string agentEmail = "")
		{
			return null;
		}
	}
}
