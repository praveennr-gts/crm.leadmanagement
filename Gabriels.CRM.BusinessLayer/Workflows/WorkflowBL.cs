using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Sharing;
using Gabriels.CRM.BusinessLayer.Entities.Workflows;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Sharing;
using Gabriels.CRM.DataAccessLayerContracts.Workflows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.Workflows
{
	public class WorkflowBL : BaseBL, IWorkflowBL
	{

		private readonly IWorkflowDAL _workflowDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;

		public WorkflowBL(IWorkflowDAL workflowDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL)
		{
			_workflowDAL = workflowDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
		}

		public async Task<int> CreateWorkflowAsync(string name, string description, int? idWorkflowCopySource, WorkflowStatus status, int idCampaignType = 50, string fixedDate = "N")
		{
			return await _workflowDAL.CreateWorkflowAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext,
				name,
				description,
				idWorkflowCopySource,
				(int)status,
				idCampaignType,
				fixedDate);
		}

		public async Task<int> CreateWorkflowTaskAsync(int idWorkflow, int taskType, int delayUnit, int delayValue, string scheduledDate, string description, string emailSubject, string emailBody, string calendarEventTitle, string calendarEventDescription)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var serverScheduledDate = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(scheduledDate), user.UTCOffsetMinutes);
			
			return await _workflowDAL.CreateWorkflowTaskAsync(user.CurrentContext.IdAppUserContext,
				idWorkflow,
				taskType,
				delayUnit > 0 ? (int?)delayUnit : null,
				delayValue > 0 ? (int?)delayValue : null,
				serverScheduledDate, 
				description,
				emailSubject,
				emailBody,
				calendarEventTitle,
				calendarEventDescription);
		}

		public async Task<Workflow> GetWorkflowByIdAsync(int idWorkflow)
		{
			var result = await _workflowDAL.GetWorkflowByIdAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext, idWorkflow);

			return Mapper.Map<Workflow>(result);
			// add logic for timeZone conversion
		}

		public async Task<IEnumerable<Workflow>> GetWorkflowsAsync(int idCampaignType)
		{
			var result = await _workflowDAL.GetWorkflowsAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext, idCampaignType);

			return Mapper.Map<IEnumerable<Workflow>>(result);
			// add logic for timeZone conversion
		}

		public async Task<IEnumerable<WorkflowTask>> GetWorkflowTasksAsync(int idWorkflow)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _workflowDAL.GetWorkflowTasksAsync(idWorkflow);
			var tasks = Mapper.Map<IEnumerable<WorkflowTask>>(result);
			if (tasks == null || !tasks.Any())
			{
				return new List<WorkflowTask>();
			}

			foreach (WorkflowTask t in tasks)
			{
				t.ScheduledDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(t.ScheduledDate, user.UTCOffsetMinutes), "M/d/yyyy") ?? String.Empty;
				t.DisplayScheduledDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(t.ScheduledDate, user.UTCOffsetMinutes), "dddd, MMMM dd, yyyy") ?? String.Empty;
			}

			return tasks;
		}

		public async Task<ShareOption> GetWorkflowShareOptionAsync(int idWorkflow)
		{
			var result = await _workflowDAL.GetWorkflowShareOptionAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext,
				idWorkflow);

			return Mapper.Map<ShareOption>(result);
		}

		public async Task<IEnumerable<SharingRule>> GetWorkflowSharingRulesAsync(int idWorkflow)
		{
			var result = await _workflowDAL.GetWorkflowSharingRulesAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext,
				idWorkflow);

			return Mapper.Map<IEnumerable<SharingRule>>(result);
		}

		public async Task<bool> RemoveWorkflowAsync(int idWorkflow)
		{
			return await _workflowDAL.RemoveWorkflowAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext,
				idWorkflow);
		}

		public async Task<bool> RemoveWorkflowTaskAsync(int idWorkflowTask, int idWorkflow)
		{
			return await _workflowDAL.RemoveWorkflowTaskAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext,
				idWorkflowTask,
				idWorkflow);
		}

		public async Task<int> SaveWorkflowShareOptionAsync(int idWorkflow, bool isShared, IEnumerable<IntValue> sharedIdAppUsers, IEnumerable<SharingRule> sharingRules)
		{
			return await _workflowDAL.SaveWorkflowShareOptionAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext,
				idWorkflow,
				isShared,
				Mapper.Map<IEnumerable<IntValueInfo>>(sharedIdAppUsers),
				Mapper.Map<IEnumerable<SharingRuleInfo>>(sharingRules));
		}

		public async Task<bool> UpdateWorkflowAsync(int idWorkflow, string name, string description, WorkflowStatus status, string fixedDate = "N")
		{
			return await _workflowDAL.UpdateWorkflowAsync(
				_applicationUserProvider.GetApplicationUser().CurrentContext.IdAppUserContext,
				idWorkflow,
				name,
				description,
				(int)status,
				fixedDate);
		}

		public async Task<bool> UpdateWorkflowTaskAsync(int idWorkflow, int idWorkflowTask, int taskType, int delayUnit, int delayValue, string scheduledDate, string description, string emailSubject, string emailBody, string calendarEventTitle, string calendarEventDescription)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var serverScheduledDate = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(scheduledDate), user.UTCOffsetMinutes);
			
			return await _workflowDAL.UpdateWorkflowTaskAsync(user.CurrentContext.IdAppUserContext,
				idWorkflow,
				idWorkflowTask,
				taskType,
				delayUnit > 0 ? (int?)delayUnit : null,
				delayValue > 0 ? (int?)delayValue : null,
				serverScheduledDate,
				description,
				emailSubject,
				emailBody,
				calendarEventTitle,
				calendarEventDescription);
		}
	}
}
