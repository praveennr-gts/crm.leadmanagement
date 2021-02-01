using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.MyMarketingMatters
{
	public interface IMarketingMattersDAL
	{
		Task<string> GetMyMarketingMattersAsync(int iDAccountGroup, int iDAccount);
	}
}
