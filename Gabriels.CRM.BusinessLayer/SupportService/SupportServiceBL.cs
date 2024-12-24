using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.SupportService;
using Gabriels.CRM.BusinessLayer.Entities.SupportService.TicketData;
using Gabriels.CRM.DataAccessLayer.Entities.SupportService;
using Gabriels.CRM.DataAccessLayer.Entities.SupportService.TicketTypes;
using Gabriels.CRM.DataAccessLayerContracts.SupportService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.SupportService
{
	public class SupportServiceBL : BaseBL, ISupportServiceBL
	{
		private readonly ISupportServiceDAL _supportServiceDAL;

		public SupportServiceBL(ISupportServiceDAL supportServiceDAL)
		{
			_supportServiceDAL = supportServiceDAL;
		}

		private static Dictionary<string, string> MapTypeInfoToDictionary(IEnumerable<TypeInfo> typeInfos)
		{
			var infos = typeInfos?.ToList();
			if (infos?.Any() != true)
			{
				return new Dictionary<string, string>();
			}

			var types = new Dictionary<string, string>();
			foreach (var type in infos)
			{
				if (!types.ContainsKey(type.Id))
				{
					types.Add(type.Id, type.Value);
				}
			}

			return types;
		}

		public async Task<TicketsConfiguration> GetTicketsConfigurationAsync(int idAppUser)
		{
			var ticketConfiguration = Mapper.Map<TicketsConfiguration>(
				await _supportServiceDAL.GetTicketsManagerAsync(idAppUser));

			var typeInfos = Mapper.Map<IEnumerable<TypeInfo>>(
				(await _supportServiceDAL.GetProductTypesAsync(idAppUser)).ToList());
			ticketConfiguration.ProductTypes = MapTypeInfoToDictionary(typeInfos);

			typeInfos = Mapper.Map<IEnumerable<TypeInfo>>(
				(await _supportServiceDAL.GetTicketTypesAsync(idAppUser)).ToList());
			ticketConfiguration.TicketTypes = MapTypeInfoToDictionary(typeInfos);

			typeInfos = Mapper.Map<IEnumerable<TypeInfo>>(
				(await _supportServiceDAL.GetTicketStatusTypesAsync(idAppUser)).ToList());
			ticketConfiguration.StatusTypes = MapTypeInfoToDictionary(typeInfos);

			typeInfos = Mapper.Map<IEnumerable<TypeInfo>>(
				(await _supportServiceDAL.GetTicketCostTypesAsync(idAppUser)).ToList());
			ticketConfiguration.CostTypes = MapTypeInfoToDictionary(typeInfos);

			return ticketConfiguration;
		}

		public async Task<bool> SetTicketsConfigurationAsync(TicketsConfiguration ticketConfiguration)
		{
			var ticketConfigurationInfo = Mapper.Map<TicketsConfigurationInfo>(ticketConfiguration);
			return await _supportServiceDAL.SetTicketsManagerAsync(ticketConfigurationInfo) > 0;
		}

		public async Task<Tuple<IEnumerable<Ticket>, int>> GetTicketsAsync(int idAppUser, int start, int count,
			string type, string sortColumn, string sortMode, string searchKey, string ticketStatusType,
			int? gtsAssignee)
		{
			var resultSet = await _supportServiceDAL.GetTicketsAsync(idAppUser, start, count, type, sortColumn,
				sortMode, searchKey, ticketStatusType, gtsAssignee);

			return new Tuple<IEnumerable<Ticket>, int>(Mapper.Map<IEnumerable<Ticket>>(resultSet.Item1),
				resultSet.Item2);
		}

		public async Task<Tuple<IEnumerable<Ticket>, IEnumerable<InvolvedUser>, IEnumerable<Comment>>>
			GetTicketByIdAsync(int idAppUser, int idTicket)
		{
			var result = await _supportServiceDAL.GetTicketByIdAsync(idAppUser, idTicket);
			return Mapper.Map<Tuple<IEnumerable<Ticket>, IEnumerable<InvolvedUser>, IEnumerable<Comment>>>(result);
		}


		public async Task<IEnumerable<SearchTicketData>> SearchTicketAsync(int idAppUser, string searchKey)
		{
			var result = await _supportServiceDAL.SearchTicketAsync(idAppUser, searchKey);
			return Mapper.Map<IEnumerable<SearchTicketData>>(result);
		}

		public async Task<IEnumerable<LoginTokenData>> GetLoginTokensAsync(int idAppUser, string searchKey)
		{
			var result = await _supportServiceDAL.GetLoginTokensAsync(idAppUser, searchKey);
			return Mapper.Map<IEnumerable<LoginTokenData>>(result);
		}


		public async Task<Tuple<IEnumerable<Ticket>, IEnumerable<InvolvedUser>, IEnumerable<Comment>>>
			CreateTicketAsync(int idAppUser, int idProductType, int idTicketType, int? idSSLTicketStatusType, string title,
				string comment, string attachedName, string attachedUrl)
		{
			var idTicket = await _supportServiceDAL.CreateTicketAsync(idAppUser, idProductType, idTicketType, idSSLTicketStatusType, title,
				comment, attachedName, attachedUrl);
			return idTicket == -1 ? null : await GetTicketByIdAsync(idAppUser, idTicket);
		}

		public async Task<Tuple<IEnumerable<Ticket>, IEnumerable<InvolvedUser>, IEnumerable<Comment>>>
			UpdateTicketAsync(int idAppUser, int idTicket, int idProductType, int idTicketType, int idCostType,
				string title, decimal amount, int idAssignee, bool isCompleted)
		{
			var resultedIdTicket = await _supportServiceDAL.UpdateTicketAsync(idAppUser, idTicket, idProductType,
				idTicketType, idCostType, title, amount, idAssignee, isCompleted);
			return idTicket == -1 ? null : await GetTicketByIdAsync(idAppUser, resultedIdTicket);
		}

		public async Task<bool> ConfirmServiceAsync(int idAppUser, int idTicket, bool isConfirm)
			=> await _supportServiceDAL.ConfirmServiceAsync(idAppUser, idTicket, isConfirm) > 0;


		public async Task<int> AddTicketCommentAsync(int idAppUser, int idTicket, string comment,
			string attachedName, string attachedUrl, int? idComment)
			=> await _supportServiceDAL.AddTicketCommentAsync(idAppUser, idTicket, comment,
				attachedName, attachedUrl, idComment);

		public async Task<int> DeleteCommentAsync(int idAppUser, int idTicket, int idComment)
			=> await _supportServiceDAL.DeleteCommentAsync(idAppUser, idTicket, idComment);

		public async Task<int> DeleteAttachmentAsync(int idAppUser, int idTicket, int idComment, string attachedUrl)
			=> await _supportServiceDAL.DeleteAttachmentAsync(idAppUser, idTicket, idComment, attachedUrl);

		public async Task<IEnumerable<SupportTeamMember>> GetSupportMembersAsync(int idAppUser)
		{
			var result = await _supportServiceDAL.GetSupportMembersAsync(idAppUser);
			return Mapper.Map<IEnumerable<SupportTeamMember>>(result);
		}

		
		public async Task<bool> SaveRoundRobinUsersAsync(List<RoundRobinUser> roundRobinUsers)
		{
			var roundRobinUsersInfo = Mapper.Map<IEnumerable<RoundRobinUserInfo>>(roundRobinUsers);
			return (await _supportServiceDAL.SaveRoundRobinUsersAsync(roundRobinUsersInfo)) > 0;
		}

		public async Task<IEnumerable<RoundRobinUser>> GetRoundRobinUsersAsync()
		{
			var result = await _supportServiceDAL.GetRoundRobinUsersAsync();
			return Mapper.Map<IEnumerable<RoundRobinUser>>(result);
		}
	}
}
