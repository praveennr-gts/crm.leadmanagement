using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Castle.Core.Internal;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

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

		public async Task<ContactESInfo> GetRecordAsync(ContactInfo contactInfo)
		{
			var contactESInfo = Mapper.Map<ContactESInfo>(contactInfo);

			if (!contactInfo.ContactTags.IsNullOrEmpty())

				if (contactInfo.IdPurchaseType.HasValue)
				{
					contactESInfo.PurchaseType = await _metadataMapperFactory.ContactPurchaseTypeMetadataMapper.GetMetadataKeyByIdAsync(contactInfo.IdPurchaseType.Value);
				}

			if (contactInfo.IdLeadStatus.HasValue)
			{
				contactESInfo.Lead.Status = await _metadataMapperFactory.LeadStatusMetadataMapper.GetMetadataKeyByIdAsync(contactInfo.IdLeadStatus.Value);
			}

			if (contactInfo.IdLeadType.HasValue)
			{
				contactESInfo.Lead.Type = await _metadataMapperFactory.LeadTypeMetadataMapper.GetMetadataKeyByIdAsync(contactInfo.IdLeadType.Value);
			}

			if (contactInfo.ContactTypes != null)
			{
				contactESInfo.Types = await _metadataMapperFactory.ContactTypeMetadataMapper.GetMetadataKeysByIdsAsync(contactInfo.ContactTypes.ConvertAll(item => item.IdContactType));
			}

			contactESInfo.Preference = new PreferenceContainerESInfo
			{
				ResidentialBuyer = contactInfo.Preference != null ? Mapper.Map<ResidentialBuyerESInfo>(contactInfo.Preference) : null,
				CommercialBuyer = contactInfo.Preference != null ? Mapper.Map<CommercialBuyerESInfo>(contactInfo.Preference) : null,
				Seller = contactInfo.SellerPreference != null ? Mapper.Map<SellerESInfo>(contactInfo.SellerPreference) : null,
				Renter = contactInfo.RenterPreference != null ? Mapper.Map<RenterESInfo>(contactInfo.RenterPreference) : null,
				Landlord = contactInfo.LandlordPreference != null ? Mapper.Map<LandlordESInfo>(contactInfo.LandlordPreference) : null
			};

			if (contactESInfo.Preference.ResidentialBuyer != null)
			{
				contactESInfo.Preference.ResidentialBuyer.Listings = Mapper.Map<IEnumerable<AddressESInfo>>(contactInfo.Listings);

				if (contactInfo.Preference != null && contactInfo.Preference.IdLevelOfInterest.HasValue)
				{
					contactESInfo.Preference.ResidentialBuyer.LevelOfInterest = await _metadataMapperFactory.LeadStatusMetadataMapper.GetMetadataKeyByIdAsync(contactInfo.Preference.IdLevelOfInterest.Value);
				}

				if (contactInfo.LifeStyles != null)
				{
					contactESInfo.Preference.ResidentialBuyer.LifeStyles = await _metadataMapperFactory.LifestyleMetadataMapper.GetMetadataKeysByIdsAsync(contactInfo.LifeStyles.ConvertAll(item => item.IdLifeStyle));
				}

				if (contactInfo.Channels != null && contactInfo.Channels.Any())
				{
					contactESInfo.Preference.ResidentialBuyer.Channel = await _metadataMapperFactory.ChannelMetadataMapper.GetMetadataKeyByIdAsync(contactInfo.Channels.ConvertAll(item => item.IdChannel).First());
				}

				if (contactInfo.PropertyTypes != null)
				{
					contactESInfo.Preference.ResidentialBuyer.PropertyTypes = await _metadataMapperFactory.PropertyTypeMetadataMapper.GetMetadataKeysByIdsAsync(contactInfo.PropertyTypes.ConvertAll(item => item.IdPropertyType));
				}

				if (contactInfo.Locations != null)
				{
					var regions = await _dxServiceProxyBL.GetRegionsByRegionIdsAsync(contactInfo.Locations.ConvertAll(item => item.Region != null ? decimal.Parse(item.Region.Split(':')[0]) : 0));

					contactESInfo.Preference.ResidentialBuyer.Locations = regions.ToList().ConvertAll(item => item.SEOPath);
				}
			}

			if (contactESInfo.Preference.CommercialBuyer != null)
			{
				if (contactInfo.ClientCustomerTypes != null)
				{
					contactESInfo.Preference.CommercialBuyer.CustomerTypes = await _metadataMapperFactory.ClientCustomerTypeMetadataMapper.GetMetadataKeysByIdsAsync(contactInfo.ClientCustomerTypes.ConvertAll(item => item.IdClientCustomerType));
				}
				if (contactInfo.PropertyDescriptionTypes != null)
				{
					contactESInfo.Preference.CommercialBuyer.PropertyDescriptionTypes = await _metadataMapperFactory.PropertyDescriptionTypeMetadataMapper.GetMetadataKeysByIdsAsync(contactInfo.PropertyDescriptionTypes.ConvertAll(item => item.IdPropertyDescriptionType));
				}
			}

			if (contactESInfo.PhonesESInfo != null)
			{
				contactESInfo.PhonesESInfo.ToList().ForEach(async item =>
				{
					item.Type = await _metadataMapperFactory.ContactPhoneTypeMetadataMapper.GetMetadataKeyByIdAsync(item.IdPhoneType);
				});
			}

			if (contactESInfo.FamilyMembersESInfo != null)
			{
				contactESInfo.FamilyMembersESInfo.ToList().ForEach(async item =>
				{
					item.RelationshipType = await _metadataMapperFactory.ContactRelationshipTypeMetadataMapper.GetMetadataKeyByIdAsync(item.IdContactRelationshipType);
				});
			}

			return contactESInfo;
		}
	}
}