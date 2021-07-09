using System.Collections.Generic;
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
	}
}
