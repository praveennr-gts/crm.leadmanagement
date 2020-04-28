using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayerContracts.Reports;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Reports
{
	class TemplateEventDAL : BaseDataAccessLayer, ITemplateEventDAL
	{

		public TemplateEventDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{			
		}		
		public async Task LogTemplateEventAsync(int idAppUserContext, int idEventType, int idTemplate)
		{
			await ExecuteAsync("usp_Report_LogTemplateEvent", new { IdAppUserContext = idAppUserContext, IdEventType = idEventType, IdTemplate = idTemplate });
		}

	}
}
