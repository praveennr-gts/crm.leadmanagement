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
				.ForMember(dst => dst.ContactId, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.AgentId, map => map.MapFrom(
					src => !string.IsNullOrEmpty(src.IdAgent) ? src.IdAgent : string.Empty))
				.ForMember(dst => dst.DateModified, map => map.MapFrom(
					src => src.Date == null ? DateTime.MinValue : src.Date.DateModified))
				.ForMember(dst => dst.Email, map => map.MapFrom(
					(src, dest, result) =>
					{
						if (src.Emails == null || !src.Emails.Any()) return string.Empty;

						var email = src.Emails.FirstOrDefault(e => e.IsPrimary);
						return string.IsNullOrEmpty(email?.Email) ? string.Empty : email.Email;
					}))
				.ForMember(dst => dst.Phone, map => map.MapFrom(
					(src, dest, result) =>
					{
						if (src.Phones == null || !src.Phones.Any()) return string.Empty;

						var phone = src.Phones.FirstOrDefault(p => p.IsPrimary);
						return string.IsNullOrEmpty(phone?.Phone) ? string.Empty : phone.Phone;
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
						: string.Empty))
				.ForMember(dst => dst.Anniversary, map => map.MapFrom(
					src => src.Date == null || src.Date.Anniversary == null
						? string.Empty
						: src.Date.Anniversary.ToString()))
				.ForMember(dst => dst.Birthday, map => map.MapFrom(
					src => src.Date == null || src.Date.Birthday == null
						? string.Empty
						: src.Date.Birthday.ToString()));
		}
	}
}
