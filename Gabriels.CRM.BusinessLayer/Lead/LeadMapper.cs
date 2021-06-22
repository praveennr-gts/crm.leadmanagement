using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Lead;
using Gabriels.CRM.DataAccessLayer.Entities.Lead;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public class LeadMapper : Profile
	{
		public LeadMapper()
		{
			CreateMap<CustomerInfo, Customer>().ForMember(dst => dst.IdAgentCsm, map => map.MapFrom(src => src.IdAgent_CSM))
				.ForMember(dst => dst.IdAgentSim, map => map.MapFrom(src => src.IdAgent_SIM))
				.ForMember(dst => dst.IdAgentSales, map => map.MapFrom(src => src.IdAgent_Sales));
			CreateMap<LeadFlagInfo, LeadsFlag>();
			CreateMap<PortfolioUserInfo, PortfolioUser>();
			CreateMap<GTSCustomerLaunchStatusInfo, GTSCustomerLaunchStatus>();
		}
	}
}
