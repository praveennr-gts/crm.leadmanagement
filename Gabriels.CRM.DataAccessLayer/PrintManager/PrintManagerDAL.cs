using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.PrintManager;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.PrintManager;

namespace Gabriels.CRM.DataAccessLayer.PrintManager
{
	class PrintManagerDAL : BaseDataAccessLayer, IPrintManagerDAL
	{
		public PrintManagerDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider) 
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<PrintOrderInfo>> GetPrintOrdersAsync(int idAccount, int idAccountGroup, string idAgent)
		{
			return await QueryAsync<PrintOrderInfo>("usp_Listing_GetPrintOrder", new
			{
				IdAgent = idAgent,
				IdAccountGroup = idAccountGroup,
				IdAccount = idAccount
			});
		}

		public async Task<int> UpdatePrintOrderStatusAsync(int idPrintOrder, int processStatus = 0)
		{
			return await ExecuteAsync("usp_Utility_UpdateListingPrintOrderStatus", new
			{
				IdPrintOrder = idPrintOrder,
				ProcessStatus = processStatus
			});
		}
	}
}
