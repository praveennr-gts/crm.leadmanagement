using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.ContactsES.MetadataMappers.Abstract;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;

namespace Gabriels.CRM.BusinessLayer.ContactsES
{
	public class ContactsESBL : BaseBL, IContactsESBL
	{
		private readonly IContactsDAL _contactsDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IConfigurationBL _configurationBL;
		private readonly IDXServiceProxyBL _dxServiceProxyBL;
		private readonly IMetadataMapperFactory _metadataMapperFactory;

		public ContactsESBL(IContactsDAL contactsDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider,
			IConfigurationBL configurationBL, IDXServiceProxyBL dxServiceProxyBL, IMetadataMapperFactory metadataMapperFactory)
		{
			_contactsDAL = contactsDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
			_configurationBL = configurationBL;
			_dxServiceProxyBL = dxServiceProxyBL;
			_metadataMapperFactory = metadataMapperFactory;
		}

		public async Task<IEnumerable<int>> GetAllContactsIdsAsync()
		{
			return await _contactsDAL.GetAllContactsIdsAsync();
		}

		public async Task<ContactESInfo> GetContactESInfoFromDbByIdContact(int idContact)
		{
			var contactInfo = await _contactsDAL.GetContactByIdContactAsync(idContact, isAdminMode: true);
		

			var contactESInfo = Mapper.Map<ContactESInfo>(contactInfo);

			if (contactInfo.IdPurchaseType.HasValue)
			{
				contactESInfo.PurchaseType = _metadataMapperFactory.ContactPurchaseTypeMetadataMapper.GetMetadataKeyById(contactInfo.IdPurchaseType.Value);
			}

			if (contactInfo.IdLeadStatus.HasValue)
			{
				contactESInfo.Lead.Status = _metadataMapperFactory.LeadStatusMetadataMapper.GetMetadataKeyById(contactInfo.IdLeadStatus.Value);
			}

			if (contactInfo.IdLeadType.HasValue)
			{
				contactESInfo.Lead.Type = _metadataMapperFactory.LeadTypeMetadataMapper.GetMetadataKeyById(contactInfo.IdLeadType.Value);
			}

			if (contactInfo.ContactTypes != null)
			{
				contactESInfo.Types = _metadataMapperFactory.ContactTypeMetadataMapper.GetMetadataKeysByIds(contactInfo.ContactTypes.ConvertAll(item => item.IdContactType));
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
					contactESInfo.Preference.ResidentialBuyer.LevelOfInterest = _metadataMapperFactory.LeadStatusMetadataMapper.GetMetadataKeyById(contactInfo.Preference.IdLevelOfInterest.Value);
				}

				if (contactInfo.LifeStyles != null)
				{
					contactESInfo.Preference.ResidentialBuyer.LifeStyles = _metadataMapperFactory.LifestyleMetadataMapper.GetMetadataKeysByIds(contactInfo.LifeStyles.ConvertAll(item => item.IdLifeStyle));
				}

				if (contactInfo.Channels != null && contactInfo.Channels.Any())
				{
					contactESInfo.Preference.ResidentialBuyer.Channel = _metadataMapperFactory.ChannelMetadataMapper.GetMetadataKeyById(contactInfo.Channels.ConvertAll(item => item.IdChannel).First());
				}

				if (contactInfo.PropertyTypes != null)
				{
					contactESInfo.Preference.ResidentialBuyer.PropertyTypes = _metadataMapperFactory.PropertyTypeMetadataMapper.GetMetadataKeysByIds(contactInfo.PropertyTypes.ConvertAll(item => item.IdPropertyType));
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
					contactESInfo.Preference.CommercialBuyer.CustomerTypes = _metadataMapperFactory.ClientCustomerTypeMetadataMapper.GetMetadataKeysByIds(contactInfo.ClientCustomerTypes.ConvertAll(item => item.IdClientCustomerType));
				}
				if (contactInfo.PropertyDescriptionTypes != null)
				{
					contactESInfo.Preference.CommercialBuyer.PropertyDescriptionTypes = _metadataMapperFactory.PropertyDescriptionTypeMetadataMapper.GetMetadataKeysByIds(contactInfo.PropertyDescriptionTypes.ConvertAll(item => item.IdPropertyDescriptionType));
				}
			}

			if (contactESInfo.PhonesESInfo != null)
			{
				contactESInfo.PhonesESInfo.ToList().ForEach(item =>
				{
					item.Type = _metadataMapperFactory.ContactPhoneTypeMetadataMapper.GetMetadataKeyById(item.IdPhoneType);
				});
			}

			if (contactESInfo.FamilyMembersESInfo != null)
			{
				contactESInfo.FamilyMembersESInfo.ToList().ForEach(item =>
				{
					item.RelationshipType = _metadataMapperFactory.ContactRelationshipTypeMetadataMapper.GetMetadataKeyById(item.IdContactRelationshipType);
				});
			}

			return contactESInfo;
		}
	}
}