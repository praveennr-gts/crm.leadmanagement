using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Tags.Getters
{
	public interface IAppUserTagsSearcher
	{
		Task<IEnumerable<ContactTag>> GetAsync(bool includePredefined = true, bool includeCompany = true, bool includeCompanySendOnly = false, bool includeCreatedByInfo = false);

		Task<IEnumerable<ContactTag>> GetTagsWithCountForDripAsync(IEnumerable<StringValue> idAgents = null, bool onBehalfOfMultipleAgents = false);
	}
}