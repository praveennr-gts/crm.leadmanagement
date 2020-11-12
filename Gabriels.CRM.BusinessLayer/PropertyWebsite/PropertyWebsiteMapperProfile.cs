using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite;


namespace Gabriels.CRM.BusinessLayer.PropertyWebsite
{
	public class PropertyWebsiteMapperProfile: Profile
	{
		public PropertyWebsiteMapperProfile()
		{
			CreateMap<PropertyWebsiteDataInfo, PropertyWebsiteData>()
				.ForMember(dst => dst.DateCreated,
					map => map.ResolveUsing(src => src.DateCreated.ToString(CultureInfo.InvariantCulture)))
				.ForMember(dst => dst.DateExpired,
					map => map.ResolveUsing(src => src.DateExpired.HasValue ? src.DateExpired.Value.ToString(CultureInfo.InvariantCulture) : null))
				.ForMember(dst => dst.DateRenewed,
					map => map.ResolveUsing(src => src.DateRenewed.HasValue ? src.DateRenewed.Value.ToString(CultureInfo.InvariantCulture) : null));

			CreateMap<PropertyWebsiteThemeInfo, PropertyWebsiteTheme>();
		}
	}
}
