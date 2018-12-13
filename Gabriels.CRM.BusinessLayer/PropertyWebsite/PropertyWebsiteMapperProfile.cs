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
					map => map.ResolveUsing(src => src.DateCreated.ToString(CultureInfo.InvariantCulture)));

			CreateMap<PropertyWebsiteThemeInfo, PropertyWebsiteTheme>();
		}
	}
}
