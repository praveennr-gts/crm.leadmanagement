using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Views;
using Gabriels.CRM.DataAccessLayer.Entities.Views;

namespace Gabriels.CRM.BusinessLayer.Views
{
	public class ViewsMapperProfile : Profile
	{
		public ViewsMapperProfile()
		{
			CreateMap<FeatureFlagInfo, FeatureFlag>();

			CreateMap<ViewFeatureFlagsInfo, ViewFeatureFlags>();
		}
	}
}
