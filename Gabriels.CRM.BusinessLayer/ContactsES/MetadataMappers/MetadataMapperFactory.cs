using System;
using Gabriels.CRM.BusinessLayer.ContactsES.MetadataMappers.Abstract;

namespace Gabriels.CRM.BusinessLayer.ContactsES.MetadataMappers
{
	public class MetadataMapperFactory : IMetadataMapperFactory
	{
		public IChannelMetadataMapper ChannelMetadataMapper { get; set; }
		public IClientCustomerTypeMetadataMapper ClientCustomerTypeMetadataMapper { get; set; }
		public IContactPhoneTypeMetadataMapper ContactPhoneTypeMetadataMapper { get; set; }
		public IContactPurchaseTypeMetadataMapper ContactPurchaseTypeMetadataMapper { get; set; }
		public IContactRelationshipTypeMetadataMapper ContactRelationshipTypeMetadataMapper { get; set; }
		public IContactTypeMetadataMapper ContactTypeMetadataMapper { get; set; }
		public ILeadStatusMetadataMapper LeadStatusMetadataMapper { get; set; }
		public ILifestyleMetadataMapper LifestyleMetadataMapper { get; set; }
		public IPropertyDescriptionTypeMetadataMapper PropertyDescriptionTypeMetadataMapper { get; set; }
		public IPropertyTypeMetadataMapper PropertyTypeMetadataMapper { get; set; }
		public ILeadTypeMetadataMapper LeadTypeMetadataMapper { get; set; }

		public MetadataMapperFactory(Func<ChannelMetadataMapper> channelMetadataMapperDelegate,
			Func<ClientCustomerTypeMetadataMapper> clientCustomerTypeMetadataMapperDelegate,
			Func<ContactPhoneTypeMetadataMapper> contactPhoneTypeMetadataMapperDelegate,
			Func<ContactPurchaseTypeMetadataMapper> contactPurchaseTypeMetadataMapperDelegate,
			Func<ContactRelationshipTypeMetadataMapper> contactRelationshipTypeMetadataMapperDelegate,
			Func<ContactTypeMetadataMapper> contactTypeMetadataMapperDelegate,
			Func<LeadStatusMetadataMapper> leadStatusMetadataMapperDelegate,
			Func<LifestyleMetadataMapper> lifestyleMetadataMapperDelegate,
			Func<PropertyDescriptionTypeMetadataMapper> propertyDescriptionTypeMetadataMapperDelegate,
			Func<PropertyTypeMetadataMapper> propertyTypeMetadataMapperDelegate,
			Func<LeadTypeMetadataMapper> leadTypeMetadataMapperDelegate)
		{
			ChannelMetadataMapper = channelMetadataMapperDelegate();
			ClientCustomerTypeMetadataMapper = clientCustomerTypeMetadataMapperDelegate();
			ContactPhoneTypeMetadataMapper = contactPhoneTypeMetadataMapperDelegate();
			ContactPurchaseTypeMetadataMapper = contactPurchaseTypeMetadataMapperDelegate();
			ContactRelationshipTypeMetadataMapper = contactRelationshipTypeMetadataMapperDelegate();
			ContactTypeMetadataMapper = contactTypeMetadataMapperDelegate();
			LeadStatusMetadataMapper = leadStatusMetadataMapperDelegate();
			LifestyleMetadataMapper = lifestyleMetadataMapperDelegate();
			PropertyDescriptionTypeMetadataMapper = propertyDescriptionTypeMetadataMapperDelegate();
			PropertyTypeMetadataMapper = propertyTypeMetadataMapperDelegate();
			LeadTypeMetadataMapper = leadTypeMetadataMapperDelegate();
		}
	}
}