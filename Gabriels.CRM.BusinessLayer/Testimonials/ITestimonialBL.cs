using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Testimonials;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Testimonials
{
    [Intercept(InterceptorService.Security)]
    public interface ITestimonialBL
    {
        Task<IEnumerable<Testimonial>> GetTestimonialsAsync(int idDeal);
        Task<int> RequestTestimonialAsync(int idDeal);
        Task<bool> ResendTestimonialAsync(int idTestimonial);
    }
}
