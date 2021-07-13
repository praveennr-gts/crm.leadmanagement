using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Testimonials;
using Gabriels.CRM.DataAccessLayerContracts.Testimonials;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Testimonials
{
    public class TestimonialBL : BaseBL, ITestimonialBL
    {
        private readonly ITestimonialDAL _testimonialDAL;

        public TestimonialBL(ITestimonialDAL testimonialDAL)
        {
            _testimonialDAL = testimonialDAL;
        }
        public async Task<IEnumerable<Testimonial>> GetTestimonialsAsync(int idDeal)
        {
            var value = Mapper.Map<IEnumerable<Testimonial>>(await _testimonialDAL.GetTestimonialsAsync(idDeal));
            return value;
        }

        public async Task<int> RequestTestimonialAsync(int idDeal)
        {
            var result = await _testimonialDAL.RequestTestimonialAsync(idDeal);
            return result;
        }

        public async Task<bool> ResendTestimonialAsync(int idTestimonial)
        {
            var result = await _testimonialDAL.ResendTestimonialAsync(idTestimonial);
            return result > 0;
        }
    }
}
