using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Nest;
using System.Linq.Expressions;
using System;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters
{
	[Intercept(InterceptorService.Security)]
	public interface IContactsByContactIdsResultGetter
	{
		Task<IEnumerable<ContactESInfo>> GetAsync(IEnumerable<int> idContacts, IEnumerable<Expression<Func<ContactESInfo, object>>> fields = null);
	}
}
