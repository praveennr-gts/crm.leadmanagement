using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Testimonials;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Testimonials;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Testimonials
{
	public class TestimonialDAL : BaseDataAccessLayer, ITestimonialDAL
	{
		public TestimonialDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider) :
			base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}
		public async Task<IEnumerable<TestimonialInfo>> GetTestimonialsAsync(int idDeal)
		{
			return await QueryAsync<TestimonialInfo>("usp_CRM_GetTestimonial", new { IdDeal = idDeal });
		}

		public async Task<int> RequestTestimonialAsync(int idDeal)
		{
			var testimonial = await QueryFirstOrDefaultAsync<TestimonialInfo>("usp_CRM_RequestTestimonial", new
			{
				IdDeal = idDeal
			});
			return testimonial.IdTestimonial;
		}

		public async Task<int> ResendTestimonialAsync(int idTestimonial)
		{
			return await ExecuteAsync("usp_Utility_UpdateTestimonialProcessStatus", new
			{
				IdTestimonial = idTestimonial,
				ProcessStatus = 0
			});
		}
	}
}
