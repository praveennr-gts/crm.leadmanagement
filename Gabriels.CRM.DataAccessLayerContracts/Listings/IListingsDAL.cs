using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.DataAccessLayerContracts.Listings
{
    [Intercept(InterceptorService.Security)]
    public interface IListingsDAL
    {
        Task DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(string idListing, int idEmailTemplate);
    }
}
