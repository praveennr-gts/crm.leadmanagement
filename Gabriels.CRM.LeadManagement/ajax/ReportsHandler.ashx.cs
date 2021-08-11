using CsvHelper;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Reports;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.ModuleContainer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.Common.Authorization;
using LeadManagement.Utilities;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for ReportsHandler
	/// </summary>
	public class ReportsHandler : AjaxHandler, IReadOnlySessionState
	{
		internal const string ViewAll = "ViewAll";

		private const string Detail = "Detail";
		private const string RunReport = "RunReport";
		private const string RunReportAction = "RunReportAction";
		private const string GetWidgetsConfigurations = "GetWidgetsConfigurations";
		private const string GetWidgetData = "GetWidgetData";
		private const string ToCsv = "ToCSV";
		private const string LogTemplateEvent = "LogTemplateEvent";
		private static readonly Dictionary<string, Type> MultiSelectParameters = new Dictionary<string, Type>
		{
			{ "IdAgent", typeof(StringValue)},
			{ "IdContactStatus",  typeof(IntValue)},
			{ "IdContactType",  typeof(IntValue)},
			{ "IdLeadType", typeof(IntValue)}
		};
		public ITemplateEventBL TemplateEventBL { get; set; }
		public IReportsBL ReportsBL { get; set; }
		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			string returnValue;
			switch (action)
			{
				case LogTemplateEvent:
				{
					var idEventType = ActionParameters.GetInt("IdEventType");
					var idTemplate = ActionParameters.GetInt("IdTemplate");

					await TemplateEventBL.LogTemplateEventAsync(idEventType, idTemplate);

					return new ProcessActionResult
					{
						Status = true
					};

				}
				case ViewAll:
				{
					var reports = await ReportsBL.GetReportsAsync();
					return new ProcessActionResult
					{
						Status = true,
						Data = new {reports = reports.ToList() }
					};
				}

				case Detail:
				{
					var reportData = ReportController.GetReportConfigById(ActionParameters.GetInt("IdReport"));
					return new ProcessActionResult
					{
						Status = true,
						Data = new {report = reportData}
					};
				}

				case RunReport:
				{
					try
					{
						var idReport = ActionParameters.GetInt("IdReport");
						ExceptionLogger.LogInfo(new CRMException($"RunReport {idReport}"));

						// add permission support to view reports for all agents
						if (ActionParameters.Exists("IdAgent"))
						{
							List<StringValue> idagents = (List<StringValue>)LeadManagementHelper.Deserialize(ActionParameters.GetString("IdAgent", "[]"),
								typeof(List<StringValue>)) ?? null;
							if ((idagents == null || idagents.Count == 0 || idagents.FirstOrDefault(s => String.IsNullOrEmpty(s.Value)) != null) &&
							    !AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewReportsAllAgents }))
							{
								throw new AuthorizationException();
							}

						}

						//null option is passed to view reports for all designers
						if (ActionParameters.Exists("IdDesigner") &&
						    ActionParameters.GetObject("IdDesigner") == null &&
						    !AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewReportsAllDesigners }))
						{
							throw new AuthorizationException();
						}

						//var rd = ReportController.RunReport(idReport, ActionParameters);

							//null option is passed to view reports for all designers
							if (ActionParameters.Exists("IdDesigner") &&
								ActionParameters.GetObject("IdDesigner") == null &&
								!AuthorizationManager.UserHasPermissions(new[] { PermissionKey.ViewReportsAllDesigners }))
							{
								throw new AuthorizationException();
							}


							var config = await ReportsBL.GetReportConfigByIdAsync(idReport);
							if (config.IdReport <= 0) return null;

							var parameterList =
								config.StoredProcedureParams.Where(
									s => s != "" || s != "IdAccount" || s != "IdAccountGroup" || s != "IdUser").
									ToArray();

							var sqlParameter = new SqlParameter();
							var sqlParameterList = new List<SqlParameter>();

							if (parameterList.Length > 0)
							{
								foreach (var parameter in parameterList.Where(p => !string.IsNullOrWhiteSpace(p)))
								{
									try
									{

										if (!MultiSelectParameters.ContainsKey(parameter))
										{
											sqlParameter = new SqlParameter(parameter, ActionParameters.GetObject(parameter));
											sqlParameterList.Add(sqlParameter);
										}

										if (MultiSelectParameters[parameter] == typeof(IntValue))
										{
											var intValueListParameters = (List<IntValue>)LeadManagementHelper.Deserialize(
												ActionParameters.GetString(parameter, "[]"), typeof(List<IntValue>));
											var intDataTableParameters = intValueListParameters != null ? LeadManagementHelper.ConvertToDataTable(intValueListParameters) : null;
											sqlParameter = new SqlParameter(parameter, intDataTableParameters) { SqlDbType = SqlDbType.Structured };
											sqlParameterList.Add(sqlParameter);
										}

										if (MultiSelectParameters[parameter] == typeof(StringValue))
										{
											var stringValueListParameters = (List<StringValue>)LeadManagementHelper.Deserialize(
												ActionParameters.GetString(parameter, "[]"), typeof(List<StringValue>));
											var stringDataTableParameters = stringValueListParameters != null ? LeadManagementHelper.ConvertToDataTable(stringValueListParameters) : null;
											sqlParameter = new SqlParameter(parameter, stringDataTableParameters) { SqlDbType = SqlDbType.Structured };
											sqlParameterList.Add(sqlParameter);
										}
									}
									catch (Exception ex)
									{
										ExceptionLogger.LogException(new CRMException("GetProcedureParameter", ex));
									}
								}
							}


							var rd2 = ReportsBL.RunReportAsync(config.StoredProcedureName, sqlParameterList);
							
							return new ProcessActionResult
						{
							Data = new {reportData = rd2},
							Message = rd2.DataRows.Count > 0 ? string.Empty : "No Report Data",
							Status = true
						};
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"RunReport {LeadManagementHelper.Serialize(ActionParameters.GetParameters())}", ex));

						var message = ex is AuthorizationException
							? "User has no permissions to view report."
							: "Server error. Please contact techsupport.";
						return new ProcessActionResult
						{
							Status = false,
							Message = message
						};
					}
				}

				case RunReportAction:
				{
					var statusActionReport = ReportController.RunReportAction(
						ActionParameters.GetString("action"),
						ActionParameters.GetString("id"));
					return new ProcessActionResult
					{
						Data = null,
						Status = statusActionReport
					};
				}

				case GetWidgetsConfigurations:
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

					var configs = await ReportsBL.GetWidgetsConfigurationsAsync(type);
					return new ProcessActionResult
					{
						Status = true,
						Data = new {widgetConfigs = configs.ToArray()}
					};
				}

				case GetWidgetData:
				{
					var keys = ActionParameters.GetAllKeys().ToList();
					var idChartWidget = ActionParameters.GetInt("IdChartWidget");
					var dictionary = keys.Where(T => T.ToUpper() != "IDCHARTWIDGET").Select(T =>
							string.IsNullOrEmpty(ActionParameters.GetString(T)) ? null : ActionParameters.GetString(T))
						.ToDictionary(key => key, value => value);

					var data = await ReportsBL.GetWidgetDataAsync(idChartWidget, dictionary);
					var dataKvp = data.Select(t =>
						new KeyValuePair<string, int>(t.DisplayName + " " + t.DisplayValue, t.DisplayValue));
					return new ProcessActionResult
					{
						Status = data != null,
						Data = data == null ? null : new {widgetData = dataKvp.ToArray()}
					};
				}

				case ToCsv:
				{
					var idReport = ActionParameters.GetInt("IdReport");
					try
					{
						var rd = ReportController.RunReport(idReport, ActionParameters);
						var columns = rd.Columns;
						var rows = rd.DataRows;
						var writer = new StringWriter();
						var csv = new CsvWriter(writer, CultureInfo.CurrentCulture);
						foreach (var col in columns)
						{
							csv.WriteField(col);
						}

						csv.NextRecord();

						string emptyTagsAndSpaceEntity = @"<[^>]+>|&nbsp;";						
						Regex regexClean = new Regex(emptyTagsAndSpaceEntity, RegexOptions.Compiled);
						
						foreach (var row in rows)
						{
							foreach (var col in columns)
							{
								csv.WriteField(row.ContainsKey(col)
									? regexClean.Replace(row[col], string.Empty).Trim()
									: string.Empty);
							}

							csv.NextRecord();
						}

						returnValue = writer.ToString();
					}
					catch (Exception ex)
					{
						ExceptionLogger.LogException(new CRMException(
							$"ToCSV {LeadManagementHelper.Serialize(ActionParameters.GetParameters())}", ex));
						returnValue = string.Empty;
					}

					break;
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}

			returnValue = returnValue.Trim();

			if (string.Equals(action, ToCsv, StringComparison.OrdinalIgnoreCase))
			{
				var timezoneBL = Container.Resolve<ITimeZoneBL>();
				var attachment = string.Format("attachment; filename=report-{0}.csv",
					timezoneBL.ConvertDateTimeToString(
						timezoneBL.ConvertToLocalDateTime(DateTime.Now,
							AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy"));
				HttpContext.Current.Response.Clear();
				HttpContext.Current.Response.ClearHeaders();
				HttpContext.Current.Response.ClearContent();
				HttpContext.Current.Response.AddHeader("content-disposition", attachment);
				HttpContext.Current.Response.ContentType = "text/csv";
				HttpContext.Current.Response.AddHeader("Pragma", "public");
				HttpContext.Current.Response.Write(returnValue);
				HttpContext.Current.Response.End();
			}

			HttpContext.Current.Response.Write(returnValue);

			if (!HttpContext.Current.Response.IsClientConnected)
			{
				return new ProcessActionResult
				{
					Status = false,
					Message = "Error Processing Reports - Client is not connected."
				};
			}

			return new ProcessActionResult
			{
				Status = false,
				Message = "Error Processing Reports."
			};
		}

		//private static List<StringValue> GetIntProcedureParameter(string ParameterName, ActionParams ActionParameters)
		//{
		//	try
		//	{

		//		if (!MultiSelectParameters.ContainsKey(ParameterName))
		//		{
		//			return new SqlParameter(ParameterName, ActionParameters.GetObject(ParameterName));
		//		}

		//		Type paramType = MultiSelectParameters[ParameterName];
		//		if (paramType == typeof(StringValue))
		//		{
		//			List<StringValue> parameterValue = (List<StringValue>)LeadManagementHelper.Deserialize(ActionParameters.GetString(ParameterName, "[]"),
		//				typeof(List<StringValue>)) ?? null;
		//			DataTable dtParameter = parameterValue != null ? LeadManagementHelper.ConvertToDataTable<StringValue>(parameterValue) : null;
		//			return new SqlParameter(ParameterName, dtParameter) { SqlDbType = SqlDbType.Structured };
		//		}
		//		else if (paramType == typeof(IntValue))
		//		{
		//			List<IntValue> parameterValue = (List<IntValue>)LeadManagementHelper.Deserialize(ActionParameters.GetString(ParameterName, "[]"),
		//				typeof(List<IntValue>)) ?? null;

		//			DataTable dtParameter = parameterValue != null ? LeadManagementHelper.ConvertToDataTable<IntValue>(parameterValue) : null;
		//			return new SqlParameter(ParameterName, dtParameter) { SqlDbType = SqlDbType.Structured };

		//		}

		//	}
		//	catch (Exception ex)
		//	{
		//		ExceptionLogger.LogException(new CRMException("GetProcedureParameter", ex));
		//		return null;
		//	}
		//	return new SqlParameter(ParameterName, null);

		//}
	}
}