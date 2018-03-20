using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web;
using CsvHelper;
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
                case PageAction.ViewAll:
                { 
                    List<ReportConfig> reports = ReportController.GetReports();
                    result = new ProcessActionResult{Status=true, Data = new {reports=reports}};
                    returnValue = LeadManagementHelper.Serialize(result);
                    break;

                }
                #endregion
               
                #region Detail
                case PageAction.Detail:
                    {
                        ReportConfig reportData = ReportController.GetReportConfigById(ActionParameters.GetInt("IdReport"));
                        result = new ProcessActionResult { Status = true, Data = new { report = reportData } };
                        returnValue = LeadManagementHelper.Serialize(result);
                        break;
                    }
                #endregion

                case PageAction.RunReport:
                    {
                        ProcessActionResult actionResult = new ProcessActionResult();
                        int IdReport = ActionParameters.GetInt("IdReport");
                        //ActionParams actionParams = new ActionParams(Request.QueryString);
                        ReportData rd = ReportController.RunReport(IdReport, ActionParameters);
                        if (rd == null)
                        {
                            actionResult = new ProcessActionResult { Data = null, Message = "No report", Status = false };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }
                        if (rd.DataRows.Count > 0)
                        {
                            actionResult = new ProcessActionResult { Data = new { reportData = rd }, Message = "", Status = true };
                        }
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #region RunReportAction

                case PageAction.RunReportAction:
	            {
						var statusActionReport = ReportController.RunReportAction(ActionParameters.GetString("action"), ActionParameters.GetString("id"));
						ProcessActionResult actionResult = new ProcessActionResult { Data = null, Status = statusActionReport };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.ToCSV:
                    {
                        ProcessActionResult actionResult = new ProcessActionResult();                            
                        int IdReport = ActionParameters.GetInt("IdReport");
                        ActionParams actionParams = new ActionParams(Request.QueryString);
                        try
                        {
                            ReportData rd = ReportController.RunReport(IdReport, actionParams);

                            string[] columns = rd.Columns;
                            List<Dictionary<string, string>> rows = rd.DataRows;

                            StringWriter strWriter = new StringWriter();
                            var csv = new CsvWriter(strWriter);
                            foreach (string c in columns)
                            {
                                csv.WriteField(c);
                            }
                            csv.NextRecord();
                            foreach (Dictionary<string, string> row in rows)
                            {
                                foreach (string c in columns)
                                {
                                    csv.WriteField(row.ContainsKey(c) ? Regex.Replace(row[c], @"<[^>]+>|&nbsp;", "").Trim() : "");
                                }
                                csv.NextRecord();
                            }
                            returnValue = strWriter.ToString();
                        }catch(Exception ex)
                        {
                            returnValue = "";
                        }                     
                        break;
                    }
                #endregion
                
                    

                #region GetWidgetsConfigurations
                case PageAction.GetWidgetsConfigurations:
                    {
                        string IdTaskType = String.IsNullOrEmpty(ActionParameters.GetString("IdTaskType")) ? null : ActionParameters.GetString("IdTaskType");
                        string Type = null;
                        if (IdTaskType != null && Convert.ToInt16(IdTaskType) == 3)//pmp
                        {
                            Type = "PropertyMarketingPackages";
                        }
                       
                        List<WidgetConfig> configs = ReportController.GetWidgetsConfigurations(Type);
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult{Status=true, Data=new {widgetConfigs = configs.ToArray()}});
                        break;
                    }
                case PageAction.GetWidgetData:
                    {
                        List<KeyValuePair<string, int> > data = ReportController.GetWidgetData(ActionParameters);
                        returnValue = LeadManagementHelper.Serialize(new ProcessActionResult { Status = data != null, Data = data==null? null:new { widgetData = data.ToArray()  } });
                        break;
                    }
                #endregion
            }

            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);
            returnValue = returnValue.Trim();

            if (Action == PageAction.ToCSV)
            {
                string attachment = String.Format("attachment; filename=report-{0}.csv", DateTime.Now.ToShortDateString());
                Response.Clear();
                Response.ClearHeaders();
                Response.ClearContent();
                Response.AddHeader("content-disposition", attachment);
                Response.ContentType = "text/csv";
                Response.AddHeader("Pragma", "public");
            }

            
            Response.Write(returnValue);
        }
        }
    }
