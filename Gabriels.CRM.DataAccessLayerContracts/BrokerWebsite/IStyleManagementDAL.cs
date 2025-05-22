using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite
{
	public interface IStyleManagementDAL
	{
		Task<string> GetStyleSectionAsync(int idAppUser);

		Task<int> SetStyleSectionAsync(int idAppUser, string styleSection);
	}
}
