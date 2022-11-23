using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters
{
	[Intercept(InterceptorService.Security)]
	public interface IContactsForClearingCenterManagerGetter
	{
		Task<Tuple<IEnumerable<ContactESInfo>, int>> GetAsync(
			string accountHierarchy,
			string idAgent,
			IEnumerable<int> idContacts,
			IEnumerable<string> tags,
			IEnumerable<string> sharedTags,
			int recordsFrom,
			int? size,
			string searchTerm,
			string orderBy,
			bool orderAscending,
			IEnumerable<string> contactTypeKeys,
			IEnumerable<string> excludedContactTypeKeys,
			IEnumerable<string> contactStatusesKeys,
			IEnumerable<string> leadTypeKeys,
			IEnumerable<int> idAppUserManagers,
			IEnumerable<int> idAppUserConsultants,
			bool allowBrokerAccessAgentContacts,
			bool? syncWithResource,
			bool? excludeUnengagedContacts,
			IEnumerable<string> excludedSpamEmails,
			bool leadOnly);
	}
}