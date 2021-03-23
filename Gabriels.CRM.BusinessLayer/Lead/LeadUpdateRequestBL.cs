using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Lead;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public class LeadUpdateRequestBL : BaseBL, ILeadUpdateRequestBL
	{
		private readonly ILeadUpdateRequestDAL _leadUpdateRequestDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public LeadUpdateRequestBL(ILeadUpdateRequestDAL leadUpdateRequestDAL, IApplicationUserProvider applicationUserProvider)
		{
			_leadUpdateRequestDAL = leadUpdateRequestDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<bool> RequestLeadUpdateAsync(int idLead, string comments)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _leadUpdateRequestDAL.RequestLeadUpdateAsync(user?.IdAppUser ?? 0, idLead, comments) > 0;
		}

		public async Task<bool> ReplyToLeadUpdateRequestAsync(int idLead, int idLeadActivity, string comments)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _leadUpdateRequestDAL.ReplyToLeadUpdateRequestAsync(user?.IdAppUser ?? 0, idLead,
				idLeadActivity, comments) > 0;
		}

	}
}
