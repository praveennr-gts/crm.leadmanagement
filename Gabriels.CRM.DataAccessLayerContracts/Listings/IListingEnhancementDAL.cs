using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.DataAccessLayerContracts.Listings
{
	[Intercept(InterceptorService.Security)]
	public interface IListingEnhancementDAL
	{
		Task<int> EnhanceListingAsync(string idListing, string ipAddress, IEnumerable<TypeMultimediaInfo> multimedia,
			string commentsLong, string idAccount, int idAccountGroup, int idAppUser);

	}
}
