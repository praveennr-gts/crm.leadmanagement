using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters
{
	[Intercept(InterceptorService.Security)]
	public interface IContactsForAgentGetter
	{
		Task<Tuple<IEnumerable<ContactESInfo>, int>> GetAsync(
			int sharedIdAppUser,
			string loggedInIdAgent,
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
			IEnumerable<string> contactStatuses,
			IEnumerable<string> leadTypeKeys,
			string leadFlag,
			IEnumerable<int> idAppUserConsultants,
			bool secondaryOwnerAssignment,
			bool allowBrokerAccessAgentContacts,
			IEnumerable<string> teamMemberIdAgents,
			bool? syncWithResource,
			bool? excludeUnengagedContacts,
			IEnumerable<string> excludedSpamEmails,
			bool leadOnly,
			bool parentContactOnly);
	}
}