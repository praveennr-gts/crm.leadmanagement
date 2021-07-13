using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Testimonials;
using Gabriels.CRM.DataAccessLayer.Entities.Testimonials;

namespace Gabriels.CRM.BusinessLayer.Testimonials
{
    public class TestimonialMapperProfile : Profile
    {
        public TestimonialMapperProfile()
        {
            CreateMap<TestimonialInfo, Testimonial>().ReverseMap();
        }
    }
}
