using System;
using Gabriels.CRM.LeadManagement;
using System.Collections.Generic;
using System.Linq;
namespace LeadManagement.Includes.ajax
{
    public class projects : BaseAjaxPage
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
                        List<ProjectTask> projects = curLoginUser.GetProjectTasks(ActionParameters.GetString("IdListing"));
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { projects = projects }, Status = true });
                        break;

                    }
                case PageAction.GetProjectSubtasks:
                    {
                        List<ProjectTask> subtasks = ProjectTaskController.GetProjectSubTasks(ActionParameters.GetInt("IdTask"));
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { subtasks = subtasks }, Status = true });
                        break;
                    }
                #endregion
                #region AddProjectTask,AddProjectSubmission,UpdateProjectTask,UpdateProjectSubmission
                case PageAction.AddProjectTask:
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
                        ProjectTask project = ProjectTaskController.GetProjectTaskDetail(ActionParameters.GetInt("IdTask"));                       
                        List<ProjectSubmission> submissions = ProjectTaskController.GetProjectSubmissions(ActionParameters.GetInt("IdTask"));                       

                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { project = project, submissions = submissions }, Status = true });
                        break;
                    }
                #endregion
                #region GetProjectConfig
                case PageAction.GetProjectStatus:
                    {
                        List<KeyValuePair<int, string>> projectStatus = ProjectTaskController.GetProjectStatus(curLoginUser.IdAccountGroup, curLoginUser.IdAccount); 
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Data = new { projectStatus = projectStatus }, Status = true });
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