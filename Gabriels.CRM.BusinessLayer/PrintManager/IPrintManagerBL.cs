using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.PrintManager;

namespace Gabriels.CRM.BusinessLayer.PrintManager
{
	public interface IPrintManagerBL
	{
		Task<bool> UpdatePrintOrderStatusAsync(int idPrintOrder);
		Task<IEnumerable<PrintOrder>> GetPrintOrdersAsync();
	}
}
