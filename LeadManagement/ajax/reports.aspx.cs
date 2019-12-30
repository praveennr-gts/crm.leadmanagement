using CsvHelper;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.ModuleContainer;
using System;
using System.IO;
using System.Text.RegularExpressions;

namespace LeadManagement.Includes.ajax
{
	public class Reports : BaseAjaxPage
	{
		protected void Page_Load(object Sender, EventArgs E)
		{
			var returnValue = string.Empty;
			ProcessActionResult result;

			switch (Action)
			{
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

				case PageAction.Detail:
				{
					var reportData = ReportController.GetReportConfigById(ActionParameters.GetInt("IdReport"));
					result = new ProcessActionResult
					{
						Status = true, Data = new {report = reportData}
					};
					returnValue = LeadManagementHelper.Serialize(result);
					break;
				}

				case PageAction.RunReport:
				{
					ProcessActionResult actionResult;
					try
					{
						var idReport = ActionParameters.GetInt("IdReport");
						var rd = ReportController.RunReport(idReport, ActionParameters);

						actionResult = new ProcessActionResult
						{
							Data = new {reportData = rd},
							Message = rd.DataRows.Count > 0 ? string.Empty : "No Report Data",
							Status = true
						};
					}
					catch (Exception ex)
					{
						var message = "Server error. Please contact techsupport.";
						if (ex is AuthorizationException)
						{
							message = "User has no permissions to view report.";
						}

						actionResult = new ProcessActionResult
						{
							Status = false,
							Message = message
						};
						ExceptionLogger.LogException(new CRMException(
							$"RunReport {LeadManagementHelper.Serialize(ActionParameters)}", ex));
					}

					returnValue = LeadManagementHelper.Serialize(actionResult);
					break;
				}

				case PageAction.RunReportAction:
				{
					var statusActionReport = ReportController.RunReportAction(
						ActionParameters.GetString("action"),
						ActionParameters.GetString("id"));
					var actionResult = new ProcessActionResult
					{
						Data = null, Status = statusActionReport
					};
					returnValue = LeadManagementHelper.Serialize(actionResult);
					break;
				}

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
								csv.WriteField(row.ContainsKey(c)
									? Regex.Replace(row[c], @"<[^>]+>|&nbsp;", string.Empty).Trim()
									: string.Empty);
							}

							csv.NextRecord();
						}

						returnValue = strWriter.ToString();
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"ToCSV {LeadManagementHelper.Serialize(ActionParameters)}", ex));
						returnValue = string.Empty;
					}

					break;
				}

				case PageAction.GetWidgetsConfigurations:
				{
					var idTaskType = !string.IsNullOrEmpty(ActionParameters.GetString("IdTaskType"))
						? ActionParameters.GetString("IdTaskType")
						: null;

					string type = null;
					//pmp
					if (idTaskType != null)
					{
						if (Convert.ToInt16(idTaskType) == 2)
						{
							type = "AOD";
						}
						else if (Convert.ToInt16(idTaskType) == 3)
						{
							type = "PropertyMarketingPackages";
						}
					}

					var configs = ReportController.GetWidgetsConfigurations(type);
					returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
					{
						Status = true,
						Data = new {widgetConfigs = configs.ToArray()}
					});
					break;
				}

				case PageAction.GetWidgetData:
				{
					var data = ReportController.GetWidgetData(ActionParameters);
					returnValue = LeadManagementHelper.Serialize(new ProcessActionResult
					{
						Status = data != null,
						Data = data == null ? null : new {widgetData = data.ToArray()}
					});
					break;
				}
			}

			if (!Response.IsClientConnected)
			{
				return;
			}

			returnValue = returnValue.Trim();

			if (Action == PageAction.ToCSV)
			{
				var timezoneBL = Container.Resolve<ITimeZoneBL>();
				var attachment = string.Format("attachment; filename=report-{0}.csv",
					timezoneBL.ConvertDateTimeToString(
						timezoneBL.ConvertToLocalDateTime(DateTime.Now,
							AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy"));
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