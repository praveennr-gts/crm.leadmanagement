using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Lead;
using Gabriels.CRM.DataAccessLayer.Entities.Lead;

namespace Gabriels.CRM.BusinessLayer.Lead
{
	public class LeadMapper : Profile
	{
		public LeadMapper()
		{
			CreateMap<CustomerInfo, Customer>();
			CreateMap<LeadFlagInfo, LeadsFlag>();
			CreateMap<PortfolioUserInfo, PortfolioUser>();
			CreateMap<GTSCustomerLaunchStatusInfo, GTSCustomerLaunchStatus>();
		}
	}
}
