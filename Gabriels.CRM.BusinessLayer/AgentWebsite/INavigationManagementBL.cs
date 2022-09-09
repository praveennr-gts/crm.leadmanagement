using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public interface INavigationManagementBL
	{
		Task<string> GetNavigation(int idAppUser);

		Task<bool> SaveNavigation(int idAppUser, string currentPages);
	}
}
