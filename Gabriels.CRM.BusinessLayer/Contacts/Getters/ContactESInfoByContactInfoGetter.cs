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

			await PopulateFromEntity(contactESInfo, contactInfo);

			return contactESInfo;
		}

		private async Task PopulateFromDBEntity(ContactESInfo contactESInfo, ContactInfo dbContactInfo)
		{
			if (dbContactInfo.IdPurchaseType.HasValue)
			{
				contactESInfo.PurchaseType = await _metadataMapperFactory.ContactPurchaseTypeMetadataMapper.GetMetadataKeyByIdAsync(dbContactInfo.IdPurchaseType.Value);
			}

			if (dbContactInfo.IdLeadStatus.HasValue)
			{
				if (contactESInfo.Lead == null) contactESInfo.Lead = new LeadContainerESInfo();

				contactESInfo.Lead.Status = await _metadataMapperFactory.LeadStatusMetadataMapper.GetMetadataKeyByIdAsync(dbContactInfo.IdLeadStatus.Value);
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

			var ResidentialBuyer = dbContactInfo.Preference != null ? Mapper.Map<ResidentialBuyerESInfo>(dbContactInfo.Preference) : null;
			var CommercialBuyer = dbContactInfo.Preference != null ? Mapper.Map<CommercialBuyerESInfo>(dbContactInfo.Preference) : null;
			var Seller = dbContactInfo.SellerPreference != null ? Mapper.Map<SellerESInfo>(dbContactInfo.SellerPreference) : null;
			var Renter = dbContactInfo.RenterPreference != null ? Mapper.Map<RenterESInfo>(dbContactInfo.RenterPreference) : null;
			var Landlord = dbContactInfo.LandlordPreference != null ? Mapper.Map<LandlordESInfo>(dbContactInfo.LandlordPreference) : null;

			if (ResidentialBuyer != null || CommercialBuyer != null || Seller != null || Renter != null || Landlord != null)
			{
				contactESInfo.Preference = new PreferenceContainerESInfo
				{
					ResidentialBuyer = dbContactInfo.Preference != null ? Mapper.Map<ResidentialBuyerESInfo>(dbContactInfo.Preference) : null,
					CommercialBuyer = dbContactInfo.Preference != null ? Mapper.Map<CommercialBuyerESInfo>(dbContactInfo.Preference) : null,
					Seller = dbContactInfo.SellerPreference != null ? Mapper.Map<SellerESInfo>(dbContactInfo.SellerPreference) : null,
					Renter = dbContactInfo.RenterPreference != null ? Mapper.Map<RenterESInfo>(dbContactInfo.RenterPreference) : null,
					Landlord = dbContactInfo.LandlordPreference != null ? Mapper.Map<LandlordESInfo>(dbContactInfo.LandlordPreference) : null
				};

				if (contactESInfo.Preference.ResidentialBuyer != null)
				{
					contactESInfo.Preference.ResidentialBuyer.Listings = Mapper.Map<IEnumerable<AddressESInfo>>(dbContactInfo.Listings);

					if (dbContactInfo.Preference != null && dbContactInfo.Preference.IdLevelOfInterest.HasValue)
					{
						contactESInfo.Preference.ResidentialBuyer.LevelOfInterest = await _metadataMapperFactory.LeadStatusMetadataMapper.GetMetadataKeyByIdAsync(dbContactInfo.Preference.IdLevelOfInterest.Value);
					}

					if (dbContactInfo.Preference != null && dbContactInfo.Preference.IdPropertyPurpose.HasValue)
					{
						contactESInfo.Preference.ResidentialBuyer.PropertyPurpose = await _metadataMapperFactory.PropertyPurposeMetadataMapper.GetMetadataKeyByIdAsync(dbContactInfo.Preference.IdPropertyPurpose.Value);
					}

					if (!dbContactInfo.LifeStyles.IsNullOrEmpty())
					{
						contactESInfo.Preference.ResidentialBuyer.LifeStyles = await _metadataMapperFactory.LifestyleMetadataMapper.GetMetadataKeysByIdsAsync(dbContactInfo.LifeStyles.ConvertAll(item => item.IdLifeStyle));
					}

					if (!dbContactInfo.Channels.IsNullOrEmpty())
					{
						contactESInfo.Preference.ResidentialBuyer.Channel = await _metadataMapperFactory.ChannelMetadataMapper.GetMetadataKeyByIdAsync(dbContactInfo.Channels.ConvertAll(item => item.IdChannel).First());
					}

					if (!dbContactInfo.PropertyTypes.IsNullOrEmpty())
					{
						contactESInfo.Preference.ResidentialBuyer.PropertyTypes = await _metadataMapperFactory.PropertyTypeMetadataMapper.GetMetadataKeysByIdsAsync(dbContactInfo.PropertyTypes.ConvertAll(item => item.IdPropertyType));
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
				}

				if (contactESInfo.Preference.CommercialBuyer != null)
				{
					if (!dbContactInfo.ClientCustomerTypes.IsNullOrEmpty())
					{
						contactESInfo.Preference.CommercialBuyer.CustomerTypes = await _metadataMapperFactory.ClientCustomerTypeMetadataMapper.GetMetadataKeysByIdsAsync(dbContactInfo.ClientCustomerTypes.ConvertAll(item => item.IdClientCustomerType));
					}
					if (!dbContactInfo.PropertyDescriptionTypes.IsNullOrEmpty())
					{
						contactESInfo.Preference.CommercialBuyer.PropertyDescriptionTypes = await _metadataMapperFactory.PropertyDescriptionTypeMetadataMapper.GetMetadataKeysByIdsAsync(dbContactInfo.PropertyDescriptionTypes.ConvertAll(item => item.IdPropertyDescriptionType));
					}
				}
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
				contactESInfo.Phones = null;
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
				contactESInfo.FamilyMembers = null;
			}

			if (contactESInfo.Tags.IsNullOrEmpty()) contactESInfo.Tags = null;
			if (contactESInfo.Emails.IsNullOrEmpty()) contactESInfo.Emails = null;
			if (contactESInfo.Addresses.IsNullOrEmpty()) contactESInfo.Addresses = null;
			if (contactESInfo.Areas.IsNullOrEmpty()) contactESInfo.Areas = null;

		}

		private async Task PopulateFromEntity(ContactESInfo contactESInfo, ContactInfo contactInfo)
		{
			if (contactInfo != null)
			{

			}
		}
	}
}