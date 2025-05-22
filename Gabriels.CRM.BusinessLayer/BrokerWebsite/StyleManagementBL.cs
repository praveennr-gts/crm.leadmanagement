using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public class StyleManagementBL : BaseBL, IStyleManagementBL
	{
		private readonly IStyleManagementDAL _styleManagementDAL;
		private readonly int _idAppUser;

		public StyleManagementBL(IStyleManagementDAL styleManagementDAL,
			IApplicationUserProvider applicationUserProvider)
		{
			_styleManagementDAL = styleManagementDAL;
			_idAppUser = applicationUserProvider.GetApplicationUser().IdAppUser;
		}

		public async Task<string> GetStyleSectionAsync()
			=> await _styleManagementDAL.GetStyleSectionAsync(_idAppUser);

		public async Task<bool> SetStyleSectionAsync(string styleSection)
			=> await _styleManagementDAL.SetStyleSectionAsync(_idAppUser, styleSection) > 0;
	}
}
