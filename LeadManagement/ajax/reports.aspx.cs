using System;
using System.IO;
using System.Text.RegularExpressions;
using CsvHelper;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.ModuleContainer;
using Gabriels.CRM.Common.Logging;

namespace LeadManagement.Includes.ajax
{
	public class Reports : BaseAjaxPage
	{
		protected void Page_Load(object Sender, EventArgs E)
		{
			var returnValue = "";
			ProcessActionResult result;

			switch (Action)
			{
				#region ViewAll

				case PageAction.ViewAll:
				{
					result = new ProcessActionResult
					{
						Status = true, 
						Data = new
						{
							reports = ReportController.GetReports()
						}
					};

					returnValue = LeadManagementHelper.Serialize(result);
					break;
				}

				#endregion

				#region Detail

				case PageAction.Detail:
				{
					var reportData = ReportController.GetReportConfigById(ActionParameters.GetInt("IdReport"));
					result = new ProcessActionResult {Status = true, Data = new {report = reportData}};
					returnValue = LeadManagementHelper.Serialize(result);
					break;
				}

				#endregion

				#region RunReport

				case PageAction.RunReport:
				{
                        var actionResult = new ProcessActionResult();
                        try
                        {
                            var idReport = ActionParameters.GetInt("IdReport");
                            var rd = ReportController.RunReport(idReport, ActionParameters);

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

                           
                        }catch(Exception ex)
                        {
                            string message = "Error retrieving report. Please contact techsupport.";
                            if (ex is AuthorizationException)
                            {
                                message = "User has no permissions to view report.";
                            }
                            actionResult = new ProcessActionResult
                            {
                                Status = false,
                                Message = message
                            };
                            ExceptionLogger.LogException(
                                new CRMException(String.Format("RunReport {0}", LeadManagementHelper.Serialize(ActionParameters)), ex));
                        }
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
				}

				#endregion

				#region RunReportAction

				case PageAction.RunReportAction:
				{
					var statusActionReport = ReportController.RunReportAction(ActionParameters.GetString("action"),
						ActionParameters.GetString("id"));

					var actionResult = new ProcessActionResult {Data = null, Status = statusActionReport};
					returnValue = LeadManagementHelper.Serialize(actionResult);

					break;
				}

				#endregion

				#region ToCSV

				case PageAction.ToCSV:
				{
					var idReport = ActionParameters.GetInt("IdReport");
					try
					{
						var rd = ReportController.RunReport(idReport, ActionParameters);

						var columns = rd.Columns;
						var rows = rd.DataRows;

						var strWriter = new StringWriter();
						var csv = new CsvWriter(strWriter);
						foreach (var c in columns)
						{
							csv.WriteField(c);
						}
						csv.NextRecord();
						foreach (var row in rows)
						{
							foreach (var c in columns)
							{
								csv.WriteField(row.ContainsKey(c) ? Regex.Replace(row[c], @"<[^>]+>|&nbsp;", "").Trim() : "");
							}
							csv.NextRecord();
						}
						returnValue = strWriter.ToString();
					}
					catch (Exception)
                    {
                        returnValue = "";
					}
					break;
				}

				#endregion

				#region GetWidgetsConfigurations

				case PageAction.GetWidgetsConfigurations:
				{
					var idTaskType = String.IsNullOrEmpty(ActionParameters.GetString("IdTaskType"))
						? null
						: ActionParameters.GetString("IdTaskType");

					string type = null;
					//pmp
					if (idTaskType != null )
                            if (Convert.ToInt16(idTaskType) == 2)
                                type = "AOD";
                            else if (Convert.ToInt16(idTaskType) == 3)
                                type = "PropertyMarketingPackages";
                            

                        var configs = ReportController.GetWidgetsConfigurations(type);

					returnValue =
						LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Status = true,
							Data = new { widgetConfigs = configs.ToArray() }
						});

					break;
				}

				#endregion

				#region GetWidgetData

				case PageAction.GetWidgetData:
				{
					var data = ReportController.GetWidgetData(ActionParameters);
					returnValue =
						LeadManagementHelper.Serialize(new ProcessActionResult
						{
							Status = data != null,
							Data = data == null ? null : new {widgetData = data.ToArray()}
						});

					break;
				}
				#endregion
			}

			if (!Response.IsClientConnected) 
				return;

			returnValue = returnValue.Trim();

			if (Action == PageAction.ToCSV)
			{
				var timezoneBL = Container.Resolve<ITimeZoneBL>();
				var attachment = String.Format("attachment; filename=report-{0}.csv", timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(DateTime.Now, AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy"));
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