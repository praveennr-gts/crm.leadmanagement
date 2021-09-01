using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Reports;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Reports;
using Gabriels.CRM.LeadCore.Utilities;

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

		public async Task<WidgetConfigInfo> GetChartWidgetStoredProcedureByIdAsync(int idChartWidget)
		{
			return await QueryFirstOrDefaultAsync<WidgetConfigInfo>("usp_CRM_GetChartWidgetConfigurationById", new { IdChartWidget = idChartWidget });
		}

		public async Task<IEnumerable<WidgetDataInfo>> GetWidgetDataAsync(string storedProcedure,
			Dictionary<string, string> dictionary = null)
		{
			return await QueryAsyncUsingDynamicParameter<WidgetDataInfo>(storedProcedure, dictionary);
		}

		public async Task<ReportConfigInfo> GetReportConfigByIdAsync(int idReport)
		{
			return await QueryFirstOrDefaultAsync<ReportConfigInfo>("usp_Report_GetReportById", new
			{
				IdReport = idReport
			});
		}

		public DataSet RunReportAsync(string procedureName, List<SqlParameter> sqlParameterList, int idAccount, int idAccountGroup, int idAppUserContext)
		{

			// make sure to remove null TVPs
			sqlParameterList.RemoveAll(p => p.SqlDbType == SqlDbType.Structured && p.Value == null);

			sqlParameterList.Add(new SqlParameter("IdAccount", idAccount));
			sqlParameterList.Add(new SqlParameter("IdAccountGroup", idAccountGroup));
			sqlParameterList.Add(new SqlParameter("IdAppUserContext", idAppUserContext));

			DataSet reportData = DbHelperSQL.RunProcedure(procedureName, sqlParameterList.ToArray(), "ReportData");
			
			return reportData;
		}

		public async Task<int> RunReportActionAsync(string idObject, string action)
		{
			return await ExecuteAsync("usp_Report_ProcessReportAction", new 
			{ 
				IdObject = idObject,
				Action = action
			});
		}
	}
}
