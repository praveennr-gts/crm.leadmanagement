using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Reports;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Reports;

namespace Gabriels.CRM.DataAccessLayer.Reports
{
	public class ReportsDAL:  BaseDataAccessLayer, IReportsDAL
	{
		public ReportsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<ReportConfigInfo>> GetReportsAsync(int idAppUserContext)
		{
			return await QueryAsync<ReportConfigInfo>("usp_Report_GetReports",
				new {IdAppUserContext = idAppUserContext});
		}

		public async Task<IEnumerable<WidgetConfigInfo>> GetWidgetsConfigurationsAsync(int idAccount, int idAccountGroup, string idAgent, string type = null)
		{
			return await QueryAsync<WidgetConfigInfo>("usp_CRM_GetChartWidgetConfiguration", new
			{
				IdAccount = idAccount,
				IdAccountGroup = idAccountGroup,
				IdAgent = idAgent,
				Type = type
			});
		}

		public async Task<IEnumerable<WidgetDataInfo>> GetWidgetDataAsync(int idChartWidget, int idAppUserContext, int? idStatusOption = null, int? idTaskType = null)
		{
			var procedure = await QueryFirstOrDefaultAsync<string>("usp_CRM_GetChartWidgetConfigurationById", new { IdChartWidget = idChartWidget });
			return await QueryAsync<WidgetDataInfo>(procedure, new
			{
				IdAppUserContext = idAppUserContext,
				IdStatusOption = idStatusOption,
				IdTaskType = idTaskType
			});
		}
	}
}
