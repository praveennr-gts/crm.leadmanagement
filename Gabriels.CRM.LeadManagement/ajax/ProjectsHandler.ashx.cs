using Gabriels.CRM.BusinessLayer.PropertyMarketingPackage;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for ProjectsHandler
	/// </summary>
	public class ProjectsHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string ViewAll = "ViewAll";
		private const string GetTaskPropertyWebsiteDomain = "GetTaskPropertyWebsiteDomain";
		private const string PMPGetDesigners = "PMPGetDesigners";
		private const string PMPGetAvailabilityStatuses = "PMPGetAvailabilityStatuses";
		private const string PMPGetServices = "PMPGetServices";
		private const string PMPGetDesignerAvailabilityStatus = "PMPGetDesignerAvailabilityStatus";
		private const string PMPSetDesignerAvailabilityStatus = "PMPSetDesignerAvailabilityStatus";
		private const string GetProjectSubTasks = "GetProjectSubtasks";
		private const string GetPackageUploadPdfs = "GetPackageUploadPdfs";
		private const string AssignAQTaskForReview = "AssignAQTaskForReview";
		private const string CancelAQTask = "CancelAQTask";
		private const string ApproveAQTask = "ApproveAQTask";
		private const string UpdateProjectTask = "UpdateProjectTask";
		private const string AddProjectSubmissionPM = "AddProjectSubmissionPM";
		private const string AddAEProjectTask = "AddAEProjectTask";
		private const string AddProjectTask = "AddProjectTask";
		private const string AddProjectSubmission = "AddProjectSubmission";
		private const string CompleteWithTimePM = "CompleteWithTimePM";
		private const string UpdateProjectSubmission = "UpdateProjectSubmission";
		private const string CompleteAEProject = "CompleteAEProject";
		private const string CompleteAODTask = "CompleteAODTask";
		private const string RejectAODTask = "RejectAODTask";
		private const string AcceptRequestPM = "AcceptRequestPM";
		private const string RejectRequestPM = "RejectRequestPM";
		private const string CancelPM = "CancelPM";
		private const string ClosePM = "ClosePM";
		private const string ReassignPM = "ReassignPM";
		private const string AddAssistantAvailability = "AddAssistantAvailability";
		private const string ImportToListingDocumentsPM = "ImportToListingDocumentsPM";
		private const string DeleteProjectTask = "DeleteProjectTask";
		private const string GetAEProjectUsers = "GetAEProjectUsers";
		private const string GetTransitions = "GetTransitions";
		private const string Detail = "Detail";
		private const string DeleteProjectAttachment = "DeleteProjectAttachment";
		private const string RequestChange = "RequestChange";
		private const string ApproveTask = "ApproveTask";
		private const string TransitionTask = "TransitionTask";
		private const string GetProjectStatus = "GetProjectStatus";
		private const string GetAETaskType = "GetAETaskType";
		private const string GetAODTaskType = "GetAODTaskType";
		private const string AddProjectTasks = "AddProjectTasks";
		private const string GetAvailableAssistants = "GetAvailableAssistants";
		private const string GetAllAssistants = "GetAllAssistants";
		private const string GetAssistantAvailabilityCalendarAdminView = "GetAssistantAvailabilityCalendarAdminView";
		private const string GetAODTaskStatus = "GetAODTaskStatus";
		private const string GetAODCalendar = "GetAODCalendar";
		private const string DeleteAssistantAvailability = "DeleteAssistantAvailability";
		private const string UpdateAssistantAvailability = "UpdateAssistantAvailability";
		private const string GetPackageExtraOptions = "GetPackageExtraOptions";
		private const string GetPMPackages = "GetPMPackages";
		private const string GetListingHasPackageRequest = "GetListingHasPackageRequest";
		private const string CheckIfListingHasAcceptedPackageRequest = "CheckIfListingHasAcceptedPackageRequest";
		private const string CreateALaCarteRequest = "CreateALaCarteRequest";
		private const string CreatePMPackageRequest = "CreatePMPackageRequest";
		private const string GetAQTaskDocument = "GetAQTaskDocument";

		public IPropertyMarketingPackageBL PropertyMarketingPackageBL { get; set; }

		/// <inheritdoc />
		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			bool status;

			switch (action)
			{
				case ViewAll:
				{
					//we should not allow render ProjectManager without IdTaskType or TaskTypeGroup passed

					var idTaskTypeGroup = ActionParameters.GetIntOrNull("IdTaskTypeGroup");
					var excludeClosedTasks = ActionParameters.GetBoolorNull("excludeClosedTasks")
						.GetValueOrDefault();
					if (idTaskTypeGroup == 4)
					{
						var tasks = ProjectTaskController.GetAQTasks(
							ActionParameters.GetInt("IdDocumentType"),
							ActionParameters.GetIntOrNull("IdOffice"),
							ActionParameters.GetIntOrNull("Status"),
							excludeClosedTasks,
							ActionParameters.GetString("OfficeState"));
						return new ProcessActionResult
						{
							Data = new {projects = tasks},
							Status = true
						};
					}
					else
					{
						var projects = ProjectTaskController.GetProjectTasks(idTaskTypeGroup,
							ActionParameters.GetString("IdTaskType"),
							ActionParameters.GetString("IdListing"),
							ActionParameters.GetIntOrNull("Status"),
							excludeClosedTasks);
						return new ProcessActionResult
						{
							Data = new {projects},
							Status = true
						};
					}
				}

				case GetTaskPropertyWebsiteDomain:
				{
					var dedicatedDomain = ProjectTaskController.GetTaskPropertyWebsiteDomain(
						ActionParameters.GetInt("IdTask"));
					return new ProcessActionResult
					{
						Data = new {DedicatedDomain = dedicatedDomain},
						Status = true
					};
				}

				case PMPGetDesigners:
				{
					var designers = ProjectTaskController.PMPGetDesigners();
					return new ProcessActionResult
					{
						Data = new {designers},
						Status = true
					};
				}

				case PMPGetAvailabilityStatuses:
				{
					var availabilityStatus = ProjectTaskController.PMPGetAvailabilityStatuses();
					return new ProcessActionResult
					{
						Data = new {availabilityStatus},
						Status = true
					};
				}

				case PMPGetServices:
				{
					var pmpServices = ProjectTaskController.PMPGetServices();
					return new ProcessActionResult
					{
						Data = new {pmpServices},
						Status = true
					};
				}

				case PMPGetDesignerAvailabilityStatus:
				{
					var idAvailabilityStatus = ProjectTaskController.PMPGetDesignerAvailabilityStatus();
					return new ProcessActionResult
					{
						Data = new {idAvailabilityStatus},
						Status = true
					};
				}

				case PMPSetDesignerAvailabilityStatus:
				{
					var newIdAvailabilityStatus = ActionParameters.GetInt("IdAvailabilityStatus");
					var updatedIdAvailabilityStatus = ProjectTaskController.PMPSetDesignerAvailabilityStatus(
						newIdAvailabilityStatus);
					return new ProcessActionResult
					{
						Data = new {updatedIdAvailabilityStatus},
						Status = true
					};
				}

				case GetProjectSubTasks:
				{
					var subTasks = ProjectTaskController.GetProjectSubTasks(
						ActionParameters.GetInt("IdTask"),
						currentUser.CurrentContext.IdAppUserContext);
					return new ProcessActionResult
					{
						Data = new {subtasks = subTasks},
						Status = true
					};
				}

				case GetPackageUploadPdfs:
				{
					var uploads = ProjectTaskController.GetPackageUploadPdfs(
						ActionParameters.GetInt("IdTask"),
						currentUser.CurrentContext.IdAppUserContext);
					return new ProcessActionResult
					{
						Data = new {uploads},
						Status = true
					};
				}

				case AssignAQTaskForReview:
				{
					status = ProjectTaskController.AssignAQTaskForReview(
						ActionParameters.GetInt("IdTask"),
						ActionParameters.GetInt("IdTransition"));

					return new ProcessActionResult
					{
						Status = status,
						Message = !status ? "Assign AQ Task For Review Error" : string.Empty,
						Data = null
					};
				}

				case CancelAQTask:
				{
					status = ProjectTaskController.CancelAQTask(
						ActionParameters.GetInt("IdTask"),
						ActionParameters.GetInt("IdTransition"));

					return new ProcessActionResult
					{
						Status = status,
						Message = !status ? "Cancel AQ Task Error" : string.Empty,
						Data = null
					};
				}

				case ApproveAQTask:
				{
					status = ProjectTaskController.ApproveAQTask(
						ActionParameters.GetInt("IdTask"),
						ActionParameters.GetInt("IdTransition"));

					return new ProcessActionResult
					{
						Status = status,
						Message = !status ? "Approve AQ Task Error" : string.Empty,
						Data = null
					};
				}

				case UpdateProjectTask:
				{
					status = ProjectTaskController.UpdateProjectTask(
						ActionParameters.GetInt("IdTask"),
						ActionParameters.GetString("IdAgent"),
						ActionParameters.GetString("IdListing"),
						ActionParameters.GetString("Title"),
						ActionParameters.GetString("Description"),
						ActionParameters.GetInt("Status"),
						ActionParameters.GetString("DueDate"),
						ActionParameters.GetString("Watchers"),
						ActionParameters.GetIntOrNull("Assignee") > 0
							? ActionParameters.GetIntOrNull("Assignee")
							: null
					);
					return new ProcessActionResult()
					{
						Status = status,
						Message = !status ? "Error Updating Project Task" : string.Empty,
						Data = null
					};
				}

				case AddProjectSubmissionPM:
				{
					status = ProjectTaskController.AddProjectSubmissionPM(
								ActionParameters.GetInt("IdTask"),
								ActionParameters.GetInt("IdTransition"),
								ActionParameters.GetString("Comments"),
								ActionParameters.GetString("AttachmentUrl"),
								ActionParameters.GetString("AttachmentName"),
								ActionParameters.GetInt("TimeSpent"),
								ActionParameters.GetIntOrNull("IsFinal")) > 0;

					return new ProcessActionResult
					{
						Status = status,
						Message = !status ? "Error Adding Project Submission" : string.Empty,
						Data = null
					};
				}

				case AddAEProjectTask:
				{
					var idTask = ProjectTaskController.AddAEProjectTask(
						ActionParameters.GetString("IdAgent"),
						ActionParameters.GetString("IdListing"),
						ActionParameters.GetString("Address"),
						ActionParameters.GetString("Title"),
						ActionParameters.GetString("Description"),
						ActionParameters.GetString("Notes"),
						ActionParameters.GetString("DueDate"),
						ActionParameters.GetString("StartDate"),
						ActionParameters.GetInt("IdType"),
						ActionParameters.GetIntOrNull("IdTaskType"),
						ActionParameters.Exists("Reporter") && ActionParameters.GetIntOrNull("Reporter") > 0
							? ActionParameters.GetIntOrNull("Reporter")
							: null,
						ActionParameters.Exists("Assignee") && ActionParameters.GetIntOrNull("Assignee") > 0
							? ActionParameters.GetIntOrNull("Assignee")
							: null,
						ActionParameters.Exists("IdParentTask") && ActionParameters.GetIntOrNull("IdParentTask") > 0
							? ActionParameters.GetIntOrNull("IdParentTask")
							: null
					);
					return new ProcessActionResult
					{
						Status = idTask > 0,
						Message = idTask < 0 ? "Error Adding AE Project Task" : string.Empty,
						Data = new {IdTask = idTask}
					};
				}

				case AddProjectTask:
				{
					var idTask = ProjectTaskController.AddProjectTask(
						ActionParameters.GetString("IdListing"),
						ActionParameters.GetString("Address"),
						ActionParameters.GetString("Title"),
						ActionParameters.GetString("Description"),
						ActionParameters.GetString("Notes"),
						ActionParameters.GetString("DueDate"),
						ActionParameters.GetString("StartDate"),
						ActionParameters.GetInt("IdType"),
						ActionParameters.GetInt("IdTaskType"),
						ActionParameters.Exists("Reporter") && ActionParameters.GetIntOrNull("Reporter") > 0
							? ActionParameters.GetIntOrNull("Reporter")
							: null,
						ActionParameters.Exists("Assignee") && ActionParameters.GetIntOrNull("Assignee") > 0
							? ActionParameters.GetIntOrNull("Assignee")
							: null,
						ActionParameters.Exists("IdParentTask") && ActionParameters.GetIntOrNull("IdParentTask") > 0
							? ActionParameters.GetIntOrNull("IdParentTask")
							: null
					);
					return new ProcessActionResult
					{
						Status = idTask > 0,
						Message = idTask < 0 ? "Error Adding Project Task" : string.Empty,
						Data = new {IdTask = idTask}
					};
				}

				case AddProjectSubmission:
				{
					status = ProjectTaskController.AddProjectSubmission(
								ActionParameters.GetInt("IdTask"),
								ActionParameters.GetString("Comments"),
								ActionParameters.GetString("AttachmentUrl"),
								ActionParameters.GetString("AttachmentName")) > 0;
					return new ProcessActionResult
					{
						Status = status,
						Message = !status ? "Error Adding Project Submission" : string.Empty,
						Data = null
					};
				}

				case CompleteWithTimePM:
				{
					status = ProjectTaskController.CompleteWithTimePM(
						ActionParameters.GetInt("IdTask"),
						ActionParameters.GetInt("IdTransition"),
						ActionParameters.GetString("Comments"),
						ActionParameters.GetInt("TimeSpent"));
					return new ProcessActionResult
					{
						Status = status,
						Message = !status ? "Error Completing Project" : string.Empty,
						Data = null
					};
				}

				case UpdateProjectSubmission:
				{
					status = ProjectTaskController.UpdateProjectSubmission(
						ActionParameters.GetInt("IdSubmission"),
						ActionParameters.GetString("Comments"));
					return new ProcessActionResult
					{
						Status = status,
						Message = !status ? "Error Updating Project Submission" : string.Empty,
						Data = null
					};
				}

				case CompleteAEProject:
				{
					status = ProjectTaskController.CompleteAEProject(
						ActionParameters.GetInt("IdTask"),
						ActionParameters.GetInt("IdTransition"),
						ActionParameters.GetString("Comments"),
						ActionParameters.GetInt("TimeSpent"),
						ActionParameters.GetInt("ProjectValue"),
						ActionParameters.GetString("InteractionVia"),
						ActionParameters.Exists("IsCharged") && ActionParameters.GetString("IsCharged") == "Y"
							? 1
							: 0,
						ActionParameters.Exists("ShowOnListingReport") &&
						ActionParameters.GetString("ShowOnListingReport") == "Y"
							? 1
							: 0,
						ActionParameters.GetInt("Rating"),
						ActionParameters.GetString("AttachmentUrl"),
						ActionParameters.GetString("AttachmentName"));
					return new ProcessActionResult
					{
						Status = status,
						Message = !status ? "Error Completing AE Project Task" : string.Empty,
						Data = null
					};
				}

				case CompleteAODTask:
				{
					status = ProjectTaskController.CompleteAODTask(
						ActionParameters.GetInt("IdTask"),
						ActionParameters.GetInt("IdTransition"),
						ActionParameters.GetString("Comments"),
						ActionParameters.GetInt("TimeSpent"));
					return new ProcessActionResult
					{
						Status = status,
						Message = !status ? "Error Completing AOD Task" : string.Empty,
						Data = null
					};
				}

				case RejectAODTask:
				{
					status = ProjectTaskController.RejectAODTask(ActionParameters.GetInt("IdTask"));

					return new ProcessActionResult
					{
						Status = status,
						Message = !status ? "Error Rejecting AODTask" : string.Empty,
						Data = null
					};
				}

				case AcceptRequestPM:
				{
					status = ProjectTaskController.AcceptRequestPM(ActionParameters.GetInt("IdTask"),
						ActionParameters.GetInt("IdTransition"));
					return new ProcessActionResult
					{
						Status = status,
						Message = !status ? "Error Accepting PM Request" : string.Empty,
						Data = null
					};
				}

				case RejectRequestPM:
				{
					status = ProjectTaskController.RejectRequestPM(ActionParameters.GetInt("IdTask"));
					return new ProcessActionResult
					{
						Status = status,
						Message = !status ? "Error Rejecting PM Request" : string.Empty,
						Data = null
					};
				}

				case CancelPM:
				{
					status = ProjectTaskController.CancelRequestPM(
						ActionParameters.GetInt("IdTask"),
						ActionParameters.GetInt("IdTransition"));
					return new ProcessActionResult
					{
						Status = status,
						Message = !status ? "Error Canceling PM Request" : string.Empty,
						Data = null
					};
				}

				case ClosePM:
				{
					status = ProjectTaskController.CloseRequestPM(ActionParameters.GetInt("IdTask"),
						ActionParameters.GetInt("IdTransition"));

					return new ProcessActionResult
					{
						Status = status,
						Message = !status ? "Error Closing PM Request" : string.Empty,
						Data = null
					};
				}

				case ReassignPM:
				{
					if (ActionParameters.GetInt("Assignee") > 0)
					{
						status = ProjectTaskController.ReAssignTaskPM(
							ActionParameters.GetInt("IdTask"),
							ActionParameters.GetInt("Assignee"));

						return new ProcessActionResult
						{
							Status = status,
							Message = !status ? "Reassign Error" : string.Empty,
							Data = null
						};
					}
					else
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = string.Empty
						};
					}
				}

				case AddAssistantAvailability:
				{
					status = ProjectTaskController.AddAssistantAvailability(
						ActionParameters.GetInt("IsRepeating"),
						ActionParameters.GetInt("RepeatType"),
						ActionParameters.GetString("StartDate"),
						ActionParameters.GetString("EndDate"),
						ActionParameters.Exists("IdAvailabilityType")
							? ActionParameters.GetInt("IdAvailabilityType")
							: 0);
					return new ProcessActionResult
					{
						Status = status,
						Message = status ? "Availability has been set" : "Error setting availability"
					};
				}

				case ImportToListingDocumentsPM:
				{
					status = ProjectTaskController.ImportToListingDocumentsPM(
								ActionParameters.GetInt("IdTask"),
								ActionParameters.GetInt("IdTransition")) > 0;
					return new ProcessActionResult
					{
						Status = status,
						Message = !status ? "Error Importing to Listing Documents" : string.Empty,
						Data = null
					};
				}

				case DeleteProjectTask:
				{
					var message = ProjectTaskController.DeleteProjectTask(
						ActionParameters.GetInt("IdTask"));
					return new ProcessActionResult
					{
						Status = message == "Success",
						Message = message
					};
				}

				case GetAEProjectUsers:
				{
					var users = ProjectTaskController.GetAEAppUsers();
					return new ProcessActionResult
					{
						Data = new {users},
						Status = true
					};
				}

				// Transitions - called on manager page to generate view related list of actions - menu action in each row
				case GetTransitions:
				{
					var transitions = ProjectTaskController.GetTaskTransitions(
						ActionParameters.GetInt("IdTask"),
						ActionParameters.GetString("view"));
					return new ProcessActionResult
					{
						Data = new {transitions},
						Status = true
					};
				}

				case Detail:
				{
					var submissions = new List<ProjectSubmission>();
					var transitions = new List<TaskTransition>();
					var project = ProjectTaskController.GetProjectTaskDetail(ActionParameters.GetInt("IdTask"));
					//we get transitions and submissions only for enabled or parent project
					if (project.IdParentTask == 0 || project.Active)
					{
						transitions = ProjectTaskController.GetTaskTransitions(
							ActionParameters.GetInt("IdTask"), "full");
					}

					if (project.Active)
					{
						submissions = ProjectTaskController.GetProjectSubmissions(
							ActionParameters.GetInt("IdTask"));
					}

					return new ProcessActionResult
					{
						Data = new {project, submissions, transitions},
						Status = true
					};
				}

				case DeleteProjectAttachment:
				{
					status = ProjectTaskController.DeleteProjectAttachments(
						ActionParameters.GetInt("IdTask"),
						ActionParameters.GetIntOrNull("IdSubmission"),
						ActionParameters.GetString("IdAttachments"));
					return new ProcessActionResult
					{
						Status = status
					};
				}

				case RequestChange:
				{
					var stat = false;
					if (ActionParameters.Exists("IdTask") &&
						ActionParameters.GetInt("IdTask") > 0 &&
						ActionParameters.Exists("IdTransition") &&
						ActionParameters.GetInt("IdTransition") > 0)
					{
						stat = ProjectTaskController.TransitionTask(
							ActionParameters.GetInt("IdTask"),
							ActionParameters.GetInt("IdTransition"));
					}

					return new ProcessActionResult
					{
						Data = null,
						Status = stat,
						Message = stat ? "Success" : "Error"
					};
				}

				case ApproveTask:
				{
					var stat = false;
					if (ActionParameters.Exists("IdTask") &&
						ActionParameters.GetInt("IdTask") > 0 &&
						ActionParameters.Exists("IdTransition") &&
						ActionParameters.GetInt("IdTransition") > 0)
					{
						stat = ProjectTaskController.TransitionTask(
							ActionParameters.GetInt("IdTask"),
							ActionParameters.GetInt("IdTransition"));
					}

					return new ProcessActionResult
					{
						Data = null,
						Status = stat,
						Message = stat ? "Success" : "Error"
					};
				}

				case TransitionTask:
				{
					var stat = false;
					if (ActionParameters.Exists("IdTask") &&
						ActionParameters.GetInt("IdTask") > 0 &&
						ActionParameters.Exists("IdTransition") &&
						ActionParameters.GetInt("IdTransition") > 0)
					{
						stat = ProjectTaskController.TransitionTask(
							ActionParameters.GetInt("IdTask"),
							ActionParameters.GetInt("IdTransition"),
							ActionParameters.GetIntOrNull("Assignee"));
					}

					return new ProcessActionResult
					{
						Data = null,
						Status = stat,
						Message = stat ? "Success" : "Error"
					};
				}

				case GetProjectStatus:
				{
					List<KeyValuePair<int, string>> projectStatus;
					var idTaskType = !string.IsNullOrEmpty(ActionParameters.GetString("IdTaskType"))
						? ActionParameters.GetString("IdTaskType")
						: null;
					if (idTaskType != null && Convert.ToInt16(idTaskType) == 3) //pmp
					{
						projectStatus = ProjectTaskController.PMP_GetProjectStatus();
					}
					else if (idTaskType != null && Convert.ToInt16(idTaskType) == 4) //aq
					{
						projectStatus = ProjectTaskController.GetAQProjectStatus(currentUser.IdAppUser);
					}
					else
					{
						projectStatus = ProjectTaskController.GetProjectStatus(idTaskType);
					}

					return new ProcessActionResult
					{
						Data = new {projectStatus},
						Status = true
					};
				}

				// Custom Task Types : GetAETaskType, GetAODTaskType
				case GetAETaskType:
				{
					var aeTaskType = AEProjectController.GetAETaskType();
					var result = aeTaskType.GroupBy(
						p => p.GroupName,
						p => new {Key = p.Name, Value = p.IdTaskType},
						(key, g) => new
						{
							group = key,
							type = g.ToList()
						}
					);
					return new ProcessActionResult
					{
						Status = true,
						Data = new {aeTaskTypes = result}
					};
				}

				case GetAODTaskType:
				{
					var aodTaskType = ProjectTaskController.GetAODTaskType();
					return new ProcessActionResult
					{
						Data = new {aodTaskType},
						Status = true
					};
				}

				case AddProjectTasks:
				{
					// TODO: move it to ProjectTaskController and change the call to transactional
					var allStatus = false;
					var tasks = (List<ProjectTask>) ActionParameters.GetJSONParsed(
						"tasks", typeof(List<ProjectTask>));
					var createdTasks = ProjectTaskController.AddProjectTasks(tasks);
					if (createdTasks != null)
					{
						allStatus = true;
					}

					return new ProcessActionResult
					{
						Status = allStatus,
						Message = (allStatus) ? string.Empty : "Error adding tasks",
						Data = new {tasksCreated = createdTasks}
					};
				}

				case GetAvailableAssistants:
				{
					var taskRequests = (List<AODTaskRequest>) LeadManagementHelper.Deserialize(
						ActionParameters.GetString("aodRequests"), typeof(List<AODTaskRequest>));
					var assistants = ProjectTaskController.GetAvailableAssistants(taskRequests);
					return new ProcessActionResult
					{
						Data = new {availableAssistants = assistants},
						Status = true
					};
				}

				case GetAllAssistants:
				{
					var assistants = ProjectTaskController.GetAllAssistants();
					return new ProcessActionResult
					{
						Data = new {assistants},
						Status = true
					};
				}

				case GetAssistantAvailabilityCalendarAdminView:
				{
					var assistantAvailability = ProjectTaskController.GetAssistantAvailabilityCalendarAdminView();
					var assistants = ProjectTaskController.GetAllAssistants();
					return new ProcessActionResult
					{
						Data = new {assistantAvailability, assistants},
						Status = true
					};
				}

				case GetAODTaskStatus:
				{
					var aodTaskStatus = ProjectTaskController.GetAODTaskStatus();
					return new ProcessActionResult
					{
						Data = new {aodTaskStatus},
						Status = true
					};
				}

				case GetAODCalendar:
				{
					var myAODAvailEvents = ProjectTaskController.AODAssistantAvailabilityCalendar();
					return new ProcessActionResult
					{
						Data = new {aodevents = myAODAvailEvents.ToArray()},
						Status = true
					};
				}

				case DeleteAssistantAvailability:
				{
					return new ProcessActionResult
					{
						Status = ProjectTaskController.DeleteAssistantAvailability(
							ActionParameters.GetInt("IdAvailability"))
					};
				}

				case UpdateAssistantAvailability:
				{
					return new ProcessActionResult
					{
						Status = ProjectTaskController.UpdateAssistantAvailability(
							ActionParameters.GetInt("IdAvailability"),
							ActionParameters.GetString("startDate"),
							ActionParameters.GetString("endDate"))
					};
				}

				case GetPackageExtraOptions:
				{
					var opts = ProjectTaskController.PMP_ExtraOptions();
					return new ProcessActionResult
					{
						Data = new {extraOptions = opts.ToArray()},
						Status = true
					};
				}

				case GetPMPackages:
				{
					var packages = ProjectTaskController.PMP_GetPackages();
					return new ProcessActionResult
					{
						Data = new {packages = packages.ToArray()},
						Status = true
					};
				}

				case GetListingHasPackageRequest:
				{
					var hasPackage = ProjectTaskController.PMP_GetListingHasPackageRequest(
						ActionParameters.GetString("IdListing"));
					return new ProcessActionResult
					{
						Data = new {hasPackage},
						Status = true
					};
				}

				case CheckIfListingHasAcceptedPackageRequest:
				{
					var hasAcceptedPackage = await PropertyMarketingPackageBL
						.CheckIfListingHasAcceptedPackageRequest(
							ActionParameters.GetString("IdListing"));

					return new ProcessActionResult
					{
						Data = new {hasAcceptedPackage},
						Status = true
					};
				}

				case CreateALaCarteRequest:
				{
					var result = new ProcessActionResult
					{
						Status = false,
						Message = "Error Creating Property Marketing Services Request",
						Data = null
					};
					try
					{
						var servicesRequestData = (Dictionary<string, object>) ActionParameters.GetJSONParsed(
							"servicesRequestData", typeof(Dictionary<string, object>));
						var assignee = Convert.ToInt32(servicesRequestData["designerId"]);

						var idListing = string.Empty;
						if (servicesRequestData.ContainsKey("idListing"))
						{
							idListing = Convert.ToString(servicesRequestData["idListing"]);
						}

						var address = string.Empty;
						if (servicesRequestData.ContainsKey("address"))
						{
							address = Convert.ToString(servicesRequestData["address"]);
						}

						var services = new int[] { };
						if (servicesRequestData.ContainsKey("servicesArray"))
						{
							services = ((IEnumerable) servicesRequestData["servicesArray"])
								.Cast<object>().Select(Convert.ToInt32).ToArray();
						}

						var parentTask = ProjectTaskController.PMP_CreateALaCarteRequest(
							idListing, address, assignee, string.Join(",", services));
						if (parentTask > 0)
						{
							result.Status = true;
							result.Message = "Success Creating Property Marketing Services Request";
							result.Data = new {idTask = parentTask};
						}

					}
					catch (Exception ex)
					{
						//error parsing the 
					}

					return result;
				}

				case CreatePMPackageRequest:
				{
					var result = new ProcessActionResult
					{
						Status = false,
						Message = "Error Creating Property Marketing Package",
						Data = null
					};
					try
					{
						var pmpRequestData = (Dictionary<string, object>) ActionParameters.GetJSONParsed(
							"packageRequestData", typeof(Dictionary<string, object>));
						var assignee = Convert.ToInt32(pmpRequestData["designerId"]);
						var packageId = Convert.ToInt32(pmpRequestData["packageId"]);
						var notes = string.Empty;
						if (pmpRequestData.ContainsKey("notes"))
						{
							notes = Convert.ToString(pmpRequestData["notes"]);
						}

						var idListing = string.Empty;
						if (pmpRequestData.ContainsKey("idListing"))
						{
							idListing = Convert.ToString(pmpRequestData["idListing"]);
						}

						var address = string.Empty;
						if (pmpRequestData.ContainsKey("address"))
						{
							address = Convert.ToString(pmpRequestData["address"]);
						}

						var customUrl = string.Empty;
						if (pmpRequestData.ContainsKey("customUrl"))
						{
							customUrl = Convert.ToString(pmpRequestData["customUrl"]);
						}

						var brochurePrice = 0;
						if (pmpRequestData.ContainsKey("brochurePrice"))
						{
							brochurePrice = Convert.ToString(pmpRequestData["brochurePrice"]) != string.Empty
								? 1
								: 0;
						}

						var agent = 0;
						if (pmpRequestData.ContainsKey("colistingAgent"))
						{
							agent = Convert.ToString(pmpRequestData["colistingAgent"]) != string.Empty
								? 1
								: 0;
						}

						var photos = new string[] { };
						if (pmpRequestData.ContainsKey("photos"))
						{
							photos = ((IEnumerable) pmpRequestData["photos"]).Cast<Object>()
								.Select(x => x.ToString()).ToArray();
						}

						var extraOptions = new int[] { };
						if (pmpRequestData.ContainsKey("extraOptions"))
						{
							extraOptions = ((IEnumerable) pmpRequestData["extraOptions"]).Cast<object>()
								.Select(Convert.ToInt32).ToArray();
						}

						var parentTask = ProjectTaskController.PMP_AddPackageRequest(
							idListing, address, notes, packageId, assignee, string.Join(",", extraOptions),
							string.Join(",", photos), customUrl, brochurePrice, agent);
						if (parentTask > 0)
						{
							result.Status = true;
							result.Message = "Success Creating Property Marketing Package";
							result.Data = new {idTask = parentTask};
						}
					}
					catch (Exception ex)
					{
						//error parsing the 
					}

					return result;
				}

				case GetAQTaskDocument:
				{
					var document = ProjectTaskController.GetAQTaskDocument(ActionParameters.GetInt("IdTask"));
					return new ProcessActionResult
					{
						Data = new {document},
						Status = true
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