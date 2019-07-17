using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tags.Getters
{
	public class AppUserTagsSearcher : BaseBL, IAppUserTagsSearcher
	{
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITagsContactsCountGetter _tagsContactsCountGetter;
		private readonly IContactsDAL _contactsDAL;

		public AppUserTagsSearcher(IApplicationUserProvider applicationUserProvider, ITagsContactsCountGetter tagsContactsCountGetter, IContactsDAL contactsDAL)
		{
			_applicationUserProvider = applicationUserProvider;
			_tagsContactsCountGetter = tagsContactsCountGetter;
			_contactsDAL = contactsDAL;
		}

		public async Task<IEnumerable<ContactTag>> GetAsync(bool includePredefined = true, bool includeCompany = true, bool includeCompanySendOnly = false, bool includeCreatedByInfo = false)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var tagsWithContactsCountDictionary = await _tagsContactsCountGetter.GetAsync(user.IdAccountGroup, user.IdAccount, user.IdAgent);

			var tags = await _contactsDAL.GetContactTagsAsync(user.IdAppUser, includePredefined, includeCompany, includeCompanySendOnly, includeCreatedByInfo);

			Parallel.ForEach(tags, item =>
			{
				if (!string.IsNullOrEmpty(item.Key) && tagsWithContactsCountDictionary.ContainsKey(item.Key))
				{
					item.NumberOfContacts = tagsWithContactsCountDictionary[item.Key];
				}
			});

			return Mapper.Map<IEnumerable<ContactTag>>(tags);
		}
	}
}