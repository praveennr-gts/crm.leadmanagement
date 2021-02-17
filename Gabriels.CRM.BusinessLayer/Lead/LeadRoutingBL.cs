using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Lead;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Lead;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public class LeadRoutingBL : BaseBL, ILeadRoutingBL
	{
		private readonly ILeadRoutingDAL _leadRoutingDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;


		public LeadRoutingBL(ILeadRoutingDAL leadRoutingDAL, IApplicationUserProvider applicationUserProvider)
		{
			_leadRoutingDAL = leadRoutingDAL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<bool> StartLeadRoutingAsync(int idLead)
		{
			return await _leadRoutingDAL.StartLeadRoutingAsync(idLead) > 0;
		}

		public async Task<bool> ForwardLeadAsync(int idLead, string email, int idAppUserContext)
		{
			return await _leadRoutingDAL.ForwardLeadAsync(idLead, email, idAppUserContext) > 0;
		}

		public async Task<LeadRouting> GetLeadRoutingAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return Mapper.Map<LeadRouting>(await _leadRoutingDAL.GetLeadRoutingAsync(user.IdAccount, user.IdAccountGroup));
		}

		public async Task<IEnumerable<LeadRoutingType>> GetLeadRoutingTypeAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return Mapper.Map<IEnumerable<LeadRoutingType>>(
				await _leadRoutingDAL.GetLeadRoutingTypeAsync(user.IdAccount, user.IdAccountGroup));
		}

	}
}
