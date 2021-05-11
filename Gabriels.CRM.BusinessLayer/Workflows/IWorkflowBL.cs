using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Workflows;
using Gabriels.CRM.BusinessLayer.Entities.Sharing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.Workflows
{
	public interface IWorkflowBL
	{
		Task<IEnumerable<Workflow>> GetWorkflowsAsync(int idCampaignType);

		Task<Workflow> GetWorkflowByIdAsync(int idWorkflow);

		Task<IEnumerable<WorkflowTask>> GetWorkflowTasksAsync(int idWorkflow);

		Task<bool> RemoveWorkflowTaskAsync(int idWorkflowTask, int idWorkflow);

		Task<bool> RemoveWorkflowAsync(int idWorkflow);

		Task<bool> UpdateWorkflowAsync(int idWorkflow, string name, string description, WorkflowStatus status, string fixedDate = "N");

        Task<bool> UpdateWorkflowTaskAsync(int idWorkflow, int idWorkflowTask, int taskType, int delayUnit, int delayValue, string scheduledDate, string description, string emailSubject, string emailBody, string calendarEventTitle, string calendarEventDescription);

        Task<int> CreateWorkflowTaskAsync(int idWorkflow, int taskType, int delayUnit, int delayValue, string scheduledDate, string description, string emailSubject, string emailBody, string calendarEventTitle, string calendarEventDescription);

		Task<int> CreateWorkflowAsync(string name, string description, int? idWorkflowCopySource, WorkflowStatus status, int idCampaignType = 50, string fixedDate = "N");

		Task<int> SaveWorkflowShareOptionAsync(int idWorkflow, bool isShared, IEnumerable<IntValue> sharedIdAppUsers, IEnumerable<SharingRule> sharingRules);

		Task<ShareOption> GetWorkflowShareOptionAsync(int idWorkflow);

		Task<IEnumerable<SharingRule>> GetWorkflowSharingRulesAsync(int idWorkflow);

	}
}
