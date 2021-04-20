using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.ServiceProviders;
using Gabriels.CRM.DataAccessLayer.Entities.ServiceProviders;

namespace Gabriels.CRM.BusinessLayer.ServiceProviders
{
	public class ServiceProviderMapperProfile : Profile
	{
		public ServiceProviderMapperProfile()
		{
			CreateMap<ServiceProviderInfo, ServiceProvider>()
				.ForMember(dst => dst.Website, map => map.MapFrom(src =>
					!string.IsNullOrEmpty(src.Website) ? src.Website : string.Empty))
				.ForMember(dst => dst.Active, map => map.MapFrom(src =>
					!string.IsNullOrEmpty(src.Active.Trim()) && src.Active.ToUpperInvariant() == "Y"));

			CreateMap<ServiceProviderReviewInfo, ServiceProviderReview>();

			CreateMap<ServiceProviderCategoryInfo, ServiceProviderCategory>();
		}
	}
}
