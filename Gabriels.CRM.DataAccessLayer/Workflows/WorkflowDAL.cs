using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Sharing;
using Gabriels.CRM.DataAccessLayer.Entities.Workflows;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Sharing;
using Gabriels.CRM.DataAccessLayerContracts.Workflows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Workflows
{
	class WorkflowDAL : BaseDataAccessLayer, IWorkflowDAL
	{
		private readonly ISharingDAL _sharingDAL;
		public WorkflowDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider, ISharingDAL sharingDAL)
				: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
			_sharingDAL = sharingDAL;
		}

		public async Task<int> CreateWorkflowAsync(int idAppUserContext, string name, string description, int? idWorkflowCopySource, int status, int idCampaignType = 50, string fixedDate = "N")
		{
			return await QueryFirstOrDefaultAsync<int>("usp_CRM_CreateDripMarketingWorkflow", new
			{ 
				IdAppUserContext = idAppUserContext,
				Name = name,
				Description = description,
				IdDripMarketingWorkflowCopySource = idWorkflowCopySource,
				IdCampaignType = idCampaignType,
				FixedDate = fixedDate,
				Status = status
			});
		}
		public async Task<int> CreateWorkflowTaskAsync(int idAppUserContext, int idWorkflow, int taskType, int? delayUnit, int? delayValue, DateTime? scheduledDate, string description, string emailSubject, string emailBody, string calendarEventTitle, string calendarEventDescription)
		{
			return await QueryFirstOrDefaultAsync<int>("usp_CRM_CreateDripMarketingWorkflowTask", new
			{
				IdAppUserContext = idAppUserContext,
				IdDripMarketingWorkflow = idWorkflow,
				TaskType = taskType,
				DelayUnit = delayUnit,
				DelayValue = delayValue,
				ScheduledDate = scheduledDate,
				Description = description,
				Email_Subject = emailSubject,
				Email_Body = emailBody,
				CalendarEvent_Title = calendarEventTitle,
				CalendarEvent_Description = calendarEventDescription
			});
		}

		public async Task<WorkflowInfo> GetWorkflowByIdAsync(int idAppUserContext, int idWorkflow)
		{
			return await QueryFirstOrDefaultAsync<WorkflowInfo>("usp_CRM_GetDripMarketingWorkflowById", new
			{ 
				IdAppUserContext = idAppUserContext,
				IdDripMarketingWorkflow = idWorkflow
			});			
		}

		public async Task<IEnumerable<WorkflowInfo>> GetWorkflowsAsync(int idAppUserContext, int idCampaignType)
		{
			return await QueryAsync<WorkflowInfo>("usp_CRM_GetDripMarketingWorkflow", new
			{
				IdAppUserContext = idAppUserContext,
				IdCampaignType = idCampaignType
			});
		}

		public async Task<int> SaveWorkflowShareOptionAsync(int idAppUserContext, int idWorkflow, bool isShared, IEnumerable<IntValueInfo> sharedIdAppUsers, IEnumerable<SharingRuleInfo> sharingRules)
		{
			return await ExecuteAsync("usp_CRM_SaveWorkflowShareOption", new
			{
				IdAppUserContext = idAppUserContext,
				IdWorkflow = idWorkflow,
				IsShared = isShared ? 1 : 0,
				IdAppUsers = sharedIdAppUsers.AsTableValuedParameter(TVPType.Int, TVPColumnDefinition.IntType),
				WorkflowShare = sharingRules.AsTableValuedParameter(TVPType.SharingRules, TVPColumnDefinition.SharingRules)
			});
		}

		public async Task<ShareOptionInfo> GetWorkflowShareOptionAsync(int idAppUserContext, int idWorkflow)
		{
			return await _sharingDAL.GetShareOptionResultAsync("usp_CRM_GetWorkflowShareOption", new { IdAppUserContext = idAppUserContext, IdWorkflow = idWorkflow });
		}

		public async Task<IEnumerable<SharingRuleInfo>> GetWorkflowSharingRulesAsync(int idAppUserContext, int idWorkflow)
		{
			return await QueryAsync<SharingRuleInfo>("usp_CRM_GetWorkflowShare",new { IdAppUserContext = idAppUserContext, IdWorkflow = idWorkflow });
		}

		public async Task<IEnumerable<WorkflowTaskInfo>> GetWorkflowTasksAsync(int idWorkflow)
		{
			return await QueryAsync<WorkflowTaskInfo>("usp_CRM_GetDripMarketingWorkflowTasks", new
			{
				IdDripMarketingWorkflow = idWorkflow
			});
		}

		public async Task<bool> RemoveWorkflowAsync(int idAppUserContext, int idWorkflow)
		{
			var result = await ExecuteAsync("usp_CRM_DeleteDripMarketingWorkflow", new
			{
				IdAppUserContext = idAppUserContext,
				IdDripMarketingWorkflow = idWorkflow
			});
			return result > 0;
		}

		public async Task<bool> RemoveWorkflowTaskAsync(int idAppUserContext, int idWorkflowTask, int idWorkflow)
		{
			var result = await ExecuteAsync("usp_CRM_DeleteDripMarketingWorkflowTask", new
			{
				IdAppUserContext = idAppUserContext,
				IdDripMarketingWorkflowTask = idWorkflowTask,
				IdDripMarketingWorkflow = idWorkflow				
			});

			return result > 0;
		}

		public async Task<bool> UpdateWorkflowAsync(int idAppUserContext, int idWorkflow, string name, string description, int status, string fixedDate = "N")
		{
			var result =  await ExecuteAsync("usp_CRM_UpdateDripMarketingWorkflow", new
			{
				IdAppUserContext = idAppUserContext,
				IdDripMarketingWorkflow = idWorkflow,
				Name = name,
				Description = description,
				FixedDate = fixedDate,
				Status = status
			});

			return result > 0;			
		}

		public async Task<bool> UpdateWorkflowTaskAsync(int idAppUserContext, int idWorkflow, int idWorkflowTask, int taskType, int? delayUnit, int? delayValue, DateTime? scheduledDate, string description, string emailSubject, string emailBody, string calendarEventTitle, string calendarEventDescription)
		{
			var result = await ExecuteAsync("usp_CRM_CreateDripMarketingWorkflowTask", new
			{
				IdAppUserContext = idAppUserContext,
				IdDripMarketingWorkflow = idWorkflow,
				IdDripMarketingWorkflowTask = idWorkflowTask,
				TaskType = taskType,
				DelayUnit = delayUnit,
				DelayValue = delayValue,
				ScheduledDate = scheduledDate,
				Description = description,
				Email_Subject = emailSubject,
				Email_Body = emailBody,
				CalendarEvent_Title = calendarEventTitle,
				CalendarEvent_Description = calendarEventDescription
			});
			return result > 0;
		}
	}
}
