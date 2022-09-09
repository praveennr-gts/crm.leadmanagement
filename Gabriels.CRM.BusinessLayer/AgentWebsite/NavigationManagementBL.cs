using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class NavigationManagementBL : BaseBL, INavigationManagementBL
	{
		private readonly INavigationManagementDAL _navigationManagementDAL;

		public NavigationManagementBL(INavigationManagementDAL navigationManagementDAL)
		{
			_navigationManagementDAL = navigationManagementDAL;
		}

		public async Task<string> GetNavigation(int idAppUser)
		{
			return await _navigationManagementDAL.GetNavigation(idAppUser);
		}

		public async Task<bool> SaveNavigation(int idAppUser, string currentPages)
		{
			return await _navigationManagementDAL.SaveNavigation(idAppUser, currentPages) > 0;
		}
	}
}
