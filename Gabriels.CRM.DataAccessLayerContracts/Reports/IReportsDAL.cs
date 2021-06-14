using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Reports;

namespace Gabriels.CRM.DataAccessLayerContracts.Reports
{
	public interface IReportsDAL
	{
		Task<IEnumerable<ReportConfigInfo>> GetReportsAsync(int idAppUserContext);

		Task<IEnumerable<WidgetConfigInfo>> GetWidgetsConfigurationsAsync(int idAccount, int idAccountGroup,
			string idAgent, string type = null);

		Task<IEnumerable<WidgetDataInfo>> GetWidgetDataAsync(int idChartWidget, int idAppUserContext,
			int? idStatusOption = null, int? idTaskType = null);
	}
}
