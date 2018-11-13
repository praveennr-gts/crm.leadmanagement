using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.DXService;

namespace Gabriels.CRM.BusinessLayer.DXServiceProxy
{
	public interface IDXServiceProviderBL
	{
		Task<IRenoDxService> GetDXServiceInstanceAsync();
	}
}