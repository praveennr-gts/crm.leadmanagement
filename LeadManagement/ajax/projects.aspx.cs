using Gabriels.CRM.BusinessLayer.PropertyMarketingPackage;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;

namespace LeadManagement.Includes.ajax
{
	public class Projects : BaseAjaxPage
	{
		public IPropertyMarketingPackageBL PropertyMarketingPackageBL { get; set; }

		protected override void OnLoad(EventArgs e)
		{
			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
			{
				var currentUser = AuthenticationManager.CurrentUser;

				base.OnLoad(e);
				var returnValue = string.Empty;
				bool status;
				ProcessActionResult actionResult;

				switch (Action)
				{
					case PageAction.ViewAll:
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
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Data = new {projects = tasks}, Status = true
							});
						}
						else
						{
							var projects = ProjectTaskController.GetProjectTasks(idTaskTypeGroup,
								ActionParameters.GetString("IdTaskType"),
								ActionParameters.GetString("IdListing"),
								ActionParameters.GetIntOrNull("Status"),
								excludeClosedTasks);
							returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Data = new {projects}, Status = true
							});
						}

						break;
					}

					case PageAction.GetTaskPropertyWebsiteDomain:
					{
						var dedicatedDomain = ProjectTaskController.GetTaskPropertyWebsiteDomain(
							ActionParameters.GetInt("IdTask"));
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {DedicatedDomain = dedicatedDomain}, Status = true
						});
						break;
					}

					case PageAction.PMPGetDesigners:
					{
						var designers = ProjectTaskController.PMPGetDesigners();
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {designers}, Status = true
						});
						break;
					}

					case PageAction.PMPGetAvailabilityStatuses:
					{
						var availabilityStatus = ProjectTaskController.PMPGetAvailabilityStatuses();
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {availabilityStatus}, Status = true
						});
						break;
					}

					case PageAction.PMPGetServices:
					{
						var pmpServices = ProjectTaskController.PMPGetServices();
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {pmpServices}, Status = true
						});
						break;
					}

					case PageAction.PMPGetDesignerAvailabilityStatus:
					{
						var idAvailabilityStatus = ProjectTaskController.PMPGetDesignerAvailabilityStatus();
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {idAvailabilityStatus}, Status = true
						});
						break;
					}

					case PageAction.PMPSetDesignerAvailabilityStatus:
					{
						var newIdAvailabilityStatus = ActionParameters.GetInt("IdAvailabilityStatus");
						var updatedIdAvailabilityStatus = ProjectTaskController.PMPSetDesignerAvailabilityStatus(
							newIdAvailabilityStatus);
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {updatedIdAvailabilityStatus}, Status = true
						});
						break;
					}

					case PageAction.GetProjectSubtasks:
					{
						var subTasks = ProjectTaskController.GetProjectSubTasks(
							ActionParameters.GetInt("IdTask"),
							currentUser.IdAppUser);
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {subtasks = subTasks}, Status = true
						});
						break;
					}

					case PageAction.GetPackageUploadPdfs:
					{
						var uploads = ProjectTaskController.GetPackageUploadPdfs(
							ActionParameters.GetInt("IdTask"),
							currentUser.IdAppUser);
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {uploads}, Status = true
						});
						break;
					}

					case PageAction.AssignAQTaskForReview:
					{
						status = ProjectTaskController.AssignAQTaskForReview(
							ActionParameters.GetInt("IdTask"),
							ActionParameters.GetInt("IdTransition"));

						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = !status ? "Assign AQ Task For Review Error" : string.Empty,
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.CancelAQTask:
					{
						status = ProjectTaskController.CancelAQTask(
							ActionParameters.GetInt("IdTask"),
							ActionParameters.GetInt("IdTransition"));

						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = !status ? "Cancel AQ Task Error" : string.Empty,
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.ApproveAQTask:
					{
						status = ProjectTaskController.ApproveAQTask(
							ActionParameters.GetInt("IdTask"),
							ActionParameters.GetInt("IdTransition"));

						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = !status ? "Approve AQ Task Error" : string.Empty,
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.UpdateProjectTask:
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
						actionResult = new ProcessActionResult()
						{
							Status = status,
							Message = !status ? "Error Updating Project Task" : string.Empty,
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.AddProjectSubmissionPM:
					{
						status = ProjectTaskController.AddProjectSubmissionPM(
									ActionParameters.GetInt("IdTask"),
									ActionParameters.GetInt("IdTransition"),
									ActionParameters.GetString("Comments"),
									ActionParameters.GetString("AttachmentUrl"),
									ActionParameters.GetString("AttachmentName"),
									ActionParameters.GetInt("TimeSpent"),
									ActionParameters.GetIntOrNull("IsFinal")) > 0;

						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = !status ? "Error Adding Project Submission" : string.Empty,
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.AddAEProjectTask:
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
						actionResult = new ProcessActionResult
						{
							Status = idTask > 0,
							Message = idTask < 0 ? "Error Adding AE Project Task" : string.Empty,
							Data = new {IdTask = idTask}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.AddProjectTask:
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
						actionResult = new ProcessActionResult
						{
							Status = idTask > 0,
							Message = idTask < 0 ? "Error Adding Project Task" : string.Empty,
							Data = new {IdTask = idTask}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.AddProjectSubmission:
					{
						status = ProjectTaskController.AddProjectSubmission(
									ActionParameters.GetInt("IdTask"),
									ActionParameters.GetString("Comments"),
									ActionParameters.GetString("AttachmentUrl"),
									ActionParameters.GetString("AttachmentName")) > 0;
						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = !status ? "Error Adding Project Submission" : string.Empty,
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.CompleteWithTimePM:
					{
						status = ProjectTaskController.CompleteWithTimePM(
							ActionParameters.GetInt("IdTask"),
							ActionParameters.GetInt("IdTransition"),
							ActionParameters.GetString("Comments"),
							ActionParameters.GetInt("TimeSpent"));
						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = !status ? "Error Completing Project" : string.Empty,
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.UpdateProjectSubmission:
					{
						status = ProjectTaskController.UpdateProjectSubmission(
							ActionParameters.GetInt("IdSubmission"),
							ActionParameters.GetString("Comments"));
						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = !status ? "Error Updating Project Submission" : string.Empty,
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.CompleteAEProject:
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
						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = !status ? "Error Completing AE Project Task" : string.Empty,
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.CompleteAODTask:
					{
						status = ProjectTaskController.CompleteAODTask(
							ActionParameters.GetInt("IdTask"),
							ActionParameters.GetInt("IdTransition"),
							ActionParameters.GetString("Comments"),
							ActionParameters.GetInt("TimeSpent"));
						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = !status ? "Error Completing AOD Task" : string.Empty,
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.RejectAODTask:
					{
						status = ProjectTaskController.RejectAODTask(ActionParameters.GetInt("IdTask"));

						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = !status ? "Error Rejecting AODTask" : string.Empty,
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.AcceptRequestPM:
					{
						status = ProjectTaskController.AcceptRequestPM(ActionParameters.GetInt("IdTask"),
							ActionParameters.GetInt("IdTransition"));
						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = !status ? "Error Accepting PM Request" : string.Empty,
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.RejectRequestPM:
					{
						status = ProjectTaskController.RejectRequestPM(ActionParameters.GetInt("IdTask"));
						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = !status ? "Error Rejecting PM Request" : string.Empty,
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.CancelPM:
					{
						status = ProjectTaskController.CancelRequestPM(
							ActionParameters.GetInt("IdTask"),
							ActionParameters.GetInt("IdTransition"));
						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = !status ? "Error Canceling PM Request" : string.Empty,
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.ClosePM:
					{
						status = ProjectTaskController.CloseRequestPM(ActionParameters.GetInt("IdTask"),
							ActionParameters.GetInt("IdTransition"));

						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = !status ? "Error Closing PM Request" : string.Empty,
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.ReassignPM:
					{
						if (ActionParameters.GetInt("Assignee") > 0)
						{
							status = ProjectTaskController.ReAssignTaskPM(
								ActionParameters.GetInt("IdTask"),
								ActionParameters.GetInt("Assignee"));

							actionResult = new ProcessActionResult
							{
								Status = status,
								Message = !status ? "Reassign Error" : string.Empty,
								Data = null
							};
						}
						else
						{
							actionResult = new ProcessActionResult
							{
								Status = false,
								Message = string.Empty
							};
						}

						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.AddAssistantAvailability:
					{
						status = ProjectTaskController.AddAssistantAvailability(
							ActionParameters.GetInt("IsRepeating"),
							ActionParameters.GetInt("RepeatType"),
							ActionParameters.GetString("StartDate"),
							ActionParameters.GetString("EndDate"),
							ActionParameters.Exists("IdAvailabilityType")
								? ActionParameters.GetInt("IdAvailabilityType")
								: 0);
						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = status ? "Availability has been set" : "Error setting availability"
						};

						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.ImportToListingDocumentsPM:
					{
						status = ProjectTaskController.ImportToListingDocumentsPM(
									ActionParameters.GetInt("IdTask"),
									ActionParameters.GetInt("IdTransition")) > 0;
						actionResult = new ProcessActionResult
						{
							Status = status,
							Message = !status ? "Error Importing to Listing Documents" : string.Empty,
							Data = null
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.DeleteProjectTask:
					{
						var message = ProjectTaskController.DeleteProjectTask(
							ActionParameters.GetInt("IdTask"));
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Status = message == "Success", Message = message
						});
						break;
					}

					case PageAction.GetAEProjectUsers:
					{
						var users = ProjectTaskController.GetAEAppUsers();
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {users}, Status = true
						});
						break;
					}

					// Transitions - called on manager page to generate view related list of actions - menu action in each row
					case PageAction.GetTransitions:
					{
						var transitions = ProjectTaskController.GetTaskTransitions(
							ActionParameters.GetInt("IdTask"),
							ActionParameters.GetString("view"));
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {transitions}, Status = true
						});
						break;
					}

					case PageAction.Detail:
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

						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {project, submissions, transitions},
							Status = true
						});
						break;
					}

					case PageAction.DeleteProjectAttachment:
					{
						status = ProjectTaskController.DeleteProjectAttachments(
							ActionParameters.GetInt("IdTask"),
							ActionParameters.GetIntOrNull("IdSubmission"),
							ActionParameters.GetString("IdAttachments"));
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Status = status
						});
						break;
					}

					case PageAction.RequestChange:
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

						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = null,
							Status = stat,
							Message = stat ? "Success" : "Error"
						});
						break;
					}

					case PageAction.ApproveTask:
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

						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = null,
							Status = stat,
							Message = stat ? "Success" : "Error"
						});
						break;
					}

					case PageAction.TransitionTask:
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

						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = null,
							Status = stat,
							Message = stat ? "Success" : "Error"
						});
						break;
					}

					case PageAction.GetProjectStatus:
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

						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {projectStatus}, Status = true
						});
						break;
					}

					// Custom Task Types : GetAETaskType, GetAODTaskType
					case PageAction.GetAETaskType:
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
						actionResult = new ProcessActionResult
						{
							Status = true, Data = new {aeTaskTypes = result}
						};
						returnValue = LeadManagementHelper.Serialize(actionResult);
						break;
					}

					case PageAction.GetAODTaskType:
					{
						var aodTaskType = ProjectTaskController.GetAODTaskType();
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {aodTaskType}, Status = true
						});
						break;
					}

					case PageAction.AddProjectTasks:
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

						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Status = allStatus,
							Message = (allStatus) ? string.Empty : "Error adding tasks",
							Data = new {tasksCreated = createdTasks}
						});
						break;
					}

					case PageAction.GetAvailableAssistants:
					{
						var taskRequests = (List<AODTaskRequest>) LeadManagementHelper.Deserialize(
							ActionParameters.GetString("aodRequests"), typeof(List<AODTaskRequest>));
						var assistants = ProjectTaskController.GetAvailableAssistants(taskRequests);
						returnValue = LeadManagementHelper.Serialize(
							new ProcessActionResult
							{
								Data = new {availableAssistants = assistants},
								Status = true
							});
						break;
					}

					case PageAction.GetAllAssistants:
					{
						var assistants = ProjectTaskController.GetAllAssistants();
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {assistants}, Status = true
						});
						break;
					}

					case PageAction.GetAssistantAvailabilityCalendarAdminView:
					{
						var assistantAvailability = ProjectTaskController.GetAssistantAvailabilityCalendarAdminView();
						var assistants = ProjectTaskController.GetAllAssistants();
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {assistantAvailability, assistants},
							Status = true
						});
						break;
					}

					case PageAction.GetAODTaskStatus:
					{
						var aodTaskStatus = ProjectTaskController.GetAODTaskStatus();
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {aodTaskStatus}, Status = true
						});
						break;
					}

					case PageAction.GetAODCalendar:
					{
						var myAODAvailEvents = ProjectTaskController.AODAssistantAvailabilityCalendar();
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {aodevents = myAODAvailEvents.ToArray()},
							Status = true
						});
						break;
					}

					case PageAction.DeleteAssistantAvailability:
					{
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Status = ProjectTaskController.DeleteAssistantAvailability(
								ActionParameters.GetInt("IdAvailability"))
						});
						break;
					}

					case PageAction.UpdateAssistantAvailability:
					{
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Status = ProjectTaskController.UpdateAssistantAvailability(
								ActionParameters.GetInt("IdAvailability"),
								ActionParameters.GetString("startDate"),
								ActionParameters.GetString("endDate"))
						});
						break;
					}

					case PageAction.GetPackageExtraOptions:
					{
						var opts = ProjectTaskController.PMP_ExtraOptions();
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {extraOptions = opts.ToArray()},
							Status = true
						});
						break;
					}

					case PageAction.GetPMPackages:
					{
						var packages = ProjectTaskController.PMP_GetPackages();
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {packages = packages.ToArray()},
							Status = true
						});
						break;
					}

					case PageAction.GetListingHasPackageRequest:
					{
						var hasPackage = ProjectTaskController.PMP_GetListingHasPackageRequest(
							ActionParameters.GetString("IdListing"));
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {hasPackage},
							Status = true
						});
						break;
					}

					case PageAction.CheckIfListingHasAcceptedPackageRequest:
					{
						var hasAcceptedPackage = await PropertyMarketingPackageBL
							.CheckIfListingHasAcceptedPackageRequest(
								ActionParameters.GetString("IdListing"));

						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {hasAcceptedPackage},
							Status = true
						});
						break;
					}

					case PageAction.CreateALaCarteRequest:
					{
						var result = new ProcessActionResult
						{
							Status = false, Message = "Error Creating Property Marketing Services Request", Data = null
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

						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.CreatePMPackageRequest:
					{
						var result = new ProcessActionResult
						{
							Status = false, Message = "Error Creating Property Marketing Package", Data = null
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

						returnValue = LeadManagementHelper.Serialize(result);
						break;
					}

					case PageAction.GetAQTaskDocument:
					{
						var document = ProjectTaskController.GetAQTaskDocument(ActionParameters.GetInt("IdTask"));
						returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {document},
							Status = true
						});
						break;
					}
				}

				if (!Response.IsClientConnected)
				{
					return;
				}

				// TODO: enable for loader testing and then remove it!
				// Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);

				returnValue = returnValue.Trim();
				Response.Write(returnValue);
			}));
		}
	}
}