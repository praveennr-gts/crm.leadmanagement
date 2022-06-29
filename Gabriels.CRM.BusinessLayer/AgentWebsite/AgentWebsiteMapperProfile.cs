using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	public class AgentWebsiteMapperProfile : Profile
	{
		public AgentWebsiteMapperProfile()
		{
			CreateMap<SlideInfo, Slide>();

			CreateMap<Slide, SlideInfo>();

			CreateMap<DisplayOptionInfo, DisplayOption>();

			CreateMap<DisplayOption, DisplayOptionInfo>();
		}
	}
}
