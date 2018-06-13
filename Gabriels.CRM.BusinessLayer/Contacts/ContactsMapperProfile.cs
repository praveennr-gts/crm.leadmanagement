using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	public class ContactsMapperProfile : Profile
	{
		public ContactsMapperProfile()
		{
			CreateMap<ContactInfo, Contact>()
				.ForMember(dst => dst.DateCreated,
					map => map.ResolveUsing(src => src.DateCreated.ToString(CultureInfo.InvariantCulture)))
				.ForMember(dst => dst.Birthday,
					map => map.ResolveUsing(src => src.Birthday.HasValue ? src.Birthday.ToString() : null))
				.ForMember(dst => dst.Anniversary,
					map => map.ResolveUsing(src => src.Anniversary.HasValue ? src.Anniversary.ToString() : null))
				.ForMember(dst => dst.PurchaseDate,
					map => map.ResolveUsing(src => src.PurchaseDate.HasValue ? src.PurchaseDate.ToString() : null));

			CreateMap<ContactCompanyInfo, ContactCompany>();
			CreateMap<ContactPreferenceInfo, ContactPreference>();
			CreateMap<ContactPhoneInfo, ContactPhone>();
			CreateMap<ContactEmailInfo, ContactEmail>();
			CreateMap<ContactAddressInfo, ContactAddress>();
			CreateMap<ContactListingInfo, ContactListing>();
			CreateMap<ContactFamilyMemberInfo, ContactFamilyMember>()
				.ForMember(dst => dst.Birthday, map => map.ResolveUsing(src => src.Birthday.ToString(CultureInfo.InvariantCulture)))
				.ForMember(dst => dst.ContactTypeIds, map => map.ResolveUsing(src =>
				{
					var result = new List<int>();
					if (!string.IsNullOrEmpty(src.ContactsTypes))
					{
						src.ContactsTypes.Split('^').ToList().ConvertAll(int.Parse);
					}
					return result;
				}));
			CreateMap<ContactTypeInfo, ContactType>();
			CreateMap<ContactNoteInfo, ContactNote>();
			CreateMap<ContactResultInfo, ContactResult>();

			CreateMap<ContactLocationInfo, ContactLocation>();
			CreateMap<ContactAreaInfo, ContactArea>();
			CreateMap<PropertyTypeInfo, PropertyType>();
			CreateMap<LifeStyleInfo, LifeStyle>();
			CreateMap<ChannelInfo, Channel>();
			CreateMap<ClientCustomerTypeInfo, ClientCustomerType>();
			CreateMap<PropertyDescriptionTypeInfo, PropertyDescriptionType>();
			CreateMap<ContactPhoneTypeInfo, ContactPhoneType>();
			CreateMap<ContactRelationshipTypeInfo, ContactRelationshipType>();

			CreateMap<Contact, ContactInfo>()
				.ForMember(dst => dst.IdContactGroup, map => map.NullSubstitute(0))
				.ForMember(dst => dst.Birthday,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.Birthday) ? Convert.ToDateTime(src.Birthday) : (DateTime?)null))
				.ForMember(dst => dst.Anniversary,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.Anniversary) ? Convert.ToDateTime(src.Anniversary) : (DateTime?)null))
				.ForMember(dst => dst.PurchaseDate,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.PurchaseDate) ? Convert.ToDateTime(src.PurchaseDate) : (DateTime?)null));

			CreateMap<ContactCompany, ContactCompanyInfo>();
			CreateMap<ContactPreference, ContactPreferenceInfo>();
			CreateMap<ContactPhone, ContactPhoneInfo>();
			CreateMap<ContactEmail, ContactEmailInfo>();
			CreateMap<ContactAddress, ContactAddressInfo>();
			CreateMap<ContactListing, ContactListingInfo>();
			CreateMap<ContactFamilyMember, ContactFamilyMemberInfo>()
				.ForMember(dst => dst.Birthday,
					map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.Birthday) ? Convert.ToDateTime(src.Birthday) : (DateTime?) null));
			CreateMap<ContactType, ContactTypeInfo>();
			CreateMap<ContactNote, ContactNoteInfo>();

			CreateMap<ContactLocation, ContactLocationInfo>();
			CreateMap<ContactArea, ContactAreaInfo>();
			CreateMap<PropertyType, PropertyTypeInfo>();
			CreateMap<LifeStyle, LifeStyleInfo>();
			CreateMap<Channel, ChannelInfo>();
			CreateMap<ClientCustomerType, ClientCustomerTypeInfo>();
			CreateMap<PropertyDescriptionType, PropertyDescriptionTypeInfo>();
		}
	}
}
