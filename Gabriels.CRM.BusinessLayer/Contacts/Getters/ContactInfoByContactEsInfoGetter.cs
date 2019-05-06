using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Castle.Core.Internal;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts.Getters
{
	public class ContactInfoByContactESInfoGetter : BaseBL, IContactInfoByContactESInfoGetter
	{
		private readonly IContactsDAL _contactsDAL;
		private readonly IDXServiceProxyBL _dxServiceProxyBL;
		private readonly IMetadataMapperFactory _metadataMapperFactory;

		public ContactInfoByContactESInfoGetter(IContactsDAL contactsDAL, IDXServiceProxyBL dxServiceProxyBL, IMetadataMapperFactory metadataMapperFactory)
		{
			_contactsDAL = contactsDAL;
			_dxServiceProxyBL = dxServiceProxyBL;
			_metadataMapperFactory = metadataMapperFactory;
		}

		public async Task<ContactInfo> GetRecordAsync(ContactESInfo contactESInfo)
		{
			var contactInfo = Mapper.Map<ContactInfo>(contactESInfo);

			if (!contactESInfo.Tags.IsNullOrEmpty())
			{
				contactInfo.ContactTags = (List<ContactTagInfo>)await _contactsDAL.GetTagsByKeysAsync(contactESInfo.Tags.ToList().ConvertAll(item => new StringValueInfo { Value = item }));
			}

			if (contactESInfo.ContactGroup != null)
			{
				var group = (await _contactsDAL.GetContactGroupsByKeysAsync(new List<StringValueInfo> { new StringValueInfo { Value = contactESInfo.ContactGroup } })).FirstOrDefault();
				if (group != null)
				{
					contactInfo.ContactGroupName = group.Name;
				}
			}

			if (!string.IsNullOrEmpty(contactESInfo.PurchaseType))
			{
				var record = await _metadataMapperFactory.ContactPurchaseTypeMetadataMapper.GetRecordByMetadataKeyAsync(contactESInfo.PurchaseType);

				if (record != null)
				{
					contactInfo.PurchaseName = record.Name;
				}
			}

			if (contactESInfo.Lead != null && !string.IsNullOrEmpty(contactESInfo.Lead.Status))
			{
				var record = await _metadataMapperFactory.LeadStatusMetadataMapper.GetRecordByMetadataKeyAsync(contactESInfo.Lead.Status);

				if (record != null)
				{
					contactInfo.LeadStatusName = record.Name;
				}
			}

			if (contactESInfo.Lead != null && !string.IsNullOrEmpty(contactESInfo.Lead.Type))
			{
				var record = await _metadataMapperFactory.LeadTypeMetadataMapper.GetRecordByMetadataKeyAsync(contactESInfo.Lead.Type);

				if (record != null)
				{
					contactInfo.LeadTypeName = record.Name;
				}
			}

			if (!contactESInfo.Types.IsNullOrEmpty())
			{
				var records = await _metadataMapperFactory.ContactTypeMetadataMapper.GetRecordsByMetadataKeysAsync(contactESInfo.Types);
				contactInfo.ContactTypes = Mapper.Map<List<ContactTypeInfo>>(records);
			}

			if (contactESInfo.Preference != null)
			{
				if (contactESInfo.Preference.ResidentialBuyer != null || contactESInfo.Preference.CommercialBuyer != null)
				{
					var preference = Mapper.Map<ContactPreferenceInfo>(contactESInfo.Preference.ResidentialBuyer);

					contactInfo.Preference = Mapper.Map(contactESInfo.Preference.CommercialBuyer, preference);
				}

				if (contactESInfo.Preference.Seller != null)
				{
					contactInfo.SellerPreference = Mapper.Map<SellerPreferenceInfo>(contactESInfo.Preference.Seller);
				}

				if (contactESInfo.Preference.Renter != null)
				{
					contactInfo.RenterPreference = Mapper.Map<RenterPreferenceInfo>(contactESInfo.Preference.Renter);
				}

				if (contactESInfo.Preference.Landlord != null)
				{
					contactInfo.LandlordPreference = Mapper.Map<LandlordPreferenceInfo>(contactESInfo.Preference.Landlord);
				}
			}

			if (contactESInfo.Preference != null)
			{
				if (contactESInfo.Preference.ResidentialBuyer != null)
				{
					contactInfo.Listings = Mapper.Map<List<ContactListingInfo>>(contactESInfo.Preference.ResidentialBuyer.Listings);

					if (!string.IsNullOrEmpty(contactESInfo.Preference.ResidentialBuyer.LevelOfInterest))
					{
						var record = await _metadataMapperFactory.LeadStatusMetadataMapper.GetRecordByMetadataKeyAsync(contactESInfo.Preference.ResidentialBuyer.LevelOfInterest);

						if (record != null)
						{
							contactInfo.Preference.IdLevelOfInterest = record.IdLeadStatus;
						}
					}

					if (!string.IsNullOrEmpty(contactESInfo.Preference.ResidentialBuyer.PropertyPurpose))
					{
						var record = await _metadataMapperFactory.PropertyPurposeMetadataMapper.GetRecordByMetadataKeyAsync(contactESInfo.Preference.ResidentialBuyer.PropertyPurpose);

						if (record != null)
						{
							contactInfo.Preference.IdPropertyPurpose = record.IdPropertyPurpose;
						}
					}

					if (!contactESInfo.Preference.ResidentialBuyer.LifeStyles.IsNullOrEmpty())
					{
						var records = await _metadataMapperFactory.LifestyleMetadataMapper.GetRecordsByMetadataKeysAsync(contactESInfo.Preference.ResidentialBuyer.LifeStyles);
						contactInfo.LifeStyles = Mapper.Map<List<LifeStyleInfo>>(records);
					}

					if (!string.IsNullOrEmpty(contactESInfo.Preference.ResidentialBuyer.Channel))
					{
						var records = await _metadataMapperFactory.ChannelMetadataMapper.GetRecordsByMetadataKeysAsync(new List<string> { contactESInfo.Preference.ResidentialBuyer.Channel });
						contactInfo.Channels = Mapper.Map<List<ChannelInfo>>(records);
					}

					if (!contactESInfo.Preference.ResidentialBuyer.PropertyTypes.IsNullOrEmpty())
					{
						var records = await _metadataMapperFactory.PropertyTypeMetadataMapper.GetRecordsByMetadataKeysAsync(contactESInfo.Preference.ResidentialBuyer.PropertyTypes);
						contactInfo.PropertyTypes = Mapper.Map<List<PropertyTypeInfo>>(records);
					}

					if (!contactESInfo.Preference.ResidentialBuyer.Locations.IsNullOrEmpty())
					{
						var regions = await _dxServiceProxyBL.GetRegionsBySeoPathsAsync(contactESInfo.Preference.ResidentialBuyer.Locations);

						contactInfo.Locations = regions.ToList().ConvertAll(item => new ContactLocationInfo
						{
							Name = string.Format("{0}, {1}, {2}", item.City, item.StateAbbreviation, item.CountryAbbreviation),
							Region = string.Format("{0}:{1}", item.EndecaId, item.CityRegionId)
						});
					}
				}

				if (contactESInfo.Preference.CommercialBuyer != null)
				{
					if (!contactESInfo.Preference.CommercialBuyer.CustomerTypes.IsNullOrEmpty())
					{
						var records = await _metadataMapperFactory.ClientCustomerTypeMetadataMapper.GetRecordsByMetadataKeysAsync(contactESInfo.Preference.CommercialBuyer.CustomerTypes);
						contactInfo.ClientCustomerTypes = Mapper.Map<List<ClientCustomerTypeInfo>>(records);
					}
					if (!contactESInfo.Preference.CommercialBuyer.PropertyDescriptionTypes.IsNullOrEmpty())
					{
						var records = await _metadataMapperFactory.PropertyDescriptionTypeMetadataMapper.GetRecordsByMetadataKeysAsync(contactESInfo.Preference.CommercialBuyer.PropertyDescriptionTypes);
						contactInfo.PropertyDescriptionTypes = Mapper.Map<List<PropertyDescriptionTypeInfo>>(records);
					}
				}
			}

			if (!contactInfo.Phones.IsNullOrEmpty())
			{
				contactInfo.Phones.ToList().ForEach(async item =>
				{
					var record = await _metadataMapperFactory.ContactPhoneTypeMetadataMapper.GetRecordByMetadataKeyAsync(item.Type);

					if (record != null)
					{
						item.IdPhoneType = record.IdPhoneType;
					}
				});
			}

			if (!contactInfo.FamilyMembers.IsNullOrEmpty())
			{
				contactInfo.FamilyMembers.ToList().ForEach(async item =>
				{
					var record = await _metadataMapperFactory.ContactRelationshipTypeMetadataMapper.GetRecordByMetadataKeyAsync(item.Type);
					if (record != null)
					{
						item.IdContactRelationshipType = record.IdContactRelationshipType;
					}
				});
			}

			return contactInfo;
		}
	}
}