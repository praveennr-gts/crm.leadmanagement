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
                #region AddProjectTask,AddProjectSubmission,UpdateProjectTask,UpdateProjectSubmission
                case PageAction.AddProjectTask:
                case PageAction.AddAEProjectTask:
                case PageAction.AddProjectSubmission:
                case PageAction.UpdateProjectTask:
                case PageAction.UpdateProjectSubmission:
                case PageAction.CompleteProjectTask:
                    {
                        actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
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
                case PageAction.ViewAllUsers:
                    {
                        List<AppUserInfo> users = curLoginUser.GetProjectUsers(); 
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { users = users }, Status = true });
                        break;
                    }

                #endregion
                #region  Detail
                case PageAction.Detail:
                    {
                        ProjectTask project = ProjectTaskController.GetProjectTaskDetail(ActionParameters.GetInt("IdTask"), curLoginUser.IdAppUser);                       
                        List<ProjectSubmission> submissions = ProjectTaskController.GetProjectSubmissions(ActionParameters.GetInt("IdTask"), curLoginUser.IdAppUser);
                        List<TaskTransition> transitions = ProjectTaskController.GetTaskTransitions(ActionParameters.GetInt("IdTask"), curLoginUser.IdAppUser);
                        //transitions.Add(new TaskTransition(1, 1, "Start Progress", "StartAEProjectProgress", "{ \"name\" : \"Start Progress\",\"action\" : \"startProgress\", \"id\" : \"btn_action_startprogress\", \"color\" :  \"blue\", \"icon\" : \"icon-play\" }"));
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
                            Status = stat
                        });

                        break;
                    }
                #endregion
                #region GetProjectStatus
                case PageAction.GetProjectStatus:
                    {
                        List<KeyValuePair<int, string>> projectStatus = ProjectTaskController.GetProjectStatus(curLoginUser.IdAppUser); 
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
                    

            }
            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}