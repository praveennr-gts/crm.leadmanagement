using System;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;

namespace Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata
{
	public class MetadataMapperFactory : IMetadataMapperFactory
	{
		public IChannelMetadataMapper ChannelMetadataMapper { get; set; }
		public IClientCustomerTypeMetadataMapper ClientCustomerTypeMetadataMapper { get; set; }
		public IContactPhoneTypeMetadataMapper ContactPhoneTypeMetadataMapper { get; set; }
		public IContactPurchaseTypeMetadataMapper ContactPurchaseTypeMetadataMapper { get; set; }
		public IContactRelationshipTypeMetadataMapper ContactRelationshipTypeMetadataMapper { get; set; }
		public IContactTypeMetadataMapper ContactTypeMetadataMapper { get; set; }
		public IContactStatusMetadataMapper ContactStatusMetadataMapper { get; set; }
		public ILifestyleMetadataMapper LifestyleMetadataMapper { get; set; }
		public IPropertyDescriptionTypeMetadataMapper PropertyDescriptionTypeMetadataMapper { get; set; }
		public IPropertyTypeMetadataMapper PropertyTypeMetadataMapper { get; set; }
		public ILeadTypeMetadataMapper LeadTypeMetadataMapper { get; set; }
		public IPropertyPurposeMetadataMapper PropertyPurposeMetadataMapper { get; set; }
		public ILevelOfInterestMetadataMapper LevelOfInterestMetadataMapper { get; set; }

		public MetadataMapperFactory(Func<ChannelMetadataMapper> channelMetadataMapperDelegate,
			Func<ClientCustomerTypeMetadataMapper> clientCustomerTypeMetadataMapperDelegate,
			Func<ContactPhoneTypeMetadataMapper> contactPhoneTypeMetadataMapperDelegate,
			Func<ContactPurchaseTypeMetadataMapper> contactPurchaseTypeMetadataMapperDelegate,
			Func<ContactRelationshipTypeMetadataMapper> contactRelationshipTypeMetadataMapperDelegate,
			Func<ContactTypeMetadataMapper> contactTypeMetadataMapperDelegate,
			Func<ContactStatusMetadataMapper> contactStatusMetadataMapperDelegate,
			Func<LifestyleMetadataMapper> lifestyleMetadataMapperDelegate,
			Func<PropertyDescriptionTypeMetadataMapper> propertyDescriptionTypeMetadataMapperDelegate,
			Func<PropertyTypeMetadataMapper> propertyTypeMetadataMapperDelegate,
			Func<LeadTypeMetadataMapper> leadTypeMetadataMapperDelegate,
			Func<PropertyPurposeMetadataMapper> propertyPurposeMetadataMapperDelegate,
			Func<LevelOfInterestMetadataMapper> levelOfInterestMetadataMapperDelegate)
		{
			ChannelMetadataMapper = channelMetadataMapperDelegate();
			ClientCustomerTypeMetadataMapper = clientCustomerTypeMetadataMapperDelegate();
			ContactPhoneTypeMetadataMapper = contactPhoneTypeMetadataMapperDelegate();
			ContactPurchaseTypeMetadataMapper = contactPurchaseTypeMetadataMapperDelegate();
			ContactRelationshipTypeMetadataMapper = contactRelationshipTypeMetadataMapperDelegate();
			ContactTypeMetadataMapper = contactTypeMetadataMapperDelegate();
			ContactStatusMetadataMapper = contactStatusMetadataMapperDelegate();
			LifestyleMetadataMapper = lifestyleMetadataMapperDelegate();
			PropertyDescriptionTypeMetadataMapper = propertyDescriptionTypeMetadataMapperDelegate();
			PropertyTypeMetadataMapper = propertyTypeMetadataMapperDelegate();
			LeadTypeMetadataMapper = leadTypeMetadataMapperDelegate();
			PropertyPurposeMetadataMapper = propertyPurposeMetadataMapperDelegate();
			LevelOfInterestMetadataMapper  = levelOfInterestMetadataMapperDelegate();
		}
	}
}