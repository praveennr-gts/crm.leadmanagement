using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Reports;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Reports;

namespace Gabriels.CRM.BusinessLayer.Reports
{
	public class ReportsBL: BaseBL, IReportsBL
	{
		private readonly IReportsDAL _reportsDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public ReportsBL(IReportsDAL reportsDAL, IApplicationUserProvider applicationUserProvider)
		{
			_reportsDAL = reportsDAL;
			_applicationUserProvider = applicationUserProvider;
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
			dictionary.Add("@IdAppUserContext", user.CurrentContext.IdAppUserContext.ToString());

			var result = await _reportsDAL.GetWidgetDataAsync(sp, dictionary);
			return Mapper.Map<IEnumerable<WidgetData>>(result);
		}
	}
}
