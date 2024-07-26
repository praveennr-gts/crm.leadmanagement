using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Reports;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Reports;

namespace Gabriels.CRM.BusinessLayer.Reports
{
	public class ReportsBL: BaseBL, IReportsBL
	{
		private readonly IReportsDAL _reportsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		private static readonly Dictionary<string, Type> MultiSelectParameters = new Dictionary<string, Type>
		{
			{"IdAgent", typeof(StringValue)},
			{"IdContactStatus", typeof(IntValue)},
			{"IdContactType", typeof(IntValue)},
			{"IdLeadType", typeof(IntValue)},
			{"IdDealType", typeof(IntValue)},
			{"CustomerIdContactStatus", typeof(IntValue)},
			{"LeadIdContactStatus", typeof(IntValue)}
		};

		public ReportsBL(IReportsDAL reportsDAL, IApplicationUserProvider applicationUserProvider)
		{
			_reportsDAL = reportsDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public Dictionary<string, Type> GetMultiSelectParameters()
		{
			return MultiSelectParameters;
		}

		public async Task<IEnumerable<ReportConfig>> GetReportsAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _reportsDAL.GetReportsAsync(user.CurrentContext.IdAppUserContext);
			return Mapper.Map<IEnumerable<ReportConfig>>(result);
		}

		public async Task<IEnumerable<WidgetConfig>> GetWidgetsConfigurationsAsync(string type = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = await _reportsDAL.GetWidgetsConfigurationsAsync(user.CurrentContext.IdAccount, user.CurrentContext.IdAccountGroup,
				user.CurrentContext.IdAgent, type);

			return Mapper.Map<IEnumerable<WidgetConfig>>(result);
		}

		public async Task<IEnumerable<WidgetData>> GetWidgetDataAsync(int idChartWidget, Dictionary<string, string> dictionary = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var widgetConfig = await _reportsDAL.GetChartWidgetStoredProcedureByIdAsync(idChartWidget);
			var sp = widgetConfig.StoredProcedureName;
			dictionary?.Add("@IdAppUserContext", user.CurrentContext.IdAppUserContext.ToString());

			var result = await _reportsDAL.GetWidgetDataAsync(sp, dictionary);
			return Mapper.Map<IEnumerable<WidgetData>>(result);
		}

		public async Task<ReportConfig> GetReportConfigByIdAsync(int idReport)
		{
			var result = await _reportsDAL.GetReportConfigByIdAsync(idReport);
			return Mapper.Map<ReportConfig>(result);
		}

		public ReportData RunReport(string procedureName, List<SqlParameter> sqlParameterList)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var reportData = _reportsDAL.RunReport(procedureName, sqlParameterList, user.CurrentContext.IdAccount, user.CurrentContext.IdAccountGroup,
				user.CurrentContext.IdAppUserContext);
			var report = new ReportData();
			if (reportData != null)
			{
				report = reportData.Tables.Count > 0 ? new ReportData(reportData.Tables[0]) : new ReportData();
				report.TotalRecords = reportData.Tables.Count > 1 ? reportData.Tables[1].Rows.Count > 0 ? Convert.ToInt32(reportData.Tables[1].Rows[0][0]) : 0 : 0;				
			}

			return report;
		}

		public async Task<bool> RunReportActionAsync(string idObject, string action)
		{
			return await _reportsDAL.RunReportActionAsync(idObject, action) > 0;
		}
	}
}
