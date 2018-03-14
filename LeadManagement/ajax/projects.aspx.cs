using System;
using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.LeadManagement;
using System.Collections;
using System.Net;

namespace LeadManagement.Includes.ajax
{
	public  class Projects : BaseAjaxPage
	{
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			var returnValue = "";
			ProcessActionResult actionResult;

			switch (Action)
			{
                #region ViewAll             

                case PageAction.ViewAll: 
				{   
                    //we should not allow render projectmanager without idtasktype or tasktypegroup passed
                 
                    int? idtasktypegroup = ActionParameters.GetIntOrNull("IdTaskTypeGroup");
                    bool excludeClosedTasks = ActionParameters.GetBoolorNull("excludeClosedTasks").GetValueOrDefault();
                        if (idtasktypegroup == 4)
                        {
                           
                            List<AQTask> tasks = ProjectTaskController.GetAQTasks(curLoginUser.IdAppUser, 
                                ActionParameters.GetInt("IdDocumentType"),
                                ActionParameters.GetIntOrNull("IdOffice"),
                                ActionParameters.GetIntOrNull("Status"), 
                                excludeClosedTasks,
                                ActionParameters.GetString("OfficeState"));
                            returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { projects = tasks }, Status = true });
                        }
                        else
                        {

                            List<ProjectTask> projects = curLoginUser.GetProjectTasks(idtasktypegroup, ActionParameters.GetString("IdTaskType"), ActionParameters.GetString("IdListing"), ActionParameters.GetIntOrNull("Status"), excludeClosedTasks);
                            returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { projects }, Status = true });
                        }
					break;
				}

                #endregion

                #region  GetTaskPropertyWebsiteDomain

                case PageAction.GetTaskPropertyWebsiteDomain:
                    {

                        string DedicatedDomain = curLoginUser.GetTaskPropertyWebsiteDomain(ActionParameters.GetInt("IdTask"));
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { DedicatedDomain }, Status = true });
                        break;                     
                    }

                #endregion

                #region PMPGetDesigners             

                case PageAction.PMPGetDesigners:
                    {
                        
                        List<PMPDesigner> designers = curLoginUser.PMPGetDesigners();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { designers }, Status = true });
                        break;
                    }

                #endregion

                #region PMPGetAvailabilityStatuses             

                case PageAction.PMPGetAvailabilityStatuses:
                    {
                        
                        List<PMPAvaialability> availabilityStatus = curLoginUser.PMPGetAvailabilityStatuses();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { availabilityStatus }, Status = true });
                        break;
                    }

                #endregion

                #region PMPGetServices             

                case PageAction.PMPGetServices :
                    {
                        List<PMPService> pmpServices = curLoginUser.PMPGetServices();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { pmpServices }, Status = true });
                        break;
                    }

				#endregion


				#region PMPGetDesignerAvailabilityStatus             

				case PageAction.PMPGetDesignerAvailabilityStatus:
				{
					var idAvailabilityStatus = curLoginUser.PMPGetDesignerAvailabilityStatus();
					returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { idAvailabilityStatus }, Status = true });
					break;
				}

				#endregion

				#region PMPSetDesignerAvailabilityStatus             

				case PageAction.PMPSetDesignerAvailabilityStatus:
				{
					var newIdAvailabilityStatus = ActionParameters.GetInt("IdAvailabilityStatus");
					var updatedIdAvailabilityStatus = curLoginUser.PMPSetDesignerAvailabilityStatus(newIdAvailabilityStatus);

					returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { updatedIdAvailabilityStatus }, Status = true });
					break;
				}

				#endregion


				#region GetProjectSubtasks             

				case PageAction.GetProjectSubtasks:
				{
					List<ProjectTask> subtasks = ProjectTaskController.GetProjectSubTasks(ActionParameters.GetInt("IdTask"),
						curLoginUser.IdAppUser);
					returnValue = LeadManagementHelper.Serialize(new ProcessActionResult {Data = new {subtasks}, Status = true});
					break;
				}

                #endregion

                #region GetPackageUploadPdfs             

                case PageAction.GetPackageUploadPdfs:
                    {
                        List<Attachment> uploads = ProjectTaskController.GetPackageUploadPdfs(ActionParameters.GetInt("IdTask"),
                            curLoginUser.IdAppUser);
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { uploads }, Status = true });
                        break;
                    }

                #endregion


                #region AddApprovalTaskPrint

                case PageAction.AddApprovalTaskPrint:
                    {
                        //add validation

                        var idtask = ProjectTaskController.AddApprovalTaskPrint(
                            curLoginUser.IdAppUser, 
                            ActionParameters.GetString("IdListing"),
                            ActionParameters.GetString("OrderTitle"),
                            ActionParameters.GetString("OrderDescription"),
                            ActionParameters.GetString("FileType"),
                            ActionParameters.GetInt("NumberOfPages"),
                            ActionParameters.GetString("DueDate"),
                            ActionParameters.GetString("IdDocumentTemplate"),
                            ActionParameters.GetInt("IdDocumentType"),
                            ActionParameters.GetString("DocumentName"),
                            ActionParameters.GetString("DocumentContent"),
                            ActionParameters.GetString("DocumentMetaData"),
                            ActionParameters.GetString("Address"));

                        actionResult = new ProcessActionResult { Status = idtask > 0, Data = new { idTask = idtask } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion

                #region AddProjectTask,AddProjectSubmission,UpdateProjectTask,UpdateProjectSubmission,AddAssistantAvailability,AddAODProjectTask

                case PageAction.AddAEProjectTask:
				case PageAction.AddProjectSubmission:
                case PageAction.AddProjectSubmissionPM:
                case PageAction.UpdateProjectTask:
				case PageAction.UpdateProjectSubmission:
				case PageAction.CompleteAEProject:
				case PageAction.CompleteAODTask:
				case PageAction.AddAssistantAvailability:
				case PageAction.AddProjectTask:
				case PageAction.RejectAODTask:
                case PageAction.AcceptRequestPM:
				case PageAction.RejectRequestPM:
                case PageAction.ClosePM:
                case PageAction.CancelPM:
                case PageAction.CompleteWithTimePM:
                case PageAction.ImportToListingDocumentsPM:
                case PageAction.ApproveAQTask:
                case PageAction.CancelAQTask:
                case PageAction.AssignAQTaskForReview:               
                {
					actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
					returnValue = LeadManagementHelper.Serialize(actionResult);
					break;
				}

				#endregion

				#region Reassign

				case PageAction.Reassign:
                case PageAction.ReassignPM:
				{
					// validate assignee
					actionResult = ActionParameters.GetInt("Assignee") > 0 
									? curLoginUser.ProcessAction(Action, ActionParameters) 
									: new ProcessActionResult {Status = false, Message = ""};

					returnValue = LeadManagementHelper.Serialize(actionResult);
					break;
				}

				#endregion

				#region DeleteProjectTask

				case PageAction.DeleteProjectTask:
				{
					string message = curLoginUser.DeleteProjectTask(ActionParameters.GetInt("IdTask"));
					returnValue =
						LeadManagementHelper.Serialize(new ProcessActionResult { Status = message == "Success", Message = message });
					break;
				}

				#endregion

				#region GetAppUsers

				case PageAction.GetAEProjectUsers:
				{
					List<AppUserInfo> users = curLoginUser.GetAEProjectUsers();
					returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { users }, Status = true });
					break;
				}

				#endregion

				#region Transitions - called on manager page to generate view related list of actions - menu action in each row

				case PageAction.GetTransitions:
				{
					List<TaskTransition> transitions = curLoginUser.GetTaskTransitions(ActionParameters.GetInt("IdTask"),
						ActionParameters.GetString("view"));
					returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { transitions }, Status = true });
					break;

				}

				#endregion

				#region  Detail

				case PageAction.Detail:
				{
                   
                    List<ProjectSubmission> submissions = new List<Gabriels.CRM.LeadManagement.ProjectSubmission>();
                    List<TaskTransition> transitions = new List<Gabriels.CRM.LeadManagement.TaskTransition>();

                    ProjectTask project = curLoginUser.GetProjectTaskDetail(ActionParameters.GetInt("IdTask"));
                    //we get transitions and submissions only for enabled or parent project
                    if (project.IdParentTask == 0 || project.Active)
                    {
                        transitions = curLoginUser.GetTaskTransitions(ActionParameters.GetInt("IdTask"));                           
                        
                    }
                    if (project.Active)
                    {
                        submissions = curLoginUser.GetProjectSubmissions(ActionParameters.GetInt("IdTask"));                        
                    }                  

                    returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
					{
						Data = new
						{
							project,
							submissions,
							transitions
						},
						Status = true
					});
					break;
				}

                #endregion
                #region  DeleteProjectAttachment
                case PageAction.DeleteProjectAttachment:
                    {
                        bool status = ProjectTaskController.DeleteProjectAttachments(curLoginUser.IdAppUser, ActionParameters.GetInt("IdTask"), ActionParameters.GetIntOrNull("IdSubmission"), ActionParameters.GetString("IdAttachments"));
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
                        {
                            Status = status
                        });
                        break;
                    }

                #endregion
                    
                #region TransitionTask

                case PageAction.TransitionTask:
				{
					var stat = false;
					if (ActionParameters.Exists("IdTask") &&
					    ActionParameters.GetInt("IdTask") > 0 &&
					    ActionParameters.Exists("IdTransition") &&
					    ActionParameters.GetInt("IdTransition") > 0)
					{
						stat = curLoginUser.TransitionTask(ActionParameters.GetInt("IdTask"), ActionParameters.GetInt("IdTransition"));
					}

					returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
					{
						Data = null,
						Status = stat,
						Message = stat ? "Success" : "Error"
					});

					break;
				}

				#endregion

				#region GetProjectStatus

				case PageAction.GetProjectStatus:
				{
					List<KeyValuePair<int, string>> projectStatus = new List<KeyValuePair<int, string>>();
					string IdTaskType = String.IsNullOrEmpty(ActionParameters.GetString("IdTaskType"))
						? null
						: ActionParameters.GetString("IdTaskType");

                        if (IdTaskType != null && Convert.ToInt16(IdTaskType) == 3) //pmp
                        {
                            projectStatus = curLoginUser.GetPMPProjectStatus();
                        }
                        else if (IdTaskType != null && Convert.ToInt16(IdTaskType) == 4) //aq
                        {
                            projectStatus = ProjectTaskController.GetAQProjectStatus(curLoginUser.IdAppUser);
                        }
                        else
                        {
                            projectStatus = curLoginUser.GetProjectStatus(IdTaskType);
                        }

					returnValue = LeadManagementHelper.Serialize(new ProcessActionResult {Data = new {projectStatus}, Status = true});

					break;
				}

				#endregion

				#region Custom Task Types : GetAETaskType, GetAODTaskType

				case PageAction.GetAETaskType:
				{

					List<AETaskType> aeconfig = AEProjectController.GetAETaskType();
					var result = aeconfig.GroupBy(p => p.GroupName,
						p => new {Key = p.Name, Value = p.IdTaskType},
						(key, g) => new
						{
							group = key,
							type = g.ToList()
						}
						);
					actionResult = new ProcessActionResult {Status = true, Data = new {aeTaskTypes = result}};
					returnValue = LeadManagementHelper.Serialize(actionResult);
					break;
				}

				case PageAction.GetAODTaskType:
				{
					List<AODTaskType> aodTaskType = curLoginUser.GetAODTaskType();
					returnValue =
						LeadManagementHelper.Serialize(new ProcessActionResult {Data = new {aodTaskType = aodTaskType}, Status = true});
					break;
				}

                #endregion


                #region AddProjectTasks

                case PageAction.AddProjectTasks:
				{
					// TODO: move it to projecttaskcontroller and change the call to transactional
					var allstatus = false;
					var tasks = (List<ProjectTask>) ActionParameters.GetJSONParsed("tasks", typeof(List<ProjectTask>));

					// for aod task check if assignee is not provided
					//if (tasks.All(T => T.Assignee != 0))
					//{
						List<int> createdTasks = curLoginUser.AddProjectTasks(tasks);
						if (createdTasks != null)
						{
							allstatus = true;

						}
						returnValue =
							LeadManagementHelper.Serialize(new ProcessActionResult
							{
								Status = allstatus,
								Message = (allstatus) ? "" : "Error adding tasks",
								Data = new {tasksCreated = createdTasks}
							});

					//}
					//else
					//{
					//	returnValue =
					//		LeadManagementHelper.Serialize(new ProcessActionResult
					//		{
					//			Status = false,
					//			Message = (allstatus) ? "" : "Error adding tasks"
					//		});

					//}
					break;

				}

				#endregion

				#region GetAvailableAssistant

				case PageAction.GetAvailableAssistants:
				{
					var taskRequests = (List<AODTaskRequest>)LeadManagementHelper.Deserialize(ActionParameters.GetString("aodRequests"), typeof(List<AODTaskRequest>));
					var assistants = curLoginUser.GetAvalableAssistants(taskRequests);

					returnValue =
						LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new {availableAssistants = assistants},
							Status = true
						});
					break;
				}

				#endregion

				#region GetAllAssistants 

				case PageAction.GetAllAssistants:
				{
					var assistants = curLoginUser.GetAllAssistants();
					returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { assistants}, Status = true });
					break;
				}

				#endregion

				#region GetAssistantAvailabilityCalendarAdminView 

				case PageAction.GetAssistantAvailabilityCalendarAdminView:
				{
					var assistantAvailability = curLoginUser.GetAssistantAvailabilityCalendarAdminView();
					var assistants = curLoginUser.GetAllAssistants();
					
					returnValue =
						LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new { assistantAvailability, assistants },
							Status = true
						});
					break;
				}

				#endregion

				#region GetAODTaskStatus

				case PageAction.GetAODTaskStatus:
				{
					List<KeyValuePair<int, string>> aodTaskStatus = ProjectTaskController.GetAODTaskStatus();
					returnValue =
						LeadManagementHelper.Serialize(new ProcessActionResult {Data = new {aodTaskStatus = aodTaskStatus}, Status = true});
					break;
				}

				#endregion

				#region GetAODCalendar

				case PageAction.GetAODCalendar:
				{
					var myAODAvailEvents = curLoginUser.AODAssistantAvailabilityCalendar();
					returnValue =
						LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Data = new { aodevents = myAODAvailEvents.ToArray() },
							Status = true
						});
					break;
				}

				#endregion

				#region DeleteAssistantAvailability, UpdateAssistantAvailability

				case PageAction.DeleteAssistantAvailability:
				{
					returnValue =
						LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Status = ProjectTaskController.DeleteAssistantAvailability(ActionParameters.GetInt("IdAvailability"))
						});
					break;
				}

				#endregion

				#region UpdateAssistantAvailability

				case PageAction.UpdateAssistantAvailability:
				{
					returnValue =
						LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Status =
								ProjectTaskController.UpdateAssistantAvailability(ActionParameters.GetInt("IdAvailability"),
									ActionParameters.GetString("startDate"), ActionParameters.GetString("endDate"))
						});
					break;
				}

                #endregion

                #region GetPackageExtraOptions
                case PageAction.GetPackageExtraOptions:
                    {
                        List<PMPExtraOption> opts = curLoginUser.GetPackageExtraOptions();
                        returnValue =
                            LeadManagementHelper.Serialize(new ProcessActionResult
                            {
                                Data = new { extraOptions = opts.ToArray() },
                                Status = true
                            });
                        break;
                    }
                #endregion

                #region GetPMPackages
                case PageAction.GetPMPackages:
                    {
                        List<PMPackage> pkgs = curLoginUser.GetPMPackages();
                        returnValue =
                            LeadManagementHelper.Serialize(new ProcessActionResult
                            {
                                Data = new { packages = pkgs.ToArray() },
                                Status = true
                            });
                        break;
                    }
                #endregion

                #region GetListingHasPackageRequest
                case PageAction.GetListingHasPackageRequest:
                    {
                        bool hasPackage = curLoginUser.GetListingHasPackageRequest(ActionParameters.GetString("IdListing"));
                        returnValue =
                            LeadManagementHelper.Serialize(new ProcessActionResult
                            {
                                Data = new { hasPackage },
                                Status = true
                            });
                        break;
                    }
                #endregion

                #region CreateALaCarteRequest
                case PageAction.CreateALaCarteRequest:
                    {
                        ProcessActionResult result = new ProcessActionResult { Status = false, Message = "Error Creating Property Marketing Services Request", Data = null };
                        try
                        {
                            var servicesRequestData = (Dictionary<string, object>)ActionParameters.GetJSONParsed("servicesRequestData", typeof(Dictionary<string, object>));
                            int assignee = Convert.ToInt32(servicesRequestData["designerId"]);
                          
                            string idlisting = "";
                            if (servicesRequestData.ContainsKey("idListing"))
                                idlisting = Convert.ToString(servicesRequestData["idListing"]);

                            string address = "";
                            if (servicesRequestData.ContainsKey("address"))
                                address = Convert.ToString(servicesRequestData["address"]);
                            
                            string price = "";
                            if (servicesRequestData.ContainsKey("price"))
                                price = Convert.ToString(servicesRequestData["price"]);

                           

                            int[] services = new int[] { };
                            if (servicesRequestData.ContainsKey("servicesArray"))
                            {
                                services = ((IEnumerable)servicesRequestData["servicesArray"]).Cast<object>()
                                 .Select(x => Convert.ToInt32(x))
                                 .ToArray();
                            }


                            int parentTask = curLoginUser.CreateALaCarteRequest(
                                idlisting,
                                address,
                                assignee,
                                String.Join(",", services)
                                );

                            if (parentTask > 0)
                            {
                                result.Status = true;
                                result.Message = "Success Creating Property Marketing Services Request";
                                result.Data = new { idTask = parentTask };
                            }

                        }
                        catch (Exception ex)
                        {
                            //error parsing the 
                        }
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion

                #region CreatePMPackageRequest

                case PageAction.CreatePMPackageRequest:
				{
                        ProcessActionResult result = new ProcessActionResult { Status = false, Message = "Error Creating Property Marketing Package", Data = null };
                        try
                        {
                            var pmpRequestData = (Dictionary<string, object>)ActionParameters.GetJSONParsed("packageRequestData", typeof(Dictionary<string, object>));
                            int assignee = Convert.ToInt32(pmpRequestData["designerId"]);
                            int packageId = Convert.ToInt32(pmpRequestData["packageId"]);

                            string notes = "";
                            if (pmpRequestData.ContainsKey("notes"))
                                notes = Convert.ToString(pmpRequestData["notes"]);

                            string idlisting = "";
                            if (pmpRequestData.ContainsKey("idListing"))
                                idlisting = Convert.ToString(pmpRequestData["idListing"]);

                            string address = "";
                            if (pmpRequestData.ContainsKey("address"))
                                address = Convert.ToString(pmpRequestData["address"]);

                            string customUrl = "";
                            if (pmpRequestData.ContainsKey("customUrl"))
                                customUrl = Convert.ToString(pmpRequestData["customUrl"]);

                            string price = "";
                            if (pmpRequestData.ContainsKey("price"))
                                price = Convert.ToString(pmpRequestData["price"]);

                            int brochurePrice = 0;
                            if (pmpRequestData.ContainsKey("brochurePrice"))
                                brochurePrice = (Convert.ToString(pmpRequestData["brochurePrice"]) !="" )? 1:0 ;

                            int colistingAgent = 0;
                            if (pmpRequestData.ContainsKey("colistingAgent"))
                                colistingAgent = (Convert.ToString(pmpRequestData["colistingAgent"]) != "") ? 1 : 0;

                            string[] photos = new string[] { };
                            if (pmpRequestData.ContainsKey("photos"))
                            {
                                photos = ((IEnumerable)pmpRequestData["photos"]).Cast<Object>()
                                 .Select(x => x.ToString())
                                 .ToArray();
                            }

                            int[] extraoptions = new int[] { };
                            if (pmpRequestData.ContainsKey("extraOptions"))
                            {
                                extraoptions = ((IEnumerable)pmpRequestData["extraOptions"]).Cast<object>()
                                 .Select(x => Convert.ToInt32(x))
                                 .ToArray();
                            }


                            int parentTask = curLoginUser.AddPMPRequestTask(packageId, 
                                assignee, 
                                idlisting, 
                                address, 
                                notes, String.Join(",", extraoptions), 
                                string.Join(",", photos), 
                                customUrl, 
                                colistingAgent, 
                                brochurePrice);

                            if (parentTask > 0)
                            {
                                result.Status = true;
                                result.Message = "Success Creating Property Marketing Package";
                                result.Data = new { idTask = parentTask };
                            }                          
                          
                        }
                        catch(Exception ex)
                        {
                           //error parsing the 
                        }
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;

				}

                #endregion

                #region GetAQTaskDocument
                case PageAction.GetAQTaskDocument:
                    {
                        var document = ProjectTaskController.GetAQTaskDocument(ActionParameters.GetInt("IdTask"));
                        returnValue =
                            LeadManagementHelper.Serialize(new ProcessActionResult
                            {
                                Data = new { document  },
                                Status = true
                            });
                        break;
                    }
                    #endregion


            }

            if (!Response.IsClientConnected) 
				return;
			
			// TODO: enable for loader testing and then remove it!
			// Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);

			returnValue = returnValue.Trim();
			Response.Write(returnValue);
		}
	}
}