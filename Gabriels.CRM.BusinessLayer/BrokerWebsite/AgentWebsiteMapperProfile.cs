using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
    public class AgentWebsiteMapperProfile : Profile
    {
        public AgentWebsiteMapperProfile() 
        {
            CreateMap<AgentWebsitePlanDataInfo, AgentWebsitePlanData>();
        }
    }
}
