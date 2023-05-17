using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Searchers;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.Common.Authorization;

namespace Gabriels.CRM.BusinessLayer.QuickSearch.Searcher
{
	public class LeadsDetailsSearcher : BaseBL, ISearcher
	{
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IContactsBL _contactsBL;
		private readonly IContactsSearcher _contactsSearcher;

		public LeadsDetailsSearcher(IApplicationUserProvider applicationUserProvider, IContactsBL contactsBL, IContactsSearcher contactsSearcher)
		{
			_applicationUserProvider = applicationUserProvider;
			_contactsBL = contactsBL;
			_contactsSearcher = contactsSearcher;
		}

		public async Task<IEnumerable<QuickSearchResultItem>> GetQuickSearchResultsAsync(int idAppUser, string searchTerm, int resultCount, CancellationToken cancellationToken)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var contactTypes = await _contactsBL.GetContactTypesAsync(user.Website.IdWebsite);

			var results = await _contactsSearcher.SearchContactsAsync(
				user.CurrentContext.IdAgent,
				recordsTo: resultCount,
				searchTerm: searchTerm,
				contactTypes: contactTypes.Where(c => !string.IsNullOrEmpty(c.LeadType))
			);

			return results?.ToList().ConvertAll(item => Mapper.Map<QuickSearchResultItem>(item,
				opt => opt.AfterMap((source, dest) =>
				{
					((QuickSearchResultItem)dest).Id = ((Contact)source).IdContact.ToString();
				}))) ?? Enumerable.Empty<QuickSearchResultItem>();
		}
	}
}
