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
			CreateMap<DealTypeInfo, DealType>();

			CreateMap<DealStatusInfo, DealStatus>();

			CreateMap<DealInfo, Deal>()
				.ForMember(dst => dst.DealSide, map => map.ResolveUsing(src =>
				{
					switch (src.IdDealSide)
					{
						case 1:
							return "Buy";
						case 2:
							return "List";
						case 3:
							return "Both";
					}
					return string.Empty;
				}));
		}
	}
}
