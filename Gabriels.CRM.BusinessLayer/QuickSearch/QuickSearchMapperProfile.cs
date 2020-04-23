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
				.ForMember(dst => dst.Id, map => map.ResolveUsing(src => src.IdLead > 0 ? src.IdLead : src.IdContact))
				.ForMember(dst => dst.Title, map => map.ResolveUsing(src => StringFormatters.JoinStrings(new[] { src.FirstName, src.LastName})))
				.ForMember(dst => dst.SubTitle, map => map.ResolveUsing(src => src.Emails?.FirstOrDefault(item => item.Primary) != null ? src.Emails.FirstOrDefault(item => item.Primary)?.Email : null));
		}
	}
}
