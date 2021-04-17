using System;
using System.Linq;
using AutoMapper;
using Gabriels.CRM.ApplicationService.Models.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.ApplicationService.Mappers
{
	public class ContactsMapperProfile : Profile
	{
		public ContactsMapperProfile()
		{
			CreateMap<ContactESInfo, Contact>()
				.ForMember(dst => dst.ContactId,
					map => map.MapFrom((src, dest, result) => src.Id))
				.ForMember(dst => dst.AgentId,
					map => map.MapFrom((src, dest, result) => !string.IsNullOrEmpty(src.IdAgent) ? src.IdAgent : string.Empty))
				.ForMember(dst => dst.DateModified,
					map => map.MapFrom((src, dest, result) => src.Date != null ? src.Date.DateModified : DateTime.MinValue))
				.ForMember(dst => dst.Email,
					map => map.MapFrom((src, dest, result) =>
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
					map => map.MapFrom((src, dest, result) =>
					{
						if (src.Phones != null && src.Phones.Any())
						{
							var phone = src.Phones.FirstOrDefault(p => p.IsPrimary);
							if (phone != null && !string.IsNullOrEmpty(phone.Phone))
								return phone.Phone;
						}

						return string.Empty;
					}))
				.ForMember(dst => dst.MobilePhone, map => map.MapFrom(
					src => src.Phones != null && src.Phones.FirstOrDefault() != null
						? src.Phones.FirstOrDefault().Phone
						: string.Empty))
				.ForMember(dst => dst.WorkPhone, map => map.MapFrom(
					src => src.Phones != null && src.Phones.FirstOrDefault() != null
						? src.Phones.FirstOrDefault().Phone
						: string.Empty))
				.ForMember(dst => dst.Address1, map => map.MapFrom(
					src => src.Addresses != null && src.Addresses.FirstOrDefault() != null
						? src.Addresses.FirstOrDefault().Address1
						: string.Empty))
				.ForMember(dst => dst.Address2, map => map.MapFrom(
					src => src.Addresses != null && src.Addresses.FirstOrDefault() != null
						? src.Addresses.FirstOrDefault().Address2
						: string.Empty))
				.ForMember(dst => dst.City, map => map.MapFrom(
					src => src.Addresses != null && src.Addresses.FirstOrDefault() != null
						? src.Addresses.FirstOrDefault().City
						: string.Empty))
				.ForMember(dst => dst.State, map => map.MapFrom(
					src => src.Addresses != null && src.Addresses.FirstOrDefault() != null
						? src.Addresses.FirstOrDefault().State
						: string.Empty))
				.ForMember(dst => dst.Zip, map => map.MapFrom(
					src => src.Addresses != null && src.Addresses.FirstOrDefault() != null
						? src.Addresses.FirstOrDefault().Zip
						: string.Empty))
				.ForMember(dst => dst.Notes, map => map.MapFrom(
					src => src.Notes != null && src.Notes.Any()
						? string.Join("<br />\r\n", src.Notes.Select(i => i.Note).ToList())
						: string.Empty));
		}
	}
}
