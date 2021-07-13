using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Testimonials;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Testimonials
{
    [Intercept(InterceptorService.Security)]
    public interface ITestimonialDAL
    {
        Task<IEnumerable<TestimonialInfo>> GetTestimonialsAsync(int idDeal);
        Task<int> RequestTestimonialAsync(int idDeal);
        Task<int> ResendTestimonialAsync(int idTestimonial);
    }

}
