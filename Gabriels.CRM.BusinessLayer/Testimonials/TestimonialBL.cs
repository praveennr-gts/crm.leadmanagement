using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Testimonials;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Testimonials;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Testimonials
{
	public class TestimonialBL : BaseBL, ITestimonialBL
	{
		private readonly ITestimonialDAL _testimonialDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;

		public TestimonialBL(ITestimonialDAL testimonialDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL)
		{
			_testimonialDAL = testimonialDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
		}
		public async Task<IEnumerable<Testimonial>> GetTestimonialsAsync(int idDeal)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var result = Mapper.Map<IEnumerable<Testimonial>>(await _testimonialDAL.GetTestimonialsAsync(idDeal));
			result.ToList()?.ForEach(testimonial =>
			{
				testimonial.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
											testimonial.DateCreated, user.UTCOffsetMinutes), DateTimeFormatWithoutSecond) ?? string.Empty;
				testimonial.DateSubmitted = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(
											testimonial.DateSubmitted, user.UTCOffsetMinutes), DateTimeFormatWithoutSecond) ?? string.Empty;				
			});
			return result;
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
