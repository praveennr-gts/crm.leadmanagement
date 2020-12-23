using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;

namespace Gabriels.CRM.BusinessLayer.Configuration
{
	public class ConfigurationMapperProfile : Profile
	{
		public ConfigurationMapperProfile()
		{
			CreateMap<PropertyTypeInfo, PropertyType>().ReverseMap();
			CreateMap<LifeStyleInfo, LifeStyle>().ReverseMap();
			CreateMap<ChannelInfo, Channel>().ReverseMap();
			CreateMap<ClientCustomerTypeInfo, ClientCustomerType>().ReverseMap();
			CreateMap<PropertyDescriptionTypeInfo, PropertyDescriptionType>().ReverseMap();
			CreateMap<ContactSecondaryOwnerConfigurationInfo, ContactSecondaryOwnerConfiguration>().ReverseMap();
			CreateMap<UserStatusInfo, UserStatus>();				
						
			CreateMap<PropertyPurpose, PropertyPurposeInfo>();			
			CreateMap<FollowUpLeadConfiguration, FollowUpLeadConfigurationInfo>();
			CreateMap<WidgetConfiguration, WidgetConfigurationInfo>();
			CreateMap<ValidatorConfiguration, ValidatorConfigurationInfo>();
			CreateMap<DocusignConfiguration, DocuSignConfigurationInfo>();
			CreateMap<ContactManagerColumnsConfiguration, ContactManagerColumnsConfigurationInfo>();

			CreateMap<ListingEntryType, ListingEntryTypeInfo>();
		}
	}
}
