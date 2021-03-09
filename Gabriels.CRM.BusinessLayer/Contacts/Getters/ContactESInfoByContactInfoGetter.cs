using Castle.Core.Internal;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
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

		public async Task<ContactESInfo> GetRecordAsync(ContactInfo dbContactInfo, ContactInfo contactInfo = null)
		{
			var contactESInfo = Mapper.Map<ContactESInfo>(dbContactInfo);

			await PopulateFromDBEntity(contactESInfo, dbContactInfo);

			PopulateFromEntity(contactESInfo, contactInfo);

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
				if (contactESInfo.Lead == null)
				{
					contactESInfo.Lead = new LeadContainerESInfo();
				}

				contactESInfo.ContactStatus = await _metadataMapperFactory.ContactStatusMetadataMapper.GetMetadataKeyByIdAsync(dbContactInfo.IdContactStatus.Value);
			}

			if (dbContactInfo.IdLeadType.HasValue)
			{
				if (contactESInfo.Lead == null)
				{
					contactESInfo.Lead = new LeadContainerESInfo();
				}

				contactESInfo.Lead.Type = await _metadataMapperFactory.LeadTypeMetadataMapper.GetMetadataKeyByIdAsync(
					dbContactInfo.IdLeadType.Value);
				
				contactESInfo.Lead.Name = (await _metadataMapperFactory.LeadTypeMetadataMapper
					.GetRecordByMetadataKeyAsync(contactESInfo.Lead.Type))?.Name; 
				// or just use ? dbContactInfo.LeadTypeName;
				contactESInfo.Lead.Name = string.IsNullOrWhiteSpace(contactESInfo.Lead.Name)
					? dbContactInfo.LeadTypeName
					: string.Empty;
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
				ResidentialBuyer = dbContactInfo.Preference != null
					? Mapper.Map<ResidentialBuyerESInfo>(dbContactInfo.Preference)
					: new ResidentialBuyerESInfo(),
				CommercialBuyer = dbContactInfo.Preference != null
					? Mapper.Map<CommercialBuyerESInfo>(dbContactInfo.Preference)
					: new CommercialBuyerESInfo(),
				Seller = dbContactInfo.SellerPreference != null
					? Mapper.Map<SellerESInfo>(dbContactInfo.SellerPreference)
					: null,
				Renter = dbContactInfo.RenterPreference != null
					? Mapper.Map<RenterESInfo>(dbContactInfo.RenterPreference)
					: null,
				Landlord = dbContactInfo.LandlordPreference != null
					? Mapper.Map<LandlordESInfo>(dbContactInfo.LandlordPreference)
					: null
			};

			contactESInfo.Preference.ResidentialBuyer.Listings = Mapper.Map<IEnumerable<AddressESInfo>>(dbContactInfo.Listings);

			if (dbContactInfo.Preference?.IdLevelOfInterest != null)
			{
				contactESInfo.Preference.ResidentialBuyer.LevelOfInterest = await _metadataMapperFactory
					.LevelOfInterestMetadataMapper.GetMetadataKeyByIdAsync(
						dbContactInfo.Preference.IdLevelOfInterest.Value);
			}

			if (dbContactInfo.LandlordPreference?.IdLevelOfInterest != null)
			{
				contactESInfo.Preference.Landlord.LevelOfInterest = await _metadataMapperFactory
					.LevelOfInterestMetadataMapper.GetMetadataKeyByIdAsync(
						dbContactInfo.LandlordPreference.IdLevelOfInterest.Value);
			}

			if (dbContactInfo.RenterPreference?.IdLevelOfInterest != null)
			{
				contactESInfo.Preference.Renter.LevelOfInterest = await _metadataMapperFactory
					.LevelOfInterestMetadataMapper.GetMetadataKeyByIdAsync(
						dbContactInfo.RenterPreference.IdLevelOfInterest.Value);
			}

			if (dbContactInfo.SellerPreference?.IdLevelOfInterest != null)
			{
				contactESInfo.Preference.Seller.LevelOfInterest = await _metadataMapperFactory
					.LevelOfInterestMetadataMapper.GetMetadataKeyByIdAsync(
						dbContactInfo.SellerPreference.IdLevelOfInterest.Value);
			}

			if (dbContactInfo.Preference?.IdPropertyPurpose != null)
			{
				contactESInfo.Preference.ResidentialBuyer.PropertyPurpose = await _metadataMapperFactory
					.PropertyPurposeMetadataMapper.GetMetadataKeyByIdAsync(
						dbContactInfo.Preference.IdPropertyPurpose.Value);
			}

			if (!dbContactInfo.LifeStyles.IsNullOrEmpty())
			{
				contactESInfo.Preference.ResidentialBuyer.LifeStyles = await _metadataMapperFactory
					.LifestyleMetadataMapper.GetMetadataKeysByIdsAsync(
						dbContactInfo.LifeStyles.ConvertAll(item => item.IdLifeStyle));
			}
			else
			{
				contactESInfo.Preference.ResidentialBuyer.LifeStyles = new List<string>();
			}

			if (!dbContactInfo.Channels.IsNullOrEmpty())
			{
				contactESInfo.Preference.ResidentialBuyer.Channel = await _metadataMapperFactory
					.ChannelMetadataMapper.GetMetadataKeyByIdAsync(
						dbContactInfo.Channels.ConvertAll(item => item.IdChannel).First());
			}

			if (!dbContactInfo.PropertyTypes.IsNullOrEmpty())
			{
				contactESInfo.Preference.ResidentialBuyer.PropertyTypes = await _metadataMapperFactory
					.PropertyTypeMetadataMapper.GetMetadataKeysByIdsAsync(
						dbContactInfo.PropertyTypes.ConvertAll(item => item.IdPropertyType));
			}
			else
			{
				contactESInfo.Preference.ResidentialBuyer.PropertyTypes = new List<string>();
			}

			if (!dbContactInfo.Locations.IsNullOrEmpty())
			{
				var regions = (await _dxServiceProxyBL.GetRegionsByRegionIdsAsync(
					dbContactInfo.Locations.Select(l => l.IdRegion))).ToList();
				
				if (!regions.IsNullOrEmpty())
				{
					regions = regions.Where(item => item != null).ToList();
					if (regions.Any())
					{
						contactESInfo.Preference.ResidentialBuyer.Locations = regions.ConvertAll(item => item.SEOPath);
					}
				}
			}
			else
			{
				contactESInfo.Preference.ResidentialBuyer.Locations = new List<string>();
			}

			if (!dbContactInfo.ClientCustomerTypes.IsNullOrEmpty())
			{
				contactESInfo.Preference.CommercialBuyer.CustomerTypes = await _metadataMapperFactory
					.ClientCustomerTypeMetadataMapper.GetMetadataKeysByIdsAsync(
						dbContactInfo.ClientCustomerTypes.ConvertAll(item => item.IdClientCustomerType));
			}
			else
			{
				contactESInfo.Preference.CommercialBuyer.CustomerTypes = new List<string>();
			}

			if (!dbContactInfo.PropertyDescriptionTypes.IsNullOrEmpty())
			{
				contactESInfo.Preference.CommercialBuyer.PropertyDescriptionTypes = await _metadataMapperFactory
					.PropertyDescriptionTypeMetadataMapper.GetMetadataKeysByIdsAsync(
						dbContactInfo.PropertyDescriptionTypes.ConvertAll(item => item.IdPropertyDescriptionType));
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
					item.RelationshipType = await _metadataMapperFactory.ContactRelationshipTypeMetadataMapper
						.GetMetadataKeyByIdAsync(item.IdContactRelationshipType);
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

		private void PopulateFromEntity(ContactESInfo contactESInfo, ContactInfo contactInfo)
		{
			if (contactInfo != null)
			{
				// TODO: should we remove this method?!
			}
		}
	}
}