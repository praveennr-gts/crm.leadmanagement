using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Dashboard;
using Gabriels.CRM.DataAccessLayer.Entities.Dashboard;

namespace Gabriels.CRM.BusinessLayer.Dashboard
{
	public class DashboardMapperProfile : Profile
	{
		public DashboardMapperProfile()
		{
			CreateMap<ActivityTickerInfo, ActivityTicker>().ReverseMap();
		}
	}
}
