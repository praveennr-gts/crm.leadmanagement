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
			CreateMap<ComingSoonPropertyWebsiteDataInfo, ComingSoonPropertyWebsiteData>();
			CreateMap<ComingSoonPropertyWebsiteDataInfo, ComingSoonPropertyWebsiteData>()
				.ForMember(dst => dst.DateCreated,
					map => map.ResolveUsing(src => src.DateCreated.ToString(CultureInfo.InvariantCulture)));
		}
	}
}