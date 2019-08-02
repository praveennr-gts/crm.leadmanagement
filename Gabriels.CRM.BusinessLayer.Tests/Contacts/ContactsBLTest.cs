using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.Contacts.Searchers;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.ListingSearchFilters;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts
{
	[TestFixture]
	public class ContactsBLTest
	{
		[Test]
		public async Task Test_GetContactByIdContactAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetContactByIdContactAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(new ContactInfo()));
			contactsDAL.Setup(dal => dal.GetContactsViewedEneListingsByIdsAsync(It.IsAny<int>(), It.IsAny<List<string>>()))
				.Returns(Task.FromResult<IEnumerable<Dictionary<string, string>>>(new List<Dictionary<string, string>>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });


			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetContactByIdContactAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetContactByIdLeadAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetContactByIdLeadAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(new ContactInfo()));
			contactsDAL.Setup(dal => dal.GetContactsViewedEneListingsByIdsAsync(It.IsAny<int>(), It.IsAny<List<string>>()))
				.Returns(Task.FromResult<IEnumerable<Dictionary<string, string>>>(new List<Dictionary<string, string>>()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetContactByIdLeadAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_CreateContactAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var contactESInfoByContactInfoGetter = new Mock<IContactESInfoByContactInfoGetter>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();
			var metadataMapperFactory = new Mock<IMetadataMapperFactory>();
			var contactCollectionConsultantProcessor = new Mock<IContactCollectionConsultantProcessor>();
			var contactCollectionParentContactProcessor = new Mock<IContactCollectionParentContactProcessor>();
			var contactCollectionCompanyInfoProcessor = new Mock<IContactCollectionCompanyInfoProcessor>();
			var accountDAL = new Mock<IAccountDAL>();
			var contactValidatorBL = new Mock<IContactValidatorBL>();

			contactsDAL.Setup(
					dal =>
						dal.CreateContactAsync(It.IsAny<ContactInfo>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
							It.IsAny<string>())).Returns(Task.FromResult(new ContactResultInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object, elasticSearchConfigurationProvider.Object,
				contactESInfoByContactInfoGetter.Object, contactInfoByContactESInfoGetter.Object,
				metadataMapperFactory.Object, contactCollectionConsultantProcessor.Object, contactCollectionParentContactProcessor.Object, contactCollectionCompanyInfoProcessor.Object,
				accountDAL.Object, contactValidatorBL.Object);

			//Act
			var result = await contactsBL.CreateContactAsync(new Contact());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UpdateContactAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var contactESInfoByContactInfoGetter = new Mock<IContactESInfoByContactInfoGetter>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();
			var metadataMapperFactory = new Mock<IMetadataMapperFactory>();
			var contactCollectionConsultantProcessor = new Mock<IContactCollectionConsultantProcessor>();
			var contactCollectionParentContactProcessor = new Mock<IContactCollectionParentContactProcessor>();
			var contactCollectionCompanyInfoProcessor = new Mock<IContactCollectionCompanyInfoProcessor>();
			var accountDAL = new Mock<IAccountDAL>();
			var contactValidatorBL = new Mock<IContactValidatorBL>();

			contactsDAL.Setup(
				dal =>
					dal.UpdateContactAsync(It.IsAny<ContactInfo>(), It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(new ContactResultInfo()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			contactESInfoByContactInfoGetter.Setup(getter => getter.GetRecordAsync(It.IsAny<ContactInfo>(), It.IsAny<ContactInfo>())).Returns(Task.FromResult(new ContactESInfo()));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object, elasticSearchConfigurationProvider.Object,
				contactESInfoByContactInfoGetter.Object, contactInfoByContactESInfoGetter.Object,
				metadataMapperFactory.Object, contactCollectionConsultantProcessor.Object, contactCollectionParentContactProcessor.Object, contactCollectionCompanyInfoProcessor.Object,
				accountDAL.Object, contactValidatorBL.Object);

			//Act
			var result = await contactsBL.UpdateContactAsync(new Contact());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_DeleteContactAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var contactESInfoByContactInfoGetter = new Mock<IContactESInfoByContactInfoGetter>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();
			var metadataMapperFactory = new Mock<IMetadataMapperFactory>();
			var contactCollectionConsultantProcessor = new Mock<IContactCollectionConsultantProcessor>();
			var contactValidatorBL = new Mock<IContactValidatorBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
				elasticSearchConfigurationProvider.Object, contactESInfoByContactInfoGetter.Object, contactInfoByContactESInfoGetter.Object,
				metadataMapperFactory.Object, contactCollectionConsultantProcessor.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await contactsBL.DeleteContactAsync(It.IsAny<int>()); ;

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_GetContactFamilyMembersByIdContactAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			

			contactsDAL.Setup(dal => dal.GetContactFamilyMembersByIdContactAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ContactFamilyMemberInfo>>(new List<ContactFamilyMemberInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetContactFamilyMembersByIdContactAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_AddContactNoteAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());
			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			
			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
			configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
			elasticSearchConfigurationProvider.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await contactsBL.AddContactNoteAsync(new ContactNote());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_UpdateContactNoteAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);


			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
			configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
			elasticSearchConfigurationProvider.Object);

		
			//Act
			AsyncTestDelegate testDelegate = async () => await contactsBL.UpdateContactNoteAsync(new ContactNote());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_DeleteContactNoteAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);


			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
			configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
			elasticSearchConfigurationProvider.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await contactsBL.DeleteContactNoteAsync(It.IsAny<int>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_GetContactsNotesAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetContactNotesAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(
					Task.FromResult<Tuple<IEnumerable<ContactNoteInfo>, int>>(
						new Tuple<IEnumerable<ContactNoteInfo>, int>(new List<ContactNoteInfo>(), 0)));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetContactNotesAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_SearchContactsAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			var contactESInfoByContactInfoGetter = new Mock<IContactESInfoByContactInfoGetter>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();
			var metadataMapperFactory = new Mock<IMetadataMapperFactory>();
			var contactCollectionConsultantProcessor = new Mock<IContactCollectionConsultantProcessor>();
			var contactCollectionParentContactProcessor = new Mock<IContactCollectionParentContactProcessor>();
			var contactCollectionCompanyInfoProcessor = new Mock<IContactCollectionCompanyInfoProcessor>();
			var contactValidatorBL = new Mock<IContactValidatorBL>();

			var accountDAL = new Mock<IAccountDAL>();

			contactsDAL.Setup(
				dal =>
					dal.SearchContactsAsync(It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int?>(),
						It.IsAny<IEnumerable<int>>(), It.IsAny<IEnumerable<string>>(),
						It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<IEnumerable<string>>(),
						It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(),
						It.IsAny<IEnumerable<string>>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<IEnumerable<string>>()))
				.Returns(Task.FromResult(new Tuple<IEnumerable<ContactESInfo>, int>(new List<ContactESInfo>(), It.IsAny<int>())));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object, elasticSearchConfigurationProvider.Object,
				contactESInfoByContactInfoGetter.Object, contactInfoByContactESInfoGetter.Object,
				metadataMapperFactory.Object, contactCollectionConsultantProcessor.Object, contactCollectionParentContactProcessor.Object, contactCollectionCompanyInfoProcessor.Object,
				accountDAL.Object, contactValidatorBL.Object);

			//Act
			var result =
				await
					contactsBL.SearchContactsAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
						It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(),
						It.IsAny<IEnumerable<ContactType>>(), It.IsAny<IEnumerable<ContactType>>(), It.IsAny<IEnumerable<IntValue>>(),
						It.IsAny<IEnumerable<IntValue>>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetContactTypesAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetContactTypesAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ContactTypeInfo>>(new List<ContactTypeInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetContactTypesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetContactsIdsAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetContactsIdsAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<int>>(new List<int>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetContactsIdsAsync(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_IndexByIdContactAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var contactESInfoByContactInfoGetter = new Mock<IContactESInfoByContactInfoGetter>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();
			var metadataMapperFactory = new Mock<IMetadataMapperFactory>();
			var contactCollectionConsultantProcessor = new Mock<IContactCollectionConsultantProcessor>();

			contactsDAL.Setup(dal => dal.GetContactByIdContactAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(new ContactInfo()));

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			contactESInfoByContactInfoGetter.Setup(getter => getter.GetRecordAsync(It.IsAny<ContactInfo>(), It.IsAny<ContactInfo>())).Returns(Task.FromResult(new ContactESInfo()));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
				elasticSearchConfigurationProvider.Object, contactESInfoByContactInfoGetter.Object, contactInfoByContactESInfoGetter.Object,
				metadataMapperFactory.Object, contactCollectionConsultantProcessor.Object);

			//Act
			AsyncTestDelegate testDelegate =
				async () => await contactsBL.IndexByIdContactAsync(It.IsAny<int>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_IndexByIdLeadAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var contactESInfoByContactInfoGetter = new Mock<IContactESInfoByContactInfoGetter>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();
			var metadataMapperFactory = new Mock<IMetadataMapperFactory>();
			var contactCollectionConsultantProcessor = new Mock<IContactCollectionConsultantProcessor>();

			contactsDAL.Setup(dal => dal.GetContactByIdLeadAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(new ContactInfo()));

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
				elasticSearchConfigurationProvider.Object, contactESInfoByContactInfoGetter.Object, contactInfoByContactESInfoGetter.Object,
				metadataMapperFactory.Object, contactCollectionConsultantProcessor.Object);

			//Act
			AsyncTestDelegate testDelegate =
				async () => await contactsBL.IndexByIdLeadAsync(It.IsAny<int>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_GetContactESInfoByIdContactAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var contactESInfoByContactInfoGetter = new Mock<IContactESInfoByContactInfoGetter>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();
			var metadataMapperFactory = new Mock<IMetadataMapperFactory>();
			var contactCollectionConsultantProcessor = new Mock<IContactCollectionConsultantProcessor>();

			contactsDAL.Setup(dal => dal.GetContactByIdContactAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(new ContactInfo()));

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			contactESInfoByContactInfoGetter.Setup(getter => getter.GetRecordAsync(It.IsAny<ContactInfo>(), It.IsAny<ContactInfo>())).Returns(Task.FromResult(new ContactESInfo()));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
				elasticSearchConfigurationProvider.Object, contactESInfoByContactInfoGetter.Object, contactInfoByContactESInfoGetter.Object,
				metadataMapperFactory.Object, contactCollectionConsultantProcessor.Object);

			//Act
			var result = await contactsBL.GetContactESInfoByIdContactAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_IndexMany()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var contactESInfoByContactInfoGetter = new Mock<IContactESInfoByContactInfoGetter>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();
			var metadataMapperFactory = new Mock<IMetadataMapperFactory>();
			var contactCollectionConsultantProcessor = new Mock<IContactCollectionConsultantProcessor>();

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
				elasticSearchConfigurationProvider.Object, contactESInfoByContactInfoGetter.Object, contactInfoByContactESInfoGetter.Object,
				metadataMapperFactory.Object, contactCollectionConsultantProcessor.Object);

			//Act
			AsyncTestDelegate testDelegate =
				async () => await contactsBL.IndexMany(It.IsAny<IEnumerable<ContactESInfo>>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_UpdateLastActiveDateAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var contactESInfoByContactInfoGetter = new Mock<IContactESInfoByContactInfoGetter>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();
			var metadataMapperFactory = new Mock<IMetadataMapperFactory>();
			var contactCollectionConsultantProcessor = new Mock<IContactCollectionConsultantProcessor>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser());

			timeZoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime?>(), It.IsAny<int>())).Returns(DateTime.Now);

			contactsDAL.Setup(dal => dal.UpdateLastActiveDateAsync(It.IsAny<int>(), It.IsAny<DateTime>()))
				.Returns(Task.FromResult(true));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
				elasticSearchConfigurationProvider.Object, contactESInfoByContactInfoGetter.Object, contactInfoByContactESInfoGetter.Object,
				metadataMapperFactory.Object, contactCollectionConsultantProcessor.Object);

			//Act
			AsyncTestDelegate testDelegate =
				async () => await contactsBL.UpdateLastActiveDateAsync(It.IsAny<int>(), It.IsAny<DateTime>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_GetContactTypesByIdContactAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetContactTypesByIdContactAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ContactTypeInfo>>(new List<ContactTypeInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetContactTypesByIdContactAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetContactsByParentContactIdAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetContactFamilyMembersByIdContactAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ContactFamilyMemberInfo>>(new List<ContactFamilyMemberInfo>()));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetContactsByParentContactIdAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetContactPhoneTypesAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetContactPhoneTypesAsync())
				.Returns(Task.FromResult<IEnumerable<ContactPhoneTypeInfo>>(new List<ContactPhoneTypeInfo>()));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetContactPhoneTypesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetContactRelationshipTypesAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetContactRelationshipTypesAsync())
				.Returns(Task.FromResult<IEnumerable<ContactRelationshipTypeInfo>>(new List<ContactRelationshipTypeInfo>()));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetContactRelationshipTypesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetContactCompaniesByIdWebsiteAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetContactCompaniesByIdWebsiteAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ContactCompanyInfo>>(new List<ContactCompanyInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetContactCompaniesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetShowingAgentsAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetShowingAgentsAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ContactInfo>>(new List<ContactInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetShowingAgentsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_ConvertContactFamilyMemberToContactAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(
				dal =>
					dal.ConvertContactFamilyMemberToContactAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
						It.IsAny<IEnumerable<ContactTypeInfo>>())).Returns(Task.FromResult(new ContactFamilyMemberInfo()));
			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result =
				await
					contactsBL.ConvertContactFamilyMemberToContactAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
						It.IsAny<IEnumerable<ContactType>>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_ConvertContactToLeadAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var contactESInfoByContactInfoGetter = new Mock<IContactESInfoByContactInfoGetter>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();
			var metadataMapperFactory = new Mock<IMetadataMapperFactory>();
			var contactCollectionConsultantProcessor = new Mock<IContactCollectionConsultantProcessor>();

			timeZoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime?>(), It.IsAny<int>())).Returns(DateTime.Now);

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
				elasticSearchConfigurationProvider.Object, contactESInfoByContactInfoGetter.Object, contactInfoByContactESInfoGetter.Object,
				metadataMapperFactory.Object, contactCollectionConsultantProcessor.Object);

			//Act
			AsyncTestDelegate testDelegate =
				async () => await contactsBL.ConvertContactToLeadAsync(It.IsAny<int>(), It.IsAny<IEnumerable<ContactType>>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_GetMatchedListingsAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			listingsDAL.Setup(
				dal =>
					dal.GetMatchedListingsAsync(It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<int>(),
						It.IsAny<int>(), It.IsAny<IEnumerable<long>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<Dictionary<string, string>>, long>(new List<Dictionary<string, string>>(),
						It.IsAny<long>())));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result =
				await
					contactsBL.GetMatchedListingsAsync(It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<int>(),
						It.IsAny<IEnumerable<ContactLocation>>(), It.IsAny<IEnumerable<ContactArea>>(), It.IsAny<IEnumerable<PropertyType>>(), It.IsAny<IEnumerable<Channel>>(), It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetContactTagsForDripAsync_If_IdAgent_NotPassed_Returns_Tags()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			listingsDAL.Setup(
				dal =>
					dal.GetFilteredListingsAsync(It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<int>(),
						It.IsAny<int>(), It.IsAny<IEnumerable<long>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<Dictionary<string, string>>, long>(new List<Dictionary<string, string>>(),
						It.IsAny<long>())));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetContactTagsForDripAsync(null, false);

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetContactTagsForDripAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			listingsDAL.Setup(
				dal =>
					dal.GetFilteredListingsAsync(It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<int>(),
						It.IsAny<int>(), It.IsAny<IEnumerable<long>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<Dictionary<string, string>>, long>(new List<Dictionary<string, string>>(),
						It.IsAny<long>())));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetContactTagsForDripAsync(It.IsAny<IEnumerable<StringValue>>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}


		[Test]
		public async Task Test_CreateContactTagAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			listingsDAL.Setup(
				dal =>
					dal.GetFilteredListingsAsync(It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<int>(),
						It.IsAny<int>(), It.IsAny<IEnumerable<long>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<Dictionary<string, string>>, long>(new List<Dictionary<string, string>>(),
						It.IsAny<long>())));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			contactsDAL.Setup(dal => dal.CreateContactTagAsync(It.IsAny<ContactTagInfo>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new ContactTagInfo()));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.CreateContactTagAsync(new ContactTag());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_TagContactsAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			contactsDAL.Setup(dal => dal.TagContactsAsync(It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<string>())).Returns(Task.FromResult(false));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			AsyncTestDelegate testDelegate =
				async () => await contactsBL.TagContactsAsync(It.IsAny<IEnumerable<IntValue>>(), It.IsAny<IEnumerable<IntValue>>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_FlagContactsAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { CurrentContext = new Context() });

			contactsDAL.Setup(dal => dal.FlagContactsAsync(It.IsAny<IEnumerable<StringValueInfo>>(), It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<int>())).Returns(Task.FromResult(false));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			AsyncTestDelegate testDelegate =
				async () => await contactsBL.FlagContactsAsync(It.IsAny<IEnumerable<StringValue>>(), It.IsAny<IEnumerable<IntValue>>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_UpdateContactTagAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			listingsDAL.Setup(
				dal =>
					dal.GetFilteredListingsAsync(It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<int>(),
						It.IsAny<int>(), It.IsAny<IEnumerable<long>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<Dictionary<string, string>>, long>(new List<Dictionary<string, string>>(),
						It.IsAny<long>())));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			AsyncTestDelegate testDelegate =
				async () => await contactsBL.UpdateContactTagAsync(new ContactTag());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_RemoveContactTagAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			listingsDAL.Setup(
				dal =>
					dal.GetFilteredListingsAsync(It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<int>(),
						It.IsAny<int>(), It.IsAny<IEnumerable<long>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<Dictionary<string, string>>, long>(new List<Dictionary<string, string>>(),
						It.IsAny<long>())));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			AsyncTestDelegate testDelegate =
				async () => await contactsBL.RemoveContactTagAsync(It.IsNotNull<IEnumerable<IntValue>>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_RemoveTagFromAllContactsAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			listingsDAL.Setup(
				dal =>
					dal.GetFilteredListingsAsync(It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<int>(),
						It.IsAny<int>(), It.IsAny<IEnumerable<long>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<Dictionary<string, string>>, long>(new List<Dictionary<string, string>>(),
						It.IsAny<long>())));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			AsyncTestDelegate testDelegate =
				async () => await contactsBL.RemoveTagFromAllContactsAsync(It.IsAny<int>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}


		[Test]
		public async Task Test_GetMatchingResidentialBuyersResultsFromOtherAgentsAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetMatchingResidentialBuyersResultsFromOtherAgentsAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetMatchingRentersResultsFromOtherAgentsAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetMatchingRentersResultsFromOtherAgentsAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetETeamMembersAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetETeamMembersAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ETeamMemberInfo>>(new List<ETeamMemberInfo>()));

			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, appUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetETeamMembersAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetMatchingResidentialBuyersResultsByIdListingAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetETeamMembersAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ETeamMemberInfo>>(new List<ETeamMemberInfo>()));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			appUser.SetupGet(user => user.Contexts).Returns(() => new List<Context> { context.Object });
			context.SetupGet(ctx => ctx.IdAccountGroup).Returns(() => 1);

			contactsDAL.Setup(dal => dal.GetMatchingResidentialBuyersResultsByIdListingAsync(It.IsAny<string>(), It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ContactInfo>>(new List<ContactInfo>()));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, appUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetMatchingResidentialBuyersResultsByIdListingAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetConsultantsAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetConsultantsAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ContactConsultantInfo>>(new List<ContactConsultantInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetConsultantsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetGTSConsultantsAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetConsultantsAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ContactConsultantInfo>>(new List<ContactConsultantInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { CurrentContext = new Context() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetGTSConsultantsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetUnprocessedContactChangeLogsAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetUnprocessedContactChangeLogsAsync())
				.Returns(Task.FromResult<IEnumerable<ContactChangeLogInfo>>(new List<ContactChangeLogInfo>()));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetUnprocessedContactChangeLogsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UpdateContactChangeLogStatusAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.UpdateContactChangeLogStatusAsync(It.IsAny<int>(), It.IsAny<bool>()))
				.Returns(Task.FromResult<int>(1));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.UpdateContactChangeLogStatusAsync(It.IsAny<int>(), It.IsAny<bool>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_SearchContactsByAgentAndDateAssignedAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			var contactESInfoByContactInfoGetter = new Mock<IContactESInfoByContactInfoGetter>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();
			var metadataMapperFactory = new Mock<IMetadataMapperFactory>();
			var contactCollectionConsultantProcessor = new Mock<IContactCollectionConsultantProcessor>();
			var contactCollectionParentContactProcessor = new Mock<IContactCollectionParentContactProcessor>();
			var contactCollectionCompanyInfoProcessor = new Mock<IContactCollectionCompanyInfoProcessor>();
			var contactValidatorBL = new Mock<IContactValidatorBL>();

			var accountDAL = new Mock<IAccountDAL>();

			contactsDAL.Setup(
				dal =>
					dal.SearchContactsByAgentAndDateAssignedAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>()))
						.Returns(Task.FromResult(new Tuple<IEnumerable<ContactESInfo>, int>(new List<ContactESInfo>(), It.IsAny<int>())));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			timeZoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime?>(), It.IsAny<int>())).Returns(DateTime.Now);

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object, elasticSearchConfigurationProvider.Object,
				contactESInfoByContactInfoGetter.Object, contactInfoByContactESInfoGetter.Object,
				metadataMapperFactory.Object, contactCollectionConsultantProcessor.Object, contactCollectionParentContactProcessor.Object, contactCollectionCompanyInfoProcessor.Object,
				accountDAL.Object, contactValidatorBL.Object);

			//Act
			var result =
				await
					contactsBL.SearchContactsByAgentAndDateAssignedAsync(It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetActivityQuestionsByTypeAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetActivityQuestionsByTypeAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ActivityQuestionInfo>>(new List<ActivityQuestionInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetActivityQuestionsByTypeAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);

		}

		[Test]
		public async Task Test_AddLeadActivityAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.AddLeadActivityAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IEnumerable<ActivityTypeQuestionAnswer>>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_SearchFollowUpContactsAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();
			var contactESInfoByContactInfoGetter = new Mock<IContactESInfoByContactInfoGetter>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();
			var metadataMapperFactory = new Mock<IMetadataMapperFactory>();
			var contactCollectionConsultantProcessor = new Mock<IContactCollectionConsultantProcessor>();
			var contactCollectionParentContactProcessor = new Mock<IContactCollectionParentContactProcessor>();
			var contactCollectionCompanyInfoProcessor = new Mock<IContactCollectionCompanyInfoProcessor>();
			var contactValidatorBL = new Mock<IContactValidatorBL>();

			var accountDAL = new Mock<IAccountDAL>();

			contactsDAL.Setup(
				dal =>
					dal.SearchFollowUpContactsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>()))
						.Returns(Task.FromResult(new Tuple<IEnumerable<ContactESInfo>, int>(new List<ContactESInfo>(), It.IsAny<int>())));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			configurationBL.Setup(config => config.GetFollowUpLeadConfigurationInfoAsync()).Returns(Task.FromResult(new FollowUpLeadConfiguration() { Rules = "{test:3}" }));

			timeZoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime?>(), It.IsAny<int>())).Returns(DateTime.Now);

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object, elasticSearchConfigurationProvider.Object,
				contactESInfoByContactInfoGetter.Object, contactInfoByContactESInfoGetter.Object,
				metadataMapperFactory.Object, contactCollectionConsultantProcessor.Object, contactCollectionParentContactProcessor.Object, contactCollectionCompanyInfoProcessor.Object,
				accountDAL.Object, contactValidatorBL.Object);

			//Act
			var result =
				await
					contactsBL.SearchFollowUpContactsAsync("test", It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetWidgetsStatsAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetWidgetsStatsByIdAppUserAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(new WidgetsStatsInfo()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });


			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetWidgetsStatsAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetLeadSuggestAsync()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var leadSuggestResultGetter = new Mock<ILeadSuggestResultGetter>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var leadSuggestBL = new LeadSuggestBL(applicationUserProvider.Object, leadSuggestResultGetter.Object);

			//Act
			var result = await leadSuggestBL.GetLeadSuggestAsync(It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);

		}

		[Test]
		public async Task Test_MatchingRentersByAgentSearcher_GetAsync()
		{
			//Arrange
			var matchingRentersByAgentResultsGetter = new Mock<IMatchingRentersByAgentResultsGetter>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();

			matchingRentersByAgentResultsGetter.Setup(
				getter =>
					getter.GetAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<LandlordESInfo>()))
					.Returns(Task.FromResult<IEnumerable<ContactESInfo>>(new List<ContactESInfo>()));
			
			var matchingRentersByAgentSearcher = new MatchingRentersByAgentSearcher(matchingRentersByAgentResultsGetter.Object, contactInfoByContactESInfoGetter.Object);

			//Act
			var result = await matchingRentersByAgentSearcher.GetAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<LandlordESInfo>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_MatchingRentersSearcher_ByAgent_GetAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var matchingRentersByAgentSearcher = new Mock<IMatchingRentersByAgentSearcher>();
			var contactsByContactIdsResultGetter = new Mock<IContactsByContactIdsResultGetter>();
			
			accountDAL.Setup(
				dal => 
					dal.GetApplicationUserInfoByIdAppUserAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<ApplicationUserInfo>(new ApplicationUserInfo()));

			contactsByContactIdsResultGetter
				.Setup(
					getter =>
						getter.GetAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<IEnumerable<Expression<Func<ContactESInfo, object>>>>()))
				.Returns(Task.FromResult<IEnumerable<ContactESInfo>>(new List<ContactESInfo>()));


			matchingRentersByAgentSearcher
			.Setup(
				agentSearcher =>
					agentSearcher.GetAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<LandlordESInfo>()))
					.Returns(Task.FromResult<IEnumerable<Contact>>(new List<Contact>()));
			

			var matchingRentersSearcher = new MatchingRentersSearcher(matchingRentersByAgentSearcher.Object, accountDAL.Object, contactsByContactIdsResultGetter.Object);

			//Act
			var result = await matchingRentersSearcher.GetAsync(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);

		}

		[Test]
		public async Task Test_MatchingRentersSearcher_Own_GetAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var matchingRentersByAgentSearcher = new Mock<IMatchingRentersByAgentSearcher>();
			var contactsByContactIdsResultGetter = new Mock<IContactsByContactIdsResultGetter>();

			contactsByContactIdsResultGetter
				.Setup(
					getter =>
						getter.GetAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<IEnumerable<Expression<Func<ContactESInfo, object>>>>()))
				.Returns(Task.FromResult<IEnumerable<ContactESInfo>>(new List<ContactESInfo>()));


			matchingRentersByAgentSearcher
			.Setup(
				agentSearcher =>
					agentSearcher.GetAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<LandlordESInfo>()))
					.Returns(Task.FromResult<IEnumerable<Contact>>(new List<Contact>()));


			var matchingRentersSearcher = new MatchingRentersSearcher(matchingRentersByAgentSearcher.Object, accountDAL.Object, contactsByContactIdsResultGetter.Object);

			//Act
			var result = await matchingRentersSearcher.GetAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);

		}

		[Test]
		public async Task Test_AgentsWithMatchingRentersSearcher_GetAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var agentsWithMatchingRentersGetter = new Mock<IAgentsWithMatchingRentersGetter>();
			var contactsByContactIdsResultGetter = new Mock<IContactsByContactIdsResultGetter>();
			
			accountDAL
				.Setup(
					dal => 
						dal.GetApplicationUsersByIdAgentsAsync(It.IsAny<IEnumerable<string>>()))
				.Returns(Task.FromResult<IEnumerable<ApplicationUserInfo>>(new List<ApplicationUserInfo>()));


			contactsByContactIdsResultGetter
				.Setup(
					getter =>
						getter.GetAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<IEnumerable<Expression<Func<ContactESInfo, object>>>>()))
				.Returns(Task.FromResult<IEnumerable<ContactESInfo>>(new List<ContactESInfo>()));

			var matchingRentersFromOtherAgentsBL = new AgentsWithMatchingRentersSearcher(agentsWithMatchingRentersGetter.Object, accountDAL.Object, contactsByContactIdsResultGetter.Object);

			//Act
			var result = await matchingRentersFromOtherAgentsBL.GetAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);

		}

		[Test]
		public async Task Test_MatchingResidentialBuyersSearcher_Agent_GetAsync()
		{
			//Arrange
			var contactsByContactIdsResultGetter = new Mock<IContactsByContactIdsResultGetter>();
			var matchingResidentialBuyersByIdsSearcher = new Mock<IMatchingResidentialBuyersByIdsSearcher>();			
			var matchingResidentialBuyerIdsGetter = new Mock<IMatchingResidentialBuyerIdsGetter>();


			contactsByContactIdsResultGetter
				.Setup(
					getter =>
						getter.GetAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<IEnumerable<Expression<Func<ContactESInfo, object>>>>()))
				.Returns(Task.FromResult<IEnumerable<ContactESInfo>>(new List<ContactESInfo>()));

			matchingResidentialBuyerIdsGetter
				.Setup(
						getter =>
							getter.GetAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<int>>(new List<int>()));

			matchingResidentialBuyersByIdsSearcher
				.Setup(
					searcher => searcher.GetAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<SellerESInfo>()))
				.Returns(Task.FromResult<IEnumerable<Contact>>(new List<Contact>()));

			var matchingResidentialBuyersSearcher = new MatchingResidentialBuyersSearcher(contactsByContactIdsResultGetter.Object, matchingResidentialBuyerIdsGetter.Object, matchingResidentialBuyersByIdsSearcher.Object);

			//Act
			var result = await matchingResidentialBuyersSearcher.GetAsync(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_ES_MatchingResidentialBuyersSearcher_Own_GetAsync()
		{
			//Arrange
			var contactsByContactIdsResultGetter = new Mock<IContactsByContactIdsResultGetter>();
			var matchingResidentialBuyersByIdsSearcher = new Mock<IMatchingResidentialBuyersByIdsSearcher>();
			var matchingResidentialBuyerIdsGetter = new Mock<IMatchingResidentialBuyerIdsGetter>();


			contactsByContactIdsResultGetter
				.Setup(
					getter =>
						getter.GetAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<IEnumerable<Expression<Func<ContactESInfo, object>>>>()))
				.Returns(Task.FromResult<IEnumerable<ContactESInfo>>(new List<ContactESInfo>()));

			matchingResidentialBuyerIdsGetter
				.Setup(
						getter =>
							getter.GetAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ContactPreferenceInfo>>(new List<ContactPreferenceInfo>()));

			matchingResidentialBuyersByIdsSearcher
				.Setup(
					searcher => searcher.GetAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<SellerESInfo>()))
				.Returns(Task.FromResult<IEnumerable<Contact>>(new List<Contact>()));

			var matchingResidentialBuyersSearcher = new MatchingResidentialBuyersSearcher(contactsByContactIdsResultGetter.Object, matchingResidentialBuyerIdsGetter.Object, matchingResidentialBuyersByIdsSearcher.Object);

			//Act
			var result = await matchingResidentialBuyersSearcher.GetAsync(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);

		}

		[Test]
		public async Task Test_MatchingResidentialBuyersByIdsSearcher_GetAsync()
		{
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();
			var matchingResidentialBuyersResultsGetter = new Mock<IMatchingResidentialBuyersResultsGetter>();

			matchingResidentialBuyersResultsGetter
				.Setup(
					getter => getter.GetAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<SellerESInfo>()))
				.Returns(Task.FromResult<IEnumerable<ContactESInfo>>(new List<ContactESInfo>()));


			var matchingResidentialBuyersByIdsSearcher = new MatchingResidentialBuyersByIdsSearcher(contactInfoByContactESInfoGetter.Object, matchingResidentialBuyersResultsGetter.Object);
			
			//Act
			var result = await matchingResidentialBuyersByIdsSearcher.GetAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<SellerESInfo>());

			//Assert
			Assert.IsNotNull(result);

		}

		[Test]
		public async Task Test_AgentsWithMatchingResidentialBuyersSearcher_GetAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var agentsWithMatchingResidentialBuyersGetter = new Mock<IAgentsWithMatchingResidentialBuyersGetter>();
			var contactsByContactIdsResultGetter = new Mock<IContactsByContactIdsResultGetter>();
			var matchingResidentialBuyerIdsGetter = new Mock<IMatchingResidentialBuyerIdsGetter>();
	
			accountDAL
				.Setup(
					dal =>
						dal.GetApplicationUsersByIdAgentsAsync(It.IsAny<IEnumerable<string>>()))
				.Returns(Task.FromResult<IEnumerable<ApplicationUserInfo>>(new List<ApplicationUserInfo>()));

			agentsWithMatchingResidentialBuyersGetter
				.Setup(
					getter => 
						getter.GetAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<DateTime?>(), It.IsAny<SellerESInfo>()))
				.Returns(Task.FromResult<IDictionary<string, long?>>(new Dictionary<string, long?>()));

			contactsByContactIdsResultGetter
				.Setup(
					getter =>
						getter.GetAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<IEnumerable<Expression<Func<ContactESInfo, object>>>>()))
				.Returns(Task.FromResult<IEnumerable<ContactESInfo>>(new List<ContactESInfo>()));

			matchingResidentialBuyerIdsGetter
				.Setup(
					getter =>
						getter.GetMatchingResidentialBuyersIdsFromOtherAgentsAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<int>>(new List<int>()));

			var agentsWithMatchingResidentialBuyersSearcher = new AgentsWithMatchingResidentialBuyersSearcher(agentsWithMatchingResidentialBuyersGetter.Object, contactsByContactIdsResultGetter.Object, matchingResidentialBuyerIdsGetter.Object, accountDAL.Object);

			//Act
			var result = await agentsWithMatchingResidentialBuyersSearcher.GetAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);

		}


	}
}