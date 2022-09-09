using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	public interface INavigationManagementDAL
	{
		Task<string> GetNavigation(int idAppUser);

		Task<int> SaveNavigation(int idAppUser, string currentPages);
	}
}
