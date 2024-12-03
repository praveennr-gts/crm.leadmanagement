using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.SupportService;
using Gabriels.CRM.DataAccessLayer.Entities.SupportService.TicketDataInfo;
using Gabriels.CRM.DataAccessLayer.Entities.SupportService.TicketTypes;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.SupportService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.SupportService
{
	public class SupportServiceDAL : BaseDataAccessLayer, ISupportServiceDAL
	{
		public SupportServiceDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider) : base(sqlConfigurationProvider,
			queryStatsMessageProvider)
		{
		}

		public SupportServiceDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider) : base(sqlConfigurationProvider,
			queryStatsMessageProvider, elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
		}

		public async Task<TicketsConfigurationInfo> GetTicketsManagerAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<TicketsConfigurationInfo>(
				"usp_Configuration_SupportService_GetTicketsManager", new
				{
					IdAppUser = idAppUser
				});

		public async Task<IEnumerable<ProductTypeInfo>> GetProductTypesAsync(int idAppUser)
			=> await QueryAsync<ProductTypeInfo>("usp_Configuration_SupportService_GetProductTypes", new
			{
				IdAppUser = idAppUser
			});

		public async Task<IEnumerable<TicketTypeInfo>> GetTicketTypesAsync(int idAppUser)
			=> await QueryAsync<TicketTypeInfo>("usp_Configuration_SupportService_GetTicketTypes", new
			{
				IdAppUser = idAppUser
			});

		public async Task<IEnumerable<TicketStatusTypeInfo>> GetTicketStatusTypesAsync(int idAppUser)
			=> await QueryAsync<TicketStatusTypeInfo>("usp_Configuration_SupportService_GetTicketStatusTypes", new
			{
				IdAppUser = idAppUser
			});

		public async Task<IEnumerable<TicketCostTypeInfo>> GetTicketCostTypesAsync(int idAppUser)
			=> await QueryAsync<TicketCostTypeInfo>("usp_Configuration_SupportService_GetTicketCostTypes", new
			{
				IdAppUser = idAppUser
			});

		/// <summary>
		/// SP calling example:
		/// * EXEC usp_Configuration_SupportService_SaveTicketsManager
		/// * @IdAppUser = 10535,
		/// * @PerPage=20,
		/// * @SortColumn='DateCreated',
		/// * @SortMode='ASC'
		/// </summary>
		/// <param name="ticketConfigurationInfo"></param>
		/// <returns></returns>
		public async Task<int> SetTicketsManagerAsync(TicketsConfigurationInfo ticketConfigurationInfo)
			=> await ExecuteAsync("usp_Configuration_SupportService_SaveTicketsManager", new
			{
				ticketConfigurationInfo.IdAppUser,
				ticketConfigurationInfo.PerPage,
				ticketConfigurationInfo.SortColumn,
				ticketConfigurationInfo.SortMode
			});

		/// <summary>
		/// SP calling example:
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="start"></param>
		/// <param name="count"></param>
		/// <param name="type"></param>
		/// <param name="sortColumn"></param>
		/// <param name="sortMode"></param>
		/// <param name="searchKey"></param>
		/// <param name="ticketStatusType"></param>
		/// <param name="gtsAssignee"></param>
		/// <returns></returns>
		public async Task<Tuple<IEnumerable<TicketInfo>, int>> GetTicketsAsync(int idAppUser, int start, int count,
			string type, string sortColumn, string sortMode, string searchKey, string ticketStatusType, int? gtsAssignee)
		{
			var resultSets = await QueryMultipleAsync<TicketInfo, int>("usp_CRM_SupportService_GetTickets", new
			{
				IdAppUser = idAppUser,
				Start = start,
				Count = count,
				Type = type,
				SortColumn = sortColumn,
				SortMode = sortMode,
				SearchKey = searchKey,
				TicketStatusType = ticketStatusType,
				GTSAssignee = gtsAssignee
			});

			return new Tuple<IEnumerable<TicketInfo>, int>(resultSets.Item1, resultSets.Item2.FirstOrDefault());
		}

		/// <summary>
		/// SP calling example:
		/// * EXEC usp_CRM_SupportService_GetTicketById
		/// * @IdAppUser = 10537,
		/// * @IdTicket = 2
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="idTicket"></param>
		/// <returns></returns>
		public async Task<Tuple<IEnumerable<TicketInfo>, IEnumerable<InvolvedUserInfo>, IEnumerable<CommentInfo>>>
			GetTicketByIdAsync(int idAppUser, int idTicket)
			=> await QueryMultipleAsync<TicketInfo, InvolvedUserInfo, CommentInfo>(
				"usp_CRM_SupportService_GetTicketById", new
				{
					IdAppUser = idAppUser,
					IdTicket = idTicket
				});


		/// <summary>
		/// SP calling example:
		/// * EXEC usp_CRM_SupportService_SearchTicket
		/// * @IdAppUser=10538,
		/// * @SearchKey='t' 
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="searchKey"></param>
		/// <returns></returns>
		public async Task<IEnumerable<SearchTicketDataInfo>> SearchTicketAsync(int idAppUser, string searchKey)
			=> await QueryAsync<SearchTicketDataInfo>("usp_CRM_SupportService_SearchTicket", new
			{
				IdAppUser = idAppUser,
				SearchKey = searchKey
			});

		/// <summary>
		/// SP calling example:
		/// * EXEC usp_CRM_SupportService_GetLoginTokens
		/// * @IdAppUser = 10538,
		/// * @SearchKey = 't'
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="searchKey"></param>
		/// <returns></returns>
		public async Task<IEnumerable<LoginTokenDataInfo>> GetLoginTokensAsync(int idAppUser, string searchKey)
			=> await QueryAsync<LoginTokenDataInfo>("usp_CRM_SupportService_GetLoginTokens", new
			{
				IdAppUser = idAppUser,
				SearchKey = searchKey
			});


		/// <summary>
		/// SP calling example:
		/// * EXEC usp_CRM_SupportService_CreateTicket
		/// * @IdAppUser = '10537',
		/// * @IdProductType = 1,
		/// * @IdTicketType = 1,
		/// * @Title = 'create ticket',
		/// * @Comment = 'Create Ticket Example',
		/// * @AttachedName = 'create-ticket',
		/// * @AttachedUrl = 'https://www.gabriels.net/' 
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="idProductType"></param>
		/// <param name="idTicketType"></param>
		/// <param name="title"></param>
		/// <param name="comment"></param>
		/// <param name="attachedName"></param>
		/// <param name="attachedUrl"></param>
		/// <returns></returns>
		public async Task<int> CreateTicketAsync(int idAppUser, int idProductType, int idTicketType, int? idSSLTicketStatusType, string title,
			string comment, string attachedName, string attachedUrl)
			=> await ExecuteAsync("usp_CRM_SupportService_CreateTicket", new
			{
				IdAppUser = idAppUser,
				IdProductType = idProductType,
				IdTicketType = idTicketType,
				IdSSLTicketStatusType = idSSLTicketStatusType,
				Title = title,
				Comment = comment,
				AttachedName = attachedName,
				AttachedUrl = attachedUrl
			});

		/// <summary>
		/// SP calling example:
		/// * EXEC usp_CRM_SupportService_UpdateTicket
		/// * @IdAppUser = 10538,
		/// * @IdTicket = 9,
		/// * @IdProductType = 1,
		/// * @IdTicketType = 1,
		/// * @Title = 'update ticket',
		/// * @Amount = 50.00,
		/// * @GTSAssignee = 8693,
		/// * @IsCompleted = 1
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="idTicket"></param>
		/// <param name="idProductType"></param>
		/// <param name="idTicketType"></param>
		/// <param name="idCostType"></param>
		/// <param name="title"></param>
		/// <param name="amount"></param>
		/// <param name="gtsAssignee"></param>
		/// <param name="isCompleted"></param>
		/// <returns></returns>
		public async Task<int> UpdateTicketAsync(int idAppUser, int idTicket, int idProductType, int idTicketType, int idCostType,
			string title, decimal amount, int gtsAssignee, bool isCompleted)
			=> await ExecuteAsync("usp_CRM_SupportService_UpdateTicket", new
			{
				IdAppUser = idAppUser,
				IdTicket = idTicket,
				IdProductType = idProductType,
				IdTicketType = idTicketType,
				IdCostType = idCostType,
				Title = title,
				Amount = amount,
				GTSAssignee = gtsAssignee,
				IsCompleted = isCompleted
			});

		/// <summary>
		/// SP calling example:
		/// * EXEC usp_CRM_SupportService_ConfirmService
		/// * @IdAppUser = 10537,
		/// * @IdTicket = 9,
		/// * @IsConfirm = 1
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="idTicket"></param>
		/// <param name="isConfirm"></param>
		/// <returns></returns>
		public async Task<int> ConfirmServiceAsync(int idAppUser, int idTicket, bool isConfirm)
			=> await ExecuteAsync("usp_CRM_SupportService_ConfirmService", new
			{
				IdAppUser = idAppUser,
				IdTicket = idTicket,
				IsConfirm = isConfirm
			});


		/// <summary>
		/// SP calling example:
		/// * EXEC [usp_CRM_SupportService_AddTicketComment]
		/// * @IdAppUser = 10538,
		/// * @IdTicket = 1,
		/// * @Comment = 'Test Reply',
		/// * @AttachedName = 'AttachName',
		/// * @AttachedUrl = 'https://www.google.co.in/'
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="idTicket"></param>
		/// <param name="comment"></param>
		/// <param name="attachedName"></param>
		/// <param name="attachedUrl"></param>
		/// <param name="idComment"></param>
		/// <returns></returns>
		public async Task<int> AddTicketCommentAsync(int idAppUser, int idTicket, string comment,
			string attachedName, string attachedUrl, int? idComment)
			=> await QueryFirstOrDefaultAsync<int>("usp_CRM_SupportService_AddTicketComment", new
			{
				IdAppUser = idAppUser,
				IdTicket = idTicket,
				Comment = comment,
				AttachedName = attachedName,
				AttachedUrl = attachedUrl,
				IdComment = idComment
			});

		/// <summary>
		/// SP calling example:
		/// * EXEC [usp_CRM_SupportService_DeleteTicketComment]
		/// * @IdAppUser = 10538,
		/// * @IdTicket = 1,
		/// * @IdComment = 223
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="idTicket"></param>
		/// <param name="idComment"></param>
		/// <returns></returns>
		public async Task<int> DeleteCommentAsync(int idAppUser, int idTicket, int idComment)
			=> await QueryFirstOrDefaultAsync<int>("usp_CRM_SupportService_DeleteTicketComment", new
			{
				IdAppUser = idAppUser,
				IdTicket = idTicket,
				IdComment = idComment
			});

		/// <summary>
		/// SP calling example:
		/// * EXEC [usp_CRM_SupportService_DeleteTicketCommentAttachment]
		/// * @IdAppUser = 10538,
		/// * @IdTicket = 1,
		/// * @IdComment = 223
		/// * @AttachedUrl = 'https://www.google.co.in/'
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <param name="idTicket"></param>
		/// <param name="idComment"></param>
		/// <param name="attachedUrl"></param>
		/// <returns></returns>
		public async Task<int> DeleteAttachmentAsync(int idAppUser, int idTicket, int idComment, string attachedUrl)
			=> await QueryFirstOrDefaultAsync<int>("usp_CRM_SupportService_DeleteTicketCommentAttachment", new
			{
				IdAppUser = idAppUser,
				IdTicket = idTicket,
				IdComment = idComment,
				AttachedUrl = attachedUrl
			});

		/// <summary>
		/// SP calling example:
		/// * EXEC usp_CRM_SupportService_GetSupportTeamMembers
		/// * @IdAppUser = 10537,
		/// </summary>
		/// <param name="idAppUser"></param>
		/// <returns></returns>
		public async Task<IEnumerable<SupportTeamMemberInfo>> GetSupportMembersAsync(int idAppUser)
			=> await QueryAsync<SupportTeamMemberInfo>("usp_CRM_SupportService_GetSupportTeamMembers ", new
			{
				IdAppUser = idAppUser,
			});


		public async Task<int> SaveRoundRobinUsersAsync(IEnumerable<RoundRobinUserInfo> roundRobinUsersInfo)
			=> await ExecuteAsync("usp_CRM_SupportService_SaveRoundRobinUsers", new
			{
				SupportserviceRoundRobinUsers = (roundRobinUsersInfo).AsTableValuedParameter(
					TVPType.RoundRobin, TVPColumnDefinition.RoundRobin)
			});

		public async Task<IEnumerable<RoundRobinUserInfo>> GetRoundRobinUsersAsync()
			=> await QueryAsync<RoundRobinUserInfo>("usp_CRM_SupportService_GetRoundRobinUsers");
	}
}
