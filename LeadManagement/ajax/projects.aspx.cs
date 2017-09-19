using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Timers;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;


namespace LeadManagement.Includes.ajax
{
    public class projects  : BaseAjaxPage
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            String returnValue = "";
            ProcessActionResult actionResult;
            switch (Action)
            {
                #region ViewAll, GetProjectSubtasks             
                case PageAction.ViewAll:
                    {
                        if (ActionParameters.Exists("IdTaskType") && ActionParameters.GetInt("IdTaskType") > 0 )
                        {
                            List<ProjectTask> projects = curLoginUser.GetProjectTasks(ActionParameters.GetInt("IdTaskType"), ActionParameters.GetString("IdListing"));                           
                            returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { projects = projects }, Status = true });
                            
                        }
                        else
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized request");
                        }
                        break;

                    }
                case PageAction.GetProjectSubtasks:
                    {
                        List<ProjectTask> subtasks = ProjectTaskController.GetProjectSubTasks(ActionParameters.GetInt("IdTask"), curLoginUser.IdAppUser);
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { subtasks = subtasks }, Status = true });
                        break;
                    }
                #endregion
                #region AddProjectTask,AddProjectSubmission,UpdateProjectTask,UpdateProjectSubmission,AddAssistantAvailability,AddAODProjectTask
                case PageAction.AddAEProjectTask:                
                case PageAction.AddProjectSubmission:
                case PageAction.UpdateProjectTask:
                case PageAction.UpdateProjectSubmission:
                case PageAction.CompleteAEProject:
                case PageAction.CompleteAODTask:
                case PageAction.AddAssistantAvailability:
                case PageAction.AddProjectTask:
                case PageAction.RejectAODTask:
                    
                    {
                        actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(actionResult);                  
                        break;
                    }
                #endregion
                #region Reassign
                case PageAction.Reassign:                
                    {
                        //validate assignee
                        if(ActionParameters.GetInt("Assignee") > 0){
                            actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        }else{
                            actionResult = new ProcessActionResult { Status = false, Message = "" };
                        }
                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion
                #region DeleteProjectTask
                case PageAction.DeleteProjectTask:
                    {
                        string message = curLoginUser.DeleteProjectTask(ActionParameters.GetInt("IdTask"));
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = (message=="Success"), Message = message});
                        break;
                    }
                #endregion
                #region GetAppUsers
                case PageAction.GetAEProjectUsers:
                    {
                        List<AppUserInfo> users = curLoginUser.GetAEProjectUsers(); 
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { users = users }, Status = true });
                        break;
                    }

                #endregion
                #region Transitions - called on manager page to generate view related list of actions - menu action in each row
                case PageAction.GetTransitions:
                    {
                        List<TaskTransition> transitions = curLoginUser.GetTaskTransitions(ActionParameters.GetInt("IdTask"), ActionParameters.GetString("view"));
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
                        {
                            Data = new
                            {
                                transitions = transitions
                            },
                            Status = true
                        });
                        break;
                        
                    }
                #endregion
                #region  Detail
                case PageAction.Detail:
                    {
                        ProjectTask project = curLoginUser.GetProjectTaskDetail(ActionParameters.GetInt("IdTask"));                       
                        List<ProjectSubmission> submissions = curLoginUser.GetProjectSubmissions(ActionParameters.GetInt("IdTask"));
                        List<TaskTransition> transitions = curLoginUser.GetTaskTransitions(ActionParameters.GetInt("IdTask"));

                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new {
                            project = project,
                            submissions = submissions,
                            transitions = transitions
                        }, Status = true });
                        break;
                    }
                #endregion
                #region TransitionTask
                case PageAction.TransitionTask:
                    {
                        bool stat = false;
                        if (ActionParameters.Exists("IdTask") &&
                            ActionParameters.GetInt("IdTask") > 0 &&
                            ActionParameters.Exists("IdTransition") &&
                            ActionParameters.GetInt("IdTransition") > 0) {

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
                        List<KeyValuePair<int, string>> projectStatus = curLoginUser.GetProjectStatus(); 
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { projectStatus = projectStatus }, Status = true });
                        break;
                    }
                #endregion
                #region Custom Task Types : GetAETaskType, GetAODTaskType
                case PageAction.GetAETaskType:
                    {

                        List<AETaskType> aeconfig = curLoginUser.GetAETaskType();
                        var result = aeconfig.GroupBy(p => p.GroupName,
                                p => new { Key = p.Name, Value = p.IdTaskType },
                                (key, g) => new {
                                    group = key,
                                    type = g.ToList()
                                }
                               );
                        actionResult = new ProcessActionResult { Status = true, Data = new { aeTaskTypes = result } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                
                case PageAction.GetAODTaskType:
                {
                    List<AODTaskType> aodTaskType = curLoginUser.GetAODTaskType();
                    returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { aodTaskType = aodTaskType }, Status = true });
                    break;
                }

                #endregion
                #region AddProjectTasks
                case PageAction.AddProjectTasks:
                    {
                        //todo - move it to projecttaskcontroller and change the call to transactional
                        bool allstatus = false;
                        List<ProjectTask> tasks = (List<ProjectTask>)ActionParameters.GetJSONParsed("tasks", typeof(List<ProjectTask>));
                        
                        //for aod task check if assignee is not provided
                        if(!tasks.Any(T =>  T.Assignee == 0)){
                            List<int> createdTasks = curLoginUser.AddProjectTasks(tasks);
                            if (createdTasks != null)
                            {
                                allstatus = true;
                                
                            }
                            returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = allstatus, Message = (allstatus) ? "" : "Error adding tasks", Data = new { tasksCreated = createdTasks } });

                        }
                        else
                        {
                            returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = false, Message = (allstatus) ? "" : "Error adding tasks" });

                        }
                        break;
                        
                    }
                #endregion
                #region GetAvailableAssistant
                case PageAction.GetAvailableAssistants:
                    {
                        //string start = ActionParameters.GetString("starttime");
                        //string end = ActionParameters.GetString("endtime");
                        
                        List<AODTaskRequest> taskRequests = (List<AODTaskRequest>)LeadManagementHelper.Deserialize(ActionParameters.GetString("aodRequests"), typeof(List<AODTaskRequest>));
                        List<AODAssistant> assistants = curLoginUser.GetAvalableAssistants(taskRequests);

                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { availableAssistants = assistants }, Status = true });
                        break;
                    }
                #endregion

                #region GetAllAssistants 
                case PageAction.GetAllAssistants:
                    {
                        List<KeyValuePair<int, string>> assistants = curLoginUser.GetAllAssistants();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { assistants = assistants }, Status = true });
                        break;
                    }
                #endregion
                #region GetAssistantAvailabilityCalendarAdminView 
                case PageAction.GetAssistantAvailabilityCalendarAdminView:
                    {
                        List<AODAssistantAvailability> availability = curLoginUser.GetAssistantAvailabilityCalendarAdminView();
                        List<KeyValuePair<int, string>> assistants = curLoginUser.GetAllAssistants();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { assistantAvailability = availability, assistants = assistants }, Status = true });
                        break;
                    }

                #endregion

                #region GetAODTaskStatus
                case PageAction.GetAODTaskStatus:
                    {
                        List<KeyValuePair<int, string>> aodTaskStatus = ProjectTaskController.GetAODTaskStatus();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { aodTaskStatus = aodTaskStatus }, Status = true });
                        break;
                    }
                #endregion
                #region GetAODCalendar
                case PageAction.GetAODCalendar:
                    {
                        List<AODAssistantAvailability> myAODAvailEvents = curLoginUser.AODAssistantAvailabilityCalendar();
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { aodevents = myAODAvailEvents.ToArray() }, Status = true });
                        break;
                    }
                #endregion
                #region DeleteAssistantAvailability, UpdateAssistantAvailability
                case PageAction.DeleteAssistantAvailability:
                {
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult {Status = ProjectTaskController.DeleteAssistantAvailability(ActionParameters.GetInt("IdAvailability")) });
                        break;
                    }
                #endregion
                #region UpdateAssistantAvailability
                case PageAction.UpdateAssistantAvailability:
                    {
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = ProjectTaskController.UpdateAssistantAvailability(ActionParameters.GetInt("IdAvailability"), ActionParameters.GetString("startDate"), ActionParameters.GetString("endDate") ) });
                        break;
                    }
                #endregion

                #region CreatePMPackageRequest
                case PageAction.CreatePMPackageRequest:
                    {
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = true, Message = "Success Creating Property Marketing Package", Data = new {idPMPackage = 123 } });
                        break;

                    }
                    #endregion


            }
            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}