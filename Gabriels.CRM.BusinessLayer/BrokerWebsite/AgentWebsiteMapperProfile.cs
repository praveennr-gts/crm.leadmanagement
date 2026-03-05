using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;
using System.Globalization;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
    public class AgentWebsiteMapperProfile : Profile
    {
        public AgentWebsiteMapperProfile() 
        {
            CreateMap<AgentWebsitePlanDataInfo, AgentWebsitePlanData>()
                .ForMember(dst => dst.SubscriptionExpirationDate, map => map.MapFrom(src => src.SubscriptionExpirationDate.HasValue ? src.SubscriptionExpirationDate.Value.ToString(CultureInfo.InvariantCulture) : null));
        }
    }
}
