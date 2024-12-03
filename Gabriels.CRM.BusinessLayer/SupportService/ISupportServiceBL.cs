using Gabriels.CRM.BusinessLayer.Entities.SupportService;
using Gabriels.CRM.BusinessLayer.Entities.SupportService.TicketData;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.SupportService
{
	public interface ISupportServiceBL
	{
		Task<TicketsConfiguration> GetTicketsConfigurationAsync(int idAppUser);

		Task<bool> SetTicketsConfigurationAsync(TicketsConfiguration ticketConfiguration);

		Task<Tuple<IEnumerable<Ticket>, int>> GetTicketsAsync(int idAppUser, int start, int count, string type,
			string sortColumn, string sortMode, string searchKey, string ticketStatusType, int? gtsAssignee);

		Task<Tuple<IEnumerable<Ticket>, IEnumerable<InvolvedUser>, IEnumerable<Comment>>> GetTicketByIdAsync(
			int idAppUser, int idTicket);


		Task<IEnumerable<SearchTicketData>> SearchTicketAsync(int idAppUser, string searchKey);

		Task<IEnumerable<LoginTokenData>> GetLoginTokensAsync(int idAppUser, string searchKey);


		Task<Tuple<IEnumerable<Ticket>, IEnumerable<InvolvedUser>, IEnumerable<Comment>>> CreateTicketAsync(
			int idAppUser, int idProductType, int idTicketType, int? idSSLTicketStatusType, string title,
			string comment, string attachedName, string attachedUrl);

		Task<Tuple<IEnumerable<Ticket>, IEnumerable<InvolvedUser>, IEnumerable<Comment>>> UpdateTicketAsync(
			int idAppUser, int idTicket, int idProductType, int idTicketType, int idCostType, string title,
			decimal amount, int idAssignee, bool isCompleted);

		Task<bool> ConfirmServiceAsync(int idAppUser, int idTicket, bool isConfirm);


		Task<int> AddTicketCommentAsync(int idAppUser, int idTicket, string comment, string attachedName,
			string attachedUrl, int? idComment);

		Task<int> DeleteCommentAsync(int idAppUser, int idTicket, int idComment);

		Task<int> DeleteAttachmentAsync(int idAppUser, int idTicket, int idComment, string attachedUrl);

		Task<IEnumerable<SupportTeamMember>> GetSupportMembersAsync(int idAppUser);

		
		Task<bool> SaveRoundRobinUsersAsync(List<RoundRobinUser> roundRobinUsers);

		Task<IEnumerable<RoundRobinUser>> GetRoundRobinUsersAsync();
	}
}
