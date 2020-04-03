using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Searchers
{
	public interface IContactSearcher
	{
		Task<IEnumerable<Contact>> SearchContactsAsync(
			string idAgent = null,
			string idContacts = null,
			string tag = null,
			int recordsFrom = 0,
			int? recordsTo = null,
			string searchTerm = null,
			string orderBy = "name",
			bool orderAscending = true,
			IEnumerable<ContactType> contactTypes = null,
			IEnumerable<ContactType> excludedContactTypes = null,
			IEnumerable<IntValue> contactStatuses = null,
			IEnumerable<IntValue> leadTypes = null,
			string leadFlag = null,
			int? idAppUserConsultant = null,
			bool? syncWithResource = null);

		Task<Tuple<IEnumerable<ContactAssignment>, int>> SearchContactsByAgentAndDateAssignedAsync(
			string idAgent,
			DateTime startAssignedDate,
			DateTime endAssignedDate,
			int recordsFrom = 0,
			int? recordsTo = null,
			string orderBy = "dateassigned",
			bool orderAscending = false,
			string searchTerm = null);
	}
}