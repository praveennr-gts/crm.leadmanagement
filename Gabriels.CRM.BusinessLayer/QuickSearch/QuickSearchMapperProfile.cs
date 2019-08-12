using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts.Constants;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayer.Entities.QuickSearch;

using System.Linq;

namespace Gabriels.CRM.BusinessLayer.QuickSearch
{
	public class QuickSearchMapperProfile : Profile
	{
		public QuickSearchMapperProfile()
		{
			CreateMap<QuickSearchResultItemInfo, QuickSearchResultItem>();

			CreateMap<ContactESInfo, QuickSearchResultItem>()
				.ForMember(dst => dst.Id, map => map.ResolveUsing(src => src.Types != null && src.Types.FirstOrDefault(item => item == ContactTypeKeys.Customer) != null ? src.IdLead : src.Id))
				.ForMember(dst => dst.Title, map => map.ResolveUsing(src => StringFormatters.JoinStrings(new[] { src.FirstName, src.LastName})))
				.ForMember(dst => dst.SubTitle, map => map.ResolveUsing(src => src.Emails != null && src.Emails.FirstOrDefault(item => item.IsPrimary) != null ? src.Emails.FirstOrDefault(item => item.IsPrimary).Email : null));
		}
	}
}
