using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	public class LeadSuggestBL : BaseBL, ILeadSuggestBL
	{

		private readonly ILeadSuggestResultGetter _leadSuggestResultGetter;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public LeadSuggestBL(IApplicationUserProvider applicationUserProvider, ILeadSuggestResultGetter leadSuggestResultGetter)
		{
			_applicationUserProvider = applicationUserProvider;
			_leadSuggestResultGetter = leadSuggestResultGetter;
		}
		public async Task<IEnumerable<LeadSuggestResult>> GetLeadSuggestAsync(string searchTerm = null, int resultCount = 50)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var results = await _leadSuggestResultGetter.GetAsync(user.IdAccountGroup, user.IdAccount, user.IdAgent, searchTerm, resultCount);

			return Mapper.Map<IEnumerable<LeadSuggestResult>>(results);

		}
	}
}
