using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Reports;

namespace Gabriels.CRM.BusinessLayer.Reports
{
	public interface IReportsBL
	{
		Task<IEnumerable<ReportConfig>> GetReportsAsync();
		Task<IEnumerable<WidgetConfig>> GetWidgetsConfigurationsAsync(string type = null);

		Task<IEnumerable<WidgetData>> GetWidgetDataAsync(int idChartWidget,
			Dictionary<string, string> dictionary = null);

		Task<ReportConfig> GetReportConfigByIdAsync(int idReport);

		ReportData RunReport(string procedureName, List<SqlParameter> sqlParameterList);

		Task<bool> RunReportActionAsync(string idObject, string action);

		Dictionary<string, Type> GetMultiSelectParameters();
	}
}
