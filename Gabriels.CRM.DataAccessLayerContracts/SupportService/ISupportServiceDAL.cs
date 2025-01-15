using Gabriels.CRM.DataAccessLayer.Entities.SupportService;
using Gabriels.CRM.DataAccessLayer.Entities.SupportService.TicketDataInfo;
using Gabriels.CRM.DataAccessLayer.Entities.SupportService.TicketTypes;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.SupportService
{
	public interface ISupportServiceDAL
	{
		Task<TicketsConfigurationInfo> GetTicketsManagerAsync(int idAppUser);

		Task<IEnumerable<ProductTypeInfo>> GetProductTypesAsync(int idAppUser);

		Task<IEnumerable<TicketTypeInfo>> GetTicketTypesAsync(int idAppUser);

		Task<IEnumerable<TicketStatusTypeInfo>> GetTicketStatusTypesAsync(int idAppUser);

		Task<IEnumerable<TicketCostTypeInfo>> GetTicketCostTypesAsync(int idAppUser);

		Task<int> SetTicketsManagerAsync(TicketsConfigurationInfo result);

		Task<Tuple<IEnumerable<TicketInfo>, int>> GetTicketsAsync(int idAppUser, int start, int count, string type,
			string sortColumn, string sortMode, string searchKey, string ticketStatusType, int? gtsAssignee);
		
		Task<Tuple<IEnumerable<TicketInfo>, IEnumerable<InvolvedUserInfo>, IEnumerable<CommentInfo>>>
			GetTicketByIdAsync(int idAppUser, int idTicket);

		
		Task<IEnumerable<SearchTicketDataInfo>> SearchTicketAsync(int idAppUser, string searchKey);
		
		Task<IEnumerable<LoginTokenDataInfo>> GetLoginTokensAsync(int idAppUser, string searchKey);


		Task<int> CreateTicketAsync(int idAppUser, int idProductType, int idTicketType, int? idSSLTicketStatusType, string title,
			string comment, string attachedName, string attachedUrl);

		Task<int> UpdateTicketAsync(int idAppUser, int idTicket, int idProductType, int idTicketType, int idCostType,
			string title, decimal amount, int gtsAssignee, bool isCompleted);

		Task<int> ConfirmServiceAsync(int idAppUser, int idTicket, bool isConfirm);


		Task<int> AddTicketCommentAsync(int idAppUser, int idTicket, string comment,
			string attachedName, string attachedUrl, int? idComment);

		Task<int> DeleteCommentAsync(int idAppUser, int idTicket, int idComment);

		Task<int> DeleteAttachmentAsync(int idAppUser, int idTicket, int idComment, string attachedUrl);

		Task<IEnumerable<SupportTeamMemberInfo>> GetSupportMembersAsync(int idAppUser);


		Task<int> SaveRoundRobinUsersAsync(IEnumerable<RoundRobinUserInfo> roundRobinUsersInfo);

		Task<IEnumerable<RoundRobinUserInfo>> GetRoundRobinUsersAsync();
	}
}
