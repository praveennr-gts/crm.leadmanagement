using AutoMapper;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System.Linq;

namespace Gabriels.CRM.ApplicationService.Models.ContactsApi
{
	public class ContactsMapperProfile : Profile
	{
		public ContactsMapperProfile()
		{
			CreateMap<ContactESInfo, Contact>()
				.ForMember(dst => dst.ContactId,
					map => map.ResolveUsing(src => src.Id))
				.ForMember(dst => dst.AgentId,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.IdAgent) ? src.IdAgent : string.Empty))
				.ForMember(dst => dst.DateModified,
					map => map.ResolveUsing(src => src.Date?.DateModified))
				.ForMember(dst => dst.Email,
					map => map.ResolveUsing(src =>
					{
						if (src.Emails != null && src.Emails.Any())
						{
							var email = src.Emails.FirstOrDefault(e => e.IsPrimary);
							if (email != null && !string.IsNullOrEmpty(email.Email))
							{
								return email.Email;
							}
						}

						return string.Empty;
					}))
				.ForMember(dst => dst.Phone,
					map => map.ResolveUsing(src =>
					{
						if (src.Phones != null && src.Phones.Any())
						{
							var phone = src.Phones.FirstOrDefault(p => p.IsPrimary);
							if (phone != null && !string.IsNullOrEmpty(phone.Phone))
								return phone.Phone;
						}

						return string.Empty;
					}));

		}
	}
}
