namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract
{
	public interface IMetadataMapperFactory
	{
		IChannelMetadataMapper ChannelMetadataMapper { get; set; }
		IClientCustomerTypeMetadataMapper ClientCustomerTypeMetadataMapper { get; set; }
		IContactPhoneTypeMetadataMapper ContactPhoneTypeMetadataMapper { get; set; }
		IContactPurchaseTypeMetadataMapper ContactPurchaseTypeMetadataMapper { get; set; }
		IContactRelationshipTypeMetadataMapper ContactRelationshipTypeMetadataMapper { get; set; }
		IContactTypeMetadataMapper ContactTypeMetadataMapper { get; set; }
		IContactStatusMetadataMapper ContactStatusMetadataMapper { get; set; }
		ILifestyleMetadataMapper LifestyleMetadataMapper { get; set; }
		IPropertyDescriptionTypeMetadataMapper PropertyDescriptionTypeMetadataMapper { get; set; }
		IPropertyTypeMetadataMapper PropertyTypeMetadataMapper { get; set; }
		ILeadTypeMetadataMapper LeadTypeMetadataMapper { get; set; }
		IPropertyPurposeMetadataMapper PropertyPurposeMetadataMapper { get; set; }
		ILevelOfInterestMetadataMapper LevelOfInterestMetadataMapper { get; set; }
	}
}
