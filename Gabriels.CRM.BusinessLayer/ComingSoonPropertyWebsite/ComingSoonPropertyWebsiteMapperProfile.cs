using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.ComingSoonPropertyWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.ComingSoonPropertyWebsite;



namespace Gabriels.CRM.BusinessLayer.ComingSoonPropertyWebsite
{
	public class ComingSoonPropertyWebsiteMapperProfile : Profile
	{
		public ComingSoonPropertyWebsiteMapperProfile()
		{
			CreateMap<ListingInfo, Listing>();
			CreateMap<ComingSoonPropertyWebsiteDataInfo, ComingSoonPropertyWebsiteData>()
				.ForMember(dst => dst.DateCreated,
					map => map.MapFrom((src, dest, result) => src.DateCreated.HasValue ? src.DateCreated.ToString(): null));
		}
	}
}