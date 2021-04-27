using System;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Deals;
using Gabriels.CRM.DataAccessLayer.Entities.Deals;

namespace Gabriels.CRM.BusinessLayer.Deals
{
	public class DealsMapperProfile : Profile
	{
		public DealsMapperProfile()
		{
			CreateMap<DealSideInfo, DealSide>();

			CreateMap<DealTypeInfo, DealType>();

			CreateMap<DealStatusInfo, DealStatus>();

			CreateMap<DealInfo, Deal>();
		}
	}
}
