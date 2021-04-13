using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Workflows;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Sharing;
using Gabriels.CRM.Common.Enums;

namespace LeadManagement.ajax
{
	public class WorkflowsHandler : AjaxHandler
	{
		private const string GetWorkflows = "GetWorkflows";
		private const string GetWorkflowById = "GetWorkflowById";
		private const string GetWorkflowTasks = "GetWorkflowTasks";
		private const string CreateDripMarketingWorkflow = "CreateDripMarketingWorkflow";
		private const string UpdateDripMarketingWorkflow = "UpdateDripMarketingWorkflow";
		private const string RemoveWorkflowTask = "RemoveWorkflowTask";
		private const string RemoveWorkflow = "RemoveWorkflow";
		private const string GetWorkflowShareOption = "GetWorkflowShareOption";
		private const string SetWorkflowShareOption = "SetWorkflowShareOption";
		private const string CreateDripMarketingWorkflowTask = "CreateDripMarketingWorkflowTask";
		private const string UpdateDripMarketingWorkflowTask = "UpdateDripMarketingWorkflowTask";

		public IWorkflowBL WorkflowBL { get; set; }
		
		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case GetWorkflows:
					{
						var idCampaignType = ActionParameters.GetInt("type") > 0
							? ActionParameters.GetInt("type")
							: (int)Gabriels.CRM.Common.Enums.CampaignType.DripMarketing;
						var workflowList = await WorkflowBL.GetWorkflowsAsync(idCampaignType);
						return new ProcessActionResult
						{
							Status = true,
							Data = new { workflows = workflowList }
						};
					}

				case GetWorkflowById:
					{
						var idDripMarketingWorkflow = ActionParameters.GetInt("id");
						var workflow = await WorkflowBL.GetWorkflowByIdAsync(idDripMarketingWorkflow);
						return new ProcessActionResult
						{
							Status = workflow != null,
							Data = new { workflow }
						};
					}

				case GetWorkflowTasks:
					{
						var idDripMarketingWorkflow = ActionParameters.GetInt("id");
						var workflowTaskList = await WorkflowBL.GetWorkflowTasksAsync(idDripMarketingWorkflow);
						return new ProcessActionResult
						{
							Status = true,
							Data = new { workflowTasks = workflowTaskList }
						};
					}

				case CreateDripMarketingWorkflow:
					{
						var status = WorkflowStatus.Active; // default
						try
						{
							status = (WorkflowStatus)ActionParameters.GetInt("Status");
						}
						catch (Exception)
						{
							//let type be Active by default
						}
						var idDripMarketingWorkflow = await WorkflowBL.CreateWorkflowAsync(
							ActionParameters.GetString("Name"),
							ActionParameters.GetString("Description"),
							ActionParameters.GetIntOrNull("IdDripMarketingWorkflow"),
							status,
							fixedDate: ActionParameters.Exists("FixedDate")
								? ActionParameters.GetString("FixedDate")
								: "N");
						var success = idDripMarketingWorkflow > 0;

						return new ProcessActionResult
						{
							Status = success,
							Data = new { id = idDripMarketingWorkflow },
							Message = success ? "Success Creating Drip Workflow" : "Error Creating Drip Workflow"
						};
					}

				case UpdateDripMarketingWorkflow:
					{
						var status = WorkflowStatus.Active; // default
						try
						{
							status = (WorkflowStatus)ActionParameters.GetInt("Status");
						}
						catch (Exception)
						{
							//let type be Active by default
						}
						var updateDripWorkflowStatus = await WorkflowBL.UpdateWorkflowAsync(
							ActionParameters.GetInt("IdDripMarketingWorkflow"),
							ActionParameters.GetString("Name"),
							ActionParameters.GetString("Description"),
							status,
							ActionParameters.Exists("FixedDate")
								? (ActionParameters.GetString("FixedDate") == "Y" ? "Y" : "N")
								: "N");

						return new ProcessActionResult
						{
							Status = updateDripWorkflowStatus,
							Message = updateDripWorkflowStatus
								? "Success Updating Drip Workflow"
								: "Error Updating Drip Workflow"
						};
					}

				case CreateDripMarketingWorkflowTask:
					{
						var idDripMarketingWorkflowTask = await WorkflowBL.CreateWorkflowTaskAsync(
							ActionParameters.GetInt("IdDripMarketingWorkflow"),
							ActionParameters.GetInt("TaskType"),
							ActionParameters.Exists("DelayUnit") ? ActionParameters.GetInt("DelayUnit") : -1,
							ActionParameters.Exists("DelayValue") ? ActionParameters.GetInt("DelayValue") : -1,
							ActionParameters.GetString("ScheduledDate"),
							ActionParameters.GetString("WorkflowTaskDescription"),
							ActionParameters.GetString("Email_Subject"),
							ActionParameters.GetString("Email_Body"),
							ActionParameters.GetString("CalendarEvent_Title"),
							ActionParameters.GetString("CalendarEvent_Description"));

						return new ProcessActionResult
						{
							Status = idDripMarketingWorkflowTask > 0,
							Data = new { id = idDripMarketingWorkflowTask },
							Message =
								idDripMarketingWorkflowTask > 0
									? "Success Creating Drip Workflow Task"
									: "Error Creating Drip Workflow Task"
						};
					}

				case UpdateDripMarketingWorkflowTask:
					{
						var statusUpdateTask = await WorkflowBL.UpdateWorkflowTaskAsync(
							ActionParameters.GetInt("IdDripMarketingWorkflow"),
							ActionParameters.GetInt("IdDripMarketingWorkflowTask"),
							ActionParameters.GetInt("TaskType"),
							ActionParameters.Exists("DelayUnit") ? ActionParameters.GetInt("DelayUnit") : -1,
							ActionParameters.Exists("DelayValue") ? ActionParameters.GetInt("DelayValue") : -1,
							ActionParameters.GetString("ScheduledDate"),
							ActionParameters.GetString("WorkflowTaskDescription"),
							ActionParameters.GetString("Email_Subject"),
							ActionParameters.GetString("Email_Body"),
							ActionParameters.GetString("CalendarEvent_Title"),
							ActionParameters.GetString("CalendarEvent_Description"));

						return new ProcessActionResult
						{
							Status = statusUpdateTask,
							Data = null,
							Message = statusUpdateTask
								? "Success Updating Drip Workflow Task"
								: "Error Updating Drip Workflow Task"
						};
					}

				case RemoveWorkflowTask:
					{
						var status = await WorkflowBL.RemoveWorkflowTaskAsync(ActionParameters.GetInt("idTask"),
							ActionParameters.GetInt("idWorkflow"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? string.Empty : "Error removing task",
							Data = null
						};
					}

				case RemoveWorkflow:
					{
						var status = await WorkflowBL.RemoveWorkflowAsync(ActionParameters.GetInt("idWorkflow"));
						return new ProcessActionResult
						{
							Status = status,
							Message = status ? string.Empty : "Error removing workflow",
							Data = null
						};
					}

				case GetWorkflowShareOption:
					{
						var idWorkflow = ActionParameters.GetIntOrNull("idWorkflow");
						if (idWorkflow == null)
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "Invalid 'idWorkflow' parameter."
							};
						}

						var shareOption = await WorkflowBL.GetWorkflowShareOptionAsync(idWorkflow.Value);

						var sharingRules = await WorkflowBL.GetWorkflowSharingRulesAsync(idWorkflow.Value);
						if (sharingRules.Count() > 0)
						{
							shareOption.Type = ShareType.ByRules;
						}

						return new ProcessActionResult
						{
							Status = true,
							Message = "Success",
							Data = new { shareOption, sharingRules }
						};
					}

				case SetWorkflowShareOption:
					{
						var idWorkflow = ActionParameters.GetIntOrNull("idWorkflow");
						if (idWorkflow == null)
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "Invalid 'idWorkflow' parameter."
							};
						}

						var isShared = ActionParameters.GetIntOrNull("isShared");
						/* isShared should have one of these values:
						 *		0 - all regions,
						 *		1 - inactive,
						 *		2 - shared workflow with agents,
						 *		3 - shared workflow by rules
						 */
						if (isShared == null || !Enum.IsDefined(typeof(ShareType), isShared))
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "Invalid 'isShared' parameter."
							};
						}
						var shareType = (ShareType)isShared;

						var idAppUsers = HelperMethods.ConvertFromObjectToIntValueList(ActionParameters.GetObject("sharedIdAppUsers"));
						if (idAppUsers == null)
						{
							return new ProcessActionResult
							{
								Status = false,
								Message = "Invalid 'sharedIdAppUsers' parameter."
							};
						}

						List<SharingRule> sharingRules = new List<SharingRule>();
						if (shareType == ShareType.ByRules)
						{
							var rulesPresent = ActionParameters.Exists("sharingRules");
							var rules = (System.Collections.ArrayList)(rulesPresent ? ActionParameters.GetObjectOrNull("sharingRules") : null);

							if (rules != null)
							{
								foreach (Dictionary<string, object> rule in rules)
								{
									var tsr = new SharingRule();

									int.TryParse(Convert.ToString(rule["Id"]), out int t);
									tsr.Id = t;

									int.TryParse(Convert.ToString(rule["IdRegion"]), out t);
									tsr.IdRegion = t;
									tsr.RegionName = Convert.ToString(rule["RegionName"]);

									int.TryParse(Convert.ToString(rule["IdAccount"]), out t);
									tsr.IdAccount = t;
									tsr.AccountName = Convert.ToString(rule["AccountName"]);

									int.TryParse(Convert.ToString(rule["IdRole"]), out t);
									tsr.IdRole = t;
									tsr.RoleName = Convert.ToString(rule["RoleName"]);

									sharingRules.Add(tsr);
								}
							}
						}

						var result = await WorkflowBL.SaveWorkflowShareOptionAsync(idWorkflow.Value,
							isShared.Equals(0), idAppUsers, sharingRules);

						return new ProcessActionResult
						{
							Status = result > 0,
							Message = "Success"
						};
					}

				default:
					{
						throw new Exception($"Action implementation is missing for {action}.");
					}
			}
		}
	}
}