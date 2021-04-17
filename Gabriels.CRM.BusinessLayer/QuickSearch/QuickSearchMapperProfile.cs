using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Entities.QuickSearch;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.QuickSearch
{
	public class QuickSearchMapperProfile : Profile
	{
		public QuickSearchMapperProfile()
		{
			CreateMap<QuickSearchResultItemInfo, QuickSearchResultItem>();

			CreateMap<Contact, QuickSearchResultItem>()
				.ForMember(dst => dst.Id, map => map.MapFrom((src, dest, result) => src.IdContact))
				.ForMember(dst => dst.Title, map => map.MapFrom((src, dest, result) => StringFormatters.JoinStrings(new[] { src.FirstName, src.LastName})))
				.ForMember(dst => dst.SubTitle, map => map.MapFrom((src, dest, result) => src.Emails?.FirstOrDefault(item => item.Primary) != null ? src.Emails.FirstOrDefault(item => item.Primary)?.Email : null));
		}
	}
}
