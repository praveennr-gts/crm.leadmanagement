using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.ListingSearch
{
    [Intercept(InterceptorService.Security)]
    public interface IListingSearchFilters
    {
        KeyValuePair<string, string> ToXml(string jsonFilters);
        string ToJson(string xmlFilters);

    }
}
