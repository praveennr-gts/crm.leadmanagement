using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Sharing;
using Gabriels.CRM.DataAccessLayer.Entities.Workflows;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Workflows
{
	[Intercept(InterceptorService.Security)]
	public interface IWorkflowDAL
	{
		Task<IEnumerable<WorkflowInfo>> GetWorkflowsAsync(int idAppUserContext, int idCampaignType);
		Task<WorkflowInfo> GetWorkflowByIdAsync(int idAppUserContext, int idWorkflow);
		Task<IEnumerable<WorkflowTaskInfo>> GetWorkflowTasksAsync(int idWorkflow);
		Task<bool> RemoveWorkflowTaskAsync(int idAppUserContext, int idWorkflowTask, int idWorkflow);
		Task<bool> RemoveWorkflowAsync(int idAppUserContext, int idWorkflow);

		Task<bool> UpdateWorkflowAsync(int idAppUserContext, int idWorkflow, string name, string description, int status, string fixedDate = "N");
		Task<bool> UpdateWorkflowTaskAsync(int idAppUserContext, int idgWorkflow, int idWorkflowTask, int taskType, int? delayUnit, int? delayValue, DateTime? scheduledDate, string description, string emailSubject, string emailBody, string calendarEventTitle, string calendarEventDescription);
		
		Task<int> CreateWorkflowTaskAsync(int idAppUserContext, int idWorkflow, int taskType, int? delayUnit, int? delayValue, DateTime? scheduledDate, string description, string emailSubject, string emailBody, string calendarEventTitle, string calendarEventDescription);
		Task<int> CreateWorkflowAsync(int idAppUserContext, string name, string description, int? idWorkflowCopySource, int status, int idCampaignType = 50, string fixedDate = "N");

		Task<int> SaveWorkflowShareOptionAsync(int idAppUserContext, int idWorkflow, bool isShared, IEnumerable<IntValueInfo> sharedIdAppUsers, IEnumerable<SharingRuleInfo> sharingRules);
		Task<ShareOptionInfo> GetWorkflowShareOptionAsync(int idAppUserContext, int idWorkflow);
		Task<IEnumerable<SharingRuleInfo>> GetWorkflowSharingRulesAsync(int idAppUserContext, int idWorkflow);

	}
}
