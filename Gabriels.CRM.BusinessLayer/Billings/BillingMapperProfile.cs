using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Billings;
using Gabriels.CRM.DataAccessLayer.Entities.Billings;

namespace Gabriels.CRM.BusinessLayer.Billings
{
	public class BillingMapperProfile : Profile
	{
		public BillingMapperProfile()
		{
			CreateMap<BillingInfo, Billing>().ReverseMap();
		}
	}
}