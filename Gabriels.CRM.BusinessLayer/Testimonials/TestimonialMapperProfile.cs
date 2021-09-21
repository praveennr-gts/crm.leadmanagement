using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Testimonials;
using Gabriels.CRM.DataAccessLayer.Entities.Testimonials;

namespace Gabriels.CRM.BusinessLayer.Testimonials
{
	public class TestimonialMapperProfile : Profile
	{
		public TestimonialMapperProfile()
		{
			CreateMap<TestimonialInfo, Testimonial>()
				.ForMember(dst => dst.Message, map => map.MapFrom(src =>
					!string.IsNullOrEmpty(src.Message) ? src.Message.Trim() : null));
		}
	}
}
