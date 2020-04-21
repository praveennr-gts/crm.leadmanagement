using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Searchers
{
	public interface IAssignedContactsSearcher
	{
		Task<Tuple<IEnumerable<ContactAssignment>, int>> GetAsync(
			string idAgent,
			int? idAppUserConsultant,
			DateTime startAssignedDate,
			DateTime endAssignedDate,
			int recordsFrom = 0,
			int? recordsTo = null,
			string orderBy = "dateassigned",
			bool orderAscending = false,
			string searchTerm = null);
	}
}