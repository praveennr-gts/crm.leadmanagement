using Gabriels.CRM.DataAccessLayer.Entities.SupportService;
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

		Task<IEnumerable<TicketInfo>> GetTicketsAsync(int idAppUser, int start, int count, string type, string sortColumn, string sortMode, string searchKey);



		Task<IEnumerable<object>> GetTicketByIdAsync(int idAppUser, int idTicket);

		/// <summary> DONE
		/// 
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="searchKey"></param>
		/// <returns></returns>
		Task<IEnumerable<SearchTicketDataInfo>> SearchTicketAsync(int idAppUser, string searchKey);

		Task<int> CreateTicketAsync(int idAppUser, int idProductType, int idTicketType, string title, string comment, string attachedName, string attachedUrl);

		Task<int> AddTicketCommentAsync(int idAppUser, int idTicket, string comment, string attachedName, string attachedUrl);

		Task<int> UpdateTicketAsync(int idAppUser, int idTicket, int idProductType, int idTicketType, string title, decimal amount, int gtsAssignee, bool isCompleted);

		Task<int> ConfirmServiceAsync(int idAppUser, int idTicket, bool isConfirm);
		
		Task<IEnumerable<object>> GetSupportMembersAsync(int idAppUser);

		/// <summary> DONE
		/// 
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="searchKey"></param>
		/// <returns></returns>
		Task<IEnumerable<LoginTokenDataInfo>> GetLoginTokensAsync(int idAppUser, string searchKey);
	}
}
