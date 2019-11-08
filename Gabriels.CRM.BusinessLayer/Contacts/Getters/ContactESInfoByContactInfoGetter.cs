using Castle.Core.Internal;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts.Getters
{
	public class ContactESInfoByContactInfoGetter : BaseBL, IContactESInfoByContactInfoGetter
	{
		private readonly IDXServiceProxyBL _dxServiceProxyBL;
		private readonly IMetadataMapperFactory _metadataMapperFactory;

		public ContactESInfoByContactInfoGetter(IMetadataMapperFactory metadataMapperFactory, IDXServiceProxyBL dxServiceProxyBL)
		{
			_metadataMapperFactory = metadataMapperFactory;
			_dxServiceProxyBL = dxServiceProxyBL;
		}

		public async Task<string> GetMetadataKeyByIdAsync(Type type, int id)
		{
			var keys = await GetMetadataKeysByIdsAsync(type, new List<int> { id });
			return keys.First();
		}

		public async Task<IEnumerable<string>> GetMetadataKeysByIdsAsync(Type type, IEnumerable<int> ids)
		{
			if (type == typeof(Channel))
				return await _metadataMapperFactory.ChannelMetadataMapper.GetMetadataKeysByIdsAsync(ids);

			if (type == typeof(ClientCustomerType))
				return await _metadataMapperFactory.ClientCustomerTypeMetadataMapper.GetMetadataKeysByIdsAsync(ids);

			if (type == typeof(ContactPhone))
				return await _metadataMapperFactory.ContactPhoneTypeMetadataMapper.GetMetadataKeysByIdsAsync(ids);

			if (type == typeof(ContactPurchaseType))
				return await _metadataMapperFactory.ContactPurchaseTypeMetadataMapper.GetMetadataKeysByIdsAsync(ids);

			if (type == typeof(ContactRelationshipType))
				return await _metadataMapperFactory.ContactRelationshipTypeMetadataMapper.GetMetadataKeysByIdsAsync(ids);

			if (type == typeof(ContactStatus))
				return await _metadataMapperFactory.ContactStatusMetadataMapper.GetMetadataKeysByIdsAsync(ids);

			if (type == typeof(ContactType))
				return await _metadataMapperFactory.ContactTypeMetadataMapper.GetMetadataKeysByIdsAsync(ids);

			if (type == typeof(LeadType))
				return await _metadataMapperFactory.LeadTypeMetadataMapper.GetMetadataKeysByIdsAsync(ids);

			if (type == typeof(LifeStyle))
				return await _metadataMapperFactory.LifestyleMetadataMapper.GetMetadataKeysByIdsAsync(ids);

			if (type == typeof(PropertyDescriptionType))
				return await _metadataMapperFactory.PropertyDescriptionTypeMetadataMapper.GetMetadataKeysByIdsAsync(ids);

			if (type == typeof(PropertyPurpose))
				return await _metadataMapperFactory.PropertyPurposeMetadataMapper.GetMetadataKeysByIdsAsync(ids);

			if (type == typeof(PropertyType))
				return await _metadataMapperFactory.PropertyTypeMetadataMapper.GetMetadataKeysByIdsAsync(ids);

			return new List<string>();
		}

		public async Task<ContactESInfo> GetRecordAsync(ContactInfo dbContactInfo, ContactInfo contactInfo = null)
		{
			var contactESInfo = Mapper.Map<ContactESInfo>(dbContactInfo);
			
			await PopulateFromDBEntity(contactESInfo, dbContactInfo);

			await PopulateFromEntity(contactESInfo, contactInfo);

			return contactESInfo;
		}

		private async Task PopulateFromDBEntity(ContactESInfo contactESInfo, ContactInfo dbContactInfo)
		{
			if (dbContactInfo.IdPurchaseType.HasValue)
			{
				contactESInfo.PurchaseType = await _metadataMapperFactory.ContactPurchaseTypeMetadataMapper.GetMetadataKeyByIdAsync(dbContactInfo.IdPurchaseType.Value);
			}

			if (dbContactInfo.IdContactStatus.HasValue)
			{
				if (contactESInfo.Lead == null) contactESInfo.Lead = new LeadContainerESInfo();

				contactESInfo.ContactStatus = await _metadataMapperFactory.ContactStatusMetadataMapper.GetMetadataKeyByIdAsync(dbContactInfo.IdContactStatus.Value);
			}

			if (dbContactInfo.IdLeadType.HasValue)
			{
				if (contactESInfo.Lead == null) contactESInfo.Lead = new LeadContainerESInfo();

				contactESInfo.Lead.Type = await _metadataMapperFactory.LeadTypeMetadataMapper.GetMetadataKeyByIdAsync(dbContactInfo.IdLeadType.Value);
			}

			if (!dbContactInfo.ContactTypes.IsNullOrEmpty())
			{
				contactESInfo.Types = await _metadataMapperFactory.ContactTypeMetadataMapper.GetMetadataKeysByIdsAsync(dbContactInfo.ContactTypes.ConvertAll(item => item.IdContactType));
			}
			else
			{
				contactESInfo.Types = new List<string>();
			}

			contactESInfo.Preference = new PreferenceContainerESInfo
			{
				ResidentialBuyer = dbContactInfo.Preference != null ? Mapper.Map<ResidentialBuyerESInfo>(dbContactInfo.Preference) : new ResidentialBuyerESInfo(),
				CommercialBuyer = dbContactInfo.Preference != null ? Mapper.Map<CommercialBuyerESInfo>(dbContactInfo.Preference) : new CommercialBuyerESInfo(),
				Seller = dbContactInfo.SellerPreference != null ? Mapper.Map<SellerESInfo>(dbContactInfo.SellerPreference) : null,
				Renter = dbContactInfo.RenterPreference != null ? Mapper.Map<RenterESInfo>(dbContactInfo.RenterPreference) : null,
				Landlord = dbContactInfo.LandlordPreference != null ? Mapper.Map<LandlordESInfo>(dbContactInfo.LandlordPreference) : null
			};

			contactESInfo.Preference.ResidentialBuyer.Listings = Mapper.Map<IEnumerable<AddressESInfo>>(dbContactInfo.Listings);

			if (dbContactInfo.Preference != null && dbContactInfo.Preference.IdLevelOfInterest.HasValue)
			{
				contactESInfo.Preference.ResidentialBuyer.LevelOfInterest = await _metadataMapperFactory.ContactStatusMetadataMapper.GetMetadataKeyByIdAsync(dbContactInfo.Preference.IdLevelOfInterest.Value);
			}

			if (dbContactInfo.Preference != null && dbContactInfo.Preference.IdPropertyPurpose.HasValue)
			{
				contactESInfo.Preference.ResidentialBuyer.PropertyPurpose = await _metadataMapperFactory.PropertyPurposeMetadataMapper.GetMetadataKeyByIdAsync(dbContactInfo.Preference.IdPropertyPurpose.Value);
			}

			if (!dbContactInfo.LifeStyles.IsNullOrEmpty())
			{
				contactESInfo.Preference.ResidentialBuyer.LifeStyles = await _metadataMapperFactory.LifestyleMetadataMapper.GetMetadataKeysByIdsAsync(dbContactInfo.LifeStyles.ConvertAll(item => item.IdLifeStyle));
			}
			else
			{
				contactESInfo.Preference.ResidentialBuyer.LifeStyles = new List<string>();
			}

			if (!dbContactInfo.Channels.IsNullOrEmpty())
			{
				contactESInfo.Preference.ResidentialBuyer.Channel = await _metadataMapperFactory.ChannelMetadataMapper.GetMetadataKeyByIdAsync(dbContactInfo.Channels.ConvertAll(item => item.IdChannel).First());
			}

			if (!dbContactInfo.PropertyTypes.IsNullOrEmpty())
			{
				contactESInfo.Preference.ResidentialBuyer.PropertyTypes = await _metadataMapperFactory.PropertyTypeMetadataMapper.GetMetadataKeysByIdsAsync(dbContactInfo.PropertyTypes.ConvertAll(item => item.IdPropertyType));
			}
			else
			{
				contactESInfo.Preference.ResidentialBuyer.PropertyTypes = new List<string>();
			}

			if (!dbContactInfo.Locations.IsNullOrEmpty())
			{
				var regions = await _dxServiceProxyBL.GetRegionsByRegionIdsAsync(dbContactInfo.Locations.ConvertAll(item => item.Region != null ? decimal.Parse(item.Region.Split(':')[0]) : 0));

				if (!regions.IsNullOrEmpty())
				{
					regions = regions.Where(item => item != null);
					if (regions.Any())
					{
						contactESInfo.Preference.ResidentialBuyer.Locations = regions.ToList().ConvertAll(item => item.SEOPath);
					}
				}
			}
			else
			{
				contactESInfo.Preference.ResidentialBuyer.Locations = new List<string>();
			}

			if (!dbContactInfo.ClientCustomerTypes.IsNullOrEmpty())
			{
				contactESInfo.Preference.CommercialBuyer.CustomerTypes = await _metadataMapperFactory.ClientCustomerTypeMetadataMapper.GetMetadataKeysByIdsAsync(dbContactInfo.ClientCustomerTypes.ConvertAll(item => item.IdClientCustomerType));
			}
			else
			{
				contactESInfo.Preference.CommercialBuyer.CustomerTypes = new List<string>();
			}

			if (!dbContactInfo.PropertyDescriptionTypes.IsNullOrEmpty())
			{
				contactESInfo.Preference.CommercialBuyer.PropertyDescriptionTypes = await _metadataMapperFactory.PropertyDescriptionTypeMetadataMapper.GetMetadataKeysByIdsAsync(dbContactInfo.PropertyDescriptionTypes.ConvertAll(item => item.IdPropertyDescriptionType));
			}
			else
			{
				contactESInfo.Preference.CommercialBuyer.PropertyDescriptionTypes = new List<string>();
			}

			if (!contactESInfo.Phones.IsNullOrEmpty())
			{
				contactESInfo.Phones.ToList().ForEach(async item =>
				{
					item.Type = await _metadataMapperFactory.ContactPhoneTypeMetadataMapper.GetMetadataKeyByIdAsync(item.IdPhoneType);
				});
			}
			else
			{
				contactESInfo.Phones = new List<PhoneESInfo>();
			}

			if (!contactESInfo.FamilyMembers.IsNullOrEmpty())
			{
				contactESInfo.FamilyMembers.ToList().ForEach(async item =>
				{
					item.RelationshipType = await _metadataMapperFactory.ContactRelationshipTypeMetadataMapper.GetMetadataKeyByIdAsync(item.IdContactRelationshipType);
				});
			}
			else
			{
				contactESInfo.FamilyMembers = new List<FamilyMemberESInfo>();
			}

			if (contactESInfo.Tags.IsNullOrEmpty()) contactESInfo.Tags = new List<string>();
			if (contactESInfo.Emails.IsNullOrEmpty()) contactESInfo.Emails = new List<EmailESInfo>();
			if (contactESInfo.Addresses.IsNullOrEmpty()) contactESInfo.Addresses = new List<AddressESInfo>();
		}

		private async Task PopulateFromEntity(ContactESInfo contactESInfo, ContactInfo contactInfo)
		{
			if (contactInfo != null)
			{

			}
		}
	}
}