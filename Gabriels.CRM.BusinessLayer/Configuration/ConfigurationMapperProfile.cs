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

			CreateMap<UserStatusInfo, UserStatus>().ReverseMap();

			CreateMap<PropertyPurposeInfo, PropertyPurpose>().ReverseMap();

			CreateMap<FollowUpLeadConfigurationInfo, FollowUpLeadConfiguration>().ReverseMap();

			CreateMap<WidgetConfigurationInfo, WidgetConfiguration>().ReverseMap();

			CreateMap<ValidatorConfigurationInfo, ValidatorConfiguration>().ReverseMap();

			CreateMap<DocuSignConfigurationInfo, DocuSignConfiguration>().ReverseMap();

			CreateMap<ContactManagerColumnsConfigurationInfo, ContactManagerColumnsConfiguration>().ReverseMap();

			CreateMap<ListingEntryTypeInfo, ListingEntryType>().ReverseMap();

			CreateMap<DashboardWidgetsConfigurationInfo, DashboardWidgetsConfiguration>().ReverseMap();

			CreateMap<AlertTypeInfo, AlertType>().ReverseMap();

			CreateMap<StripePaymentInfo, StripePayment>()
				.ForMember(dst => dst.PackageType, map => map.MapFrom(src => src.PaymentType.Trim()))
				.ForMember(dst => dst.Cost, map => map.MapFrom(src => (double) src.Cost)).ReverseMap();

			CreateMap<CampaignEmailLimitsInfo, CampaignEmailLimits>();

			CreateMap<RegistrationCityInfo, RegistrationCity>().ReverseMap();

			CreateMap<ConfigPaymentTypeInfo, ConfigPaymentType>()
				.ForMember(dst => dst.PackageType, map => map.MapFrom(src => src.PaymentType.Trim())).ReverseMap();

			CreateMap<PaymentLogInfo, PaymentLog>().ReverseMap();

			CreateMap<ListingEnhancementConfigurationInfo, ListingEnhancementConfiguration>();

			CreateMap<PhoneTypeInfo, PhoneType>().ReverseMap();
		}
	}
}
