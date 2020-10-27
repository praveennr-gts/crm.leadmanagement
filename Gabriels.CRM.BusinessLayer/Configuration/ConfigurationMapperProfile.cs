using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;

namespace Gabriels.CRM.BusinessLayer.Configuration
{
	public class ConfigurationMapperProfile : Profile
	{
		public ConfigurationMapperProfile()
		{
			CreateMap<PropertyTypeInfo, PropertyType>();
			CreateMap<LifeStyleInfo, LifeStyle>();
			CreateMap<ChannelInfo, Channel>();
			CreateMap<ClientCustomerTypeInfo, ClientCustomerType>();
			CreateMap<PropertyDescriptionTypeInfo, PropertyDescriptionType>();
			CreateMap<ContactSecondaryOwnerConfigurationInfo, ContactSecondaryOwnerConfiguration>();
			CreateMap<UserStatusInfo, UserStatus>();

			CreateMap<PropertyType, PropertyTypeInfo>();
			CreateMap<LifeStyle, LifeStyleInfo>();
			CreateMap<Channel, ChannelInfo>();
			CreateMap<ClientCustomerType, ClientCustomerTypeInfo>();
			CreateMap<PropertyDescriptionType, PropertyDescriptionTypeInfo>();
			CreateMap<PropertyPurpose, PropertyPurposeInfo>();
			CreateMap<ContactSecondaryOwnerConfiguration, ContactSecondaryOwnerConfigurationInfo>();
			CreateMap<FollowUpLeadConfiguration, FollowUpLeadConfigurationInfo>();
			CreateMap<WidgetConfiguration, WidgetConfigurationInfo>();
			CreateMap<ValidatorConfiguration, ValidatorConfigurationInfo>();
			CreateMap<DocusignConfiguration, DocuSignConfigurationInfo>();
			CreateMap<ContactManagerColumnsConfiguration, ContactManagerColumnsConfigurationInfo>();
		}
	}
}
