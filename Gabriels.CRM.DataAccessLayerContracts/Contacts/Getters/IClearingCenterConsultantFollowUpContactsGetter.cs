using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters
{
	[Intercept(InterceptorService.Security)]
	public interface IClearingCenterConsultantFollowUpContactsGetter
	{
		Task<Tuple<IEnumerable<ContactESInfo>, int>> GetAsync(
				string accountHierarchy,
				int idAppUser,
				DateTime? startLastActiveDate,
				DateTime endLastActiveDate,
				int recordsFrom,
				int? size,
				string orderBy,
				bool orderAscending,
				string contactStatus);
	}
}

