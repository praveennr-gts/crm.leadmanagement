using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.PrintManager;

namespace Gabriels.CRM.DataAccessLayerContracts.PrintManager
{
	public interface IPrintManagerDAL
	{
		Task<IEnumerable<PrintOrderInfo>> GetPrintOrdersAsync(int idAccount, int idAccountGroup, string idAgent);
		Task<int> UpdatePrintOrderStatusAsync(int idPrintOrder, int processStatus = 0);
	}
}
