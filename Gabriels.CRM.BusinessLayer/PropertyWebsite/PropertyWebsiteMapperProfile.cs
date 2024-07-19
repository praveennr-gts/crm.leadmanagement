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
				.ForMember(dst => dst.DateCreated, map => map.MapFrom(src => src.DateCreated.ToString(CultureInfo.InvariantCulture)))
				.ForMember(dst => dst.DateExpired, map => map.MapFrom(src => src.DateExpired.HasValue ? src.DateExpired.Value.ToString(CultureInfo.InvariantCulture) : null))
				.ForMember(dst => dst.RenewedDate, map => map.MapFrom(src => src.RenewedDate.HasValue ? src.RenewedDate.Value.ToString(CultureInfo.InvariantCulture) : null));

			CreateMap<PropertyWebsiteThemeInfo, PropertyWebsiteTheme>();
			CreateMap<ListingInfo, Listing>()
				.ForMember(dst => dst.AddressDisplay, map => map.MapFrom(src => !string.IsNullOrEmpty(src.AddrDisplay) ? src.AddrDisplay : src.Address));
		}
	}
}
