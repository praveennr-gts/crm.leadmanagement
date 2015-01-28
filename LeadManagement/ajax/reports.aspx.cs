using System;
using System.Collections;
using System.Collections.Generic;
using Gabriels.CRM.LeadManagement;


namespace LeadManagement.Includes.ajax
{
    public class Reports : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            bool sendNotification = false;
            ProcessActionResult result;
            switch (Action)
            {
                #region ViewAll
                case PageAction.ViewAll://TODO: refactor to return ProcessActionResult
                { 
                    List<ReportConfig> reports = curLoginUser.GetReports();
                    result = new ProcessActionResult{Status=true, Data = new {report=reports}};
                    returnValue = LeadManagementHelper.Serialize(result);
                    break;

                }
                #endregion
               
                #region Detail
                case PageAction.Detail://TODO: refactor to return ProcessActionResult
                    {
                        ReportConfig reportData = curLoginUser.GetReportConfigById(ActionParameters.GetInt("IdReport"));
                        result = new ProcessActionResult { Status = true, Data = new { report = reportData } };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion

                #region RunReport
                case PageAction.RunReport:
                    {
                        ProcessActionResult actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
            }

            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);
            returnValue = returnValue.Trim();

            //if (Action == PageAction.ToCSV)
            //{
            //    string attachment = String.Format("attachment; filename=report-{0}.csv", DateTime.Now.ToShortDateString());
            //    Response.Clear();
            //    Response.ClearHeaders();
            //    Response.ClearContent();
            //    Response.AddHeader("content-disposition", attachment);
            //    Response.ContentType = "text/csv";
            //    Response.AddHeader("Pragma", "public");
            //}

            
            Response.Write(returnValue);
        }
        }
    }
