using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Getters
{
	[Intercept(InterceptorService.Security)]
	public interface IAssignedContactsGetter
	{
		Task<Tuple<IEnumerable<ContactESInfo>, int>> GetAsync(
			string accountHierarchy,
			string idAgent,
			IEnumerable<int> idAppUserConsultants,
			DateTime startAssignedServerDate,
			DateTime endAssignedServerDate,
			int recordsFrom,
			int? size,
			string orderBy,
			bool orderAscending,
			string searchTerm);

		Task<Tuple<IEnumerable<ContactESInfo>, int>> GetForConsultantAsync(
			string accountHierarchy,
			string idAgent,
			IEnumerable<int> idAppUserConsultants,
			DateTime startAssignedServerDate,
			DateTime endAssignedServerDate,
			int recordsFrom,
			int? size,
			string orderBy,
			bool orderAscending,
			string searchTerm);

		Task<Tuple<IEnumerable<ContactESInfo>, int>> GetForCityRealtyManagerAsync(
			string accountHierarchy,
			string idAgent,
			IEnumerable<int> idAppUserConsultants,
			IEnumerable<int> idAppUserFilterConsultants,
			DateTime startAssignedServerDate,
			DateTime endAssignedServerDate,
			int recordsFrom,
			int? size,
			string orderBy,
			bool orderAscending,
			string searchTerm);

		Task<Tuple<IEnumerable<ContactESInfo>, int>> GetForClearingCenterManagerAsync(
			string accountHierarchy,
			string idAgent,
			IEnumerable<int> idAppUserManagers,
			IEnumerable<int> idAppUserConsultants,
			DateTime startAssignedServerDate,
			DateTime endAssignedServerDate,
			int recordsFrom,
			int? size,
			string orderBy,
			bool orderAscending,
			string searchTerm);
	}
}