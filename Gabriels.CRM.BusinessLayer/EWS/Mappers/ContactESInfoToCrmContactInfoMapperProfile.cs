using AutoMapper;
using Gabriels.CRM.Common.Utilities;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayer.Entities.EWS;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.EWS.Mappers
{
	public class ContactESInfoToCrmContactInfoMapperProfile : Profile
	{
		public ContactESInfoToCrmContactInfoMapperProfile()
		{
			CreateMap<ContactESInfo, CrmContactInfo>()
				.ForMember(dst => dst.IdContact,
					map => map.MapFrom((src, dest, result) => src.Id))
				.ForMember(dst => dst.IdAgent,
					map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.IdAgent) ? src.IdAgent : string.Empty))
				.ForMember(dst => dst.DateModified,
					map => map.MapFrom((src, dest, result) => src.Date?.DateModified))
				.ForMember(dst => dst.IdParentContact,
					map => map.MapFrom((src, dest, result) => src.IdParentContact.HasValue ? src.IdParentContact.Value : 0 ))
				.ForMember(dst => dst.IdAccount,
					map => map.MapFrom((src, dest, result) => src.IdAccount))
				.ForMember(dst => dst.IdAccountGroup,
					map => map.MapFrom((src, dest, result) => src.IdAccountGroup))
				.ForMember(dst => dst.Active,
					map => map.MapFrom((src, dest, result) => true))
				.ForMember(dst => dst.Name,
					map => map.MapFrom((src, dest, result) => {
						if (!string.IsNullOrEmpty(src.FullName))
						{
							return src.FullName;
						}
						else if (!(string.IsNullOrEmpty(src.FirstName) && string.IsNullOrEmpty(src.LastName)))
						{
							var parts = new string[] { src.FirstName, src.LastName };
							return string.Join(" ", parts.Where(p => !string.IsNullOrEmpty(p)).ToArray());
						}
						else if (src.Emails != null && src.Emails.Any())
						{
							
							var email = src.Emails.FirstOrDefault(e => e.IsPrimary);
							if (email != null && !string.IsNullOrEmpty(email.Email))
								return email.Email;						
							
						}
						return string.Empty;
					}))
				.ForMember(dst => dst.Email,
					map => map.MapFrom((src, dest, result) =>
					{
						if (src.Emails != null && src.Emails.Any())
						{
							var email = src.Emails.FirstOrDefault(e => e.IsPrimary);
							if (email != null && !string.IsNullOrEmpty(email.Email))
								return email.Email;
						}
						return string.Empty;
					}))
					.ForMember(dst => dst.Phone,
				map => map.MapFrom((src, dest, result) =>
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
