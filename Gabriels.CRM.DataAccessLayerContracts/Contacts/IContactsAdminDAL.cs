using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts
{
	[Intercept(InterceptorService.Security)]
	public partial interface IContactsDAL
	{
		Task<IEnumerable<int>> GetContactsIdsAsync(int pageNumber, int recordsPerPage);
	}	
}
