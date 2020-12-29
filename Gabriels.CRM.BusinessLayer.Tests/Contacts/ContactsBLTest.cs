using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Contacts.Processors;
using Gabriels.CRM.BusinessLayer.Contacts.Searchers;
using Gabriels.CRM.BusinessLayer.Contacts.SyncApi;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.ListingSearch;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Enums;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Moq;
using NUnit.Framework;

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
			listingsDAL.Setup(
				dal =>
					dal.GetFilteredListingsAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<int>>(), It.IsAny<ListingsQueryType>(), It.IsAny<Dictionary<string, object>>(), It.IsAny<string[]>(), It.IsAny<ElasticSearchType>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<ListingESInfo>, int>(new List<ListingESInfo>(), It.IsAny<int>())));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context(),
					Website = new Website()
				});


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
			listingsDAL.Setup(
				dal =>
					dal.GetFilteredListingsAsync(It.IsAny<IEnumerable<string>>(), It.IsAny< IEnumerable<int>>(), It.IsAny<ListingsQueryType>(), It.IsAny<Dictionary<string, object>>(), It.IsAny<string[]>(), It.IsAny<ElasticSearchType>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<ListingESInfo>, int>(new List<ListingESInfo>(), It.IsAny<int>())));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website { IdWebsite = 1 },
					CurrentContext = new Context { IdAppUser = 1 }
				});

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
			var contactValidatorBL = new Mock<IContactValidatorBL>();
			var authorizationManager = new Mock<IAuthorizationManager>();
			var contactSyncApi = new Mock<IContactSyncApi>();
			var accountBL = new Mock<IAccountBL>();
			var contactPhoneProcessor = new Mock<IContactPhoneProcessor>();
			var companyLeadFlagProvider = new Mock<ICompanyLeadFlagProvider>();

			contactsDAL.Setup(dal => dal.CreateContactAsync(It.IsAny<ContactInfo>(), It.IsAny<int>(), It.IsAny<int>(),
					It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult(new ContactResultInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context(),
					Website = new Website()
				});

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
				elasticSearchConfigurationProvider.Object, contactESInfoByContactInfoGetter.Object,
				contactValidatorBL.Object, authorizationManager.Object, contactSyncApi.Object, accountBL.Object,
				contactPhoneProcessor.Object, companyLeadFlagProvider.Object);

			//Act
			var result = await contactsBL.CreateContactAsync(new Contact(), It.IsAny<bool>());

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
			var contactValidatorBL = new Mock<IContactValidatorBL>();
			var authorizationManager = new Mock<IAuthorizationManager>();
			var contactSyncApi = new Mock<IContactSyncApi>();
			var accountBL = new Mock<IAccountBL>();
			var contactPhoneProcessor = new Mock<IContactPhoneProcessor>();
			var companyLeadFlagProvider = new Mock<ICompanyLeadFlagProvider>();

			contactsDAL.Setup(dal => dal.UpdateContactAsync(It.IsAny<ContactInfo>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new ContactResultInfo()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context(),
					Website = new Website()
				});

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			contactESInfoByContactInfoGetter.Setup(getter => getter.GetRecordAsync(It.IsAny<ContactInfo>(),
					It.IsAny<ContactInfo>()))
				.Returns(Task.FromResult(new ContactESInfo()));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
				elasticSearchConfigurationProvider.Object, contactESInfoByContactInfoGetter.Object,
				contactValidatorBL.Object, authorizationManager.Object, contactSyncApi.Object, accountBL.Object,
				contactPhoneProcessor.Object, companyLeadFlagProvider.Object);

			//Act
			var result = await contactsBL.UpdateContactAsync(new Contact(), It.IsAny<bool>());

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

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
				elasticSearchConfigurationProvider.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await contactsBL.DeleteContactAsync(It.IsAny<int>());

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
				.Returns(new ApplicationUser
				{
					Website = new Website(),
					CurrentContext = new Context()
				});

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetContactNotesAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>());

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

			contactsDAL.Setup(dal => dal.GetContactByIdContactAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(new ContactInfo()));

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			contactESInfoByContactInfoGetter.Setup(getter => getter.GetRecordAsync(It.IsAny<ContactInfo>(), It.IsAny<ContactInfo>())).Returns(Task.FromResult(new ContactESInfo()));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
				elasticSearchConfigurationProvider.Object, contactESInfoByContactInfoGetter.Object);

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

			contactsDAL.Setup(dal => dal.GetContactByIdLeadAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(new ContactInfo()));

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
				elasticSearchConfigurationProvider.Object, contactESInfoByContactInfoGetter.Object);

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

			contactsDAL.Setup(dal => dal.GetContactByIdContactAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(new ContactInfo()));

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			contactESInfoByContactInfoGetter.Setup(getter => getter.GetRecordAsync(It.IsAny<ContactInfo>(), It.IsAny<ContactInfo>())).Returns(Task.FromResult(new ContactESInfo()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
				elasticSearchConfigurationProvider.Object, contactESInfoByContactInfoGetter.Object);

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

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
				elasticSearchConfigurationProvider.Object, contactESInfoByContactInfoGetter.Object);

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

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser());

			timeZoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime?>(), It.IsAny<int>())).Returns(DateTime.Now);

			contactsDAL.Setup(dal => dal.UpdateLastActiveDateAsync(It.IsAny<int>(), It.IsAny<DateTime>()))
				.Returns(Task.FromResult(true));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
				elasticSearchConfigurationProvider.Object, contactESInfoByContactInfoGetter.Object);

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
		public async Task Test_GetContactCompaniesBySearchTermAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetContactCompaniesBySearchTermAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ContactCompanyInfo>>(new List<ContactCompanyInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website() });

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetContactCompaniesBySearchTermAsync(It.IsAny<string>(), It.IsAny<int>());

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

			timeZoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime?>(), It.IsAny<int>())).Returns(DateTime.Now);

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object,
				elasticSearchConfigurationProvider.Object, contactESInfoByContactInfoGetter.Object);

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
					dal.GetFilteredListingsAsync(It.IsAny<IEnumerable<string>>(), It.IsAny< IEnumerable<int>>(), It.IsAny<ListingsQueryType>(), It.IsAny<Dictionary<string, object>>(), It.IsAny<string[]>(), It.IsAny<ElasticSearchType>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<ListingESInfo>, int>(new List<ListingESInfo>(), It.IsAny<int>())));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website(),
					AccountHierarchy = string.Empty,
					WebsiteAccountHierarchy = string.Empty,
					CurrentContext = new Context { IdAppUserContext = 1 }
				});

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result =
				await
					contactsBL.GetMatchedListingsAsync(It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<int>(),
						It.IsAny<IEnumerable<ContactLocation>>(), It.IsAny<IEnumerable<PropertyType>>(), It.IsAny<IEnumerable<Channel>>(), It.IsAny<int>(), It.IsAny<int>());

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
					dal.GetFilteredListingsAsync(It.IsAny<IEnumerable<string>>(), It.IsAny< IEnumerable<int>>(), It.IsAny<ListingsQueryType>(), It.IsAny<Dictionary<string, object>>(), null, ElasticSearchType.Listings, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<ListingESInfo>, int>(new List<ListingESInfo>(), It.IsAny<int>())));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context(),
					Website = new Website()
				});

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
					dal.GetFilteredListingsAsync(It.IsAny<IEnumerable<string>>(), It.IsAny< IEnumerable<int>>(), It.IsAny<ListingsQueryType>(), It.IsAny<Dictionary<string, object>>(), null, ElasticSearchType.Listings, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<ListingESInfo>, int>(new List<ListingESInfo>(), It.IsAny<int>())));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context(),
					Website = new Website()
				});

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetContactTagsForDripAsync(It.IsAny<IEnumerable<StringValue>>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetCompanySendOnlyContactTagsAsync()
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
						dal.GetFilteredListingsAsync(It.IsAny<IEnumerable<string>>(), It.IsAny< IEnumerable<int>>(), It.IsAny<ListingsQueryType>(), It.IsAny<Dictionary<string, object>>(), It.IsAny<string[]>(), It.IsAny<ElasticSearchType>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<ListingESInfo>, int>(new List<ListingESInfo>(), It.IsAny<int>())));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetCompanySendOnlyContactTagsAsync();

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
					dal.GetFilteredListingsAsync(It.IsAny<IEnumerable<string>>(), It.IsAny< IEnumerable<int>>(), It.IsAny<ListingsQueryType>(), It.IsAny<Dictionary<string, object>>(), null, ElasticSearchType.Listings, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<ListingESInfo>, int>(new List<ListingESInfo>(), It.IsAny<int>())));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context(),
					Website = new Website()
				});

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
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context(),
					Website = new Website()
				});

			contactsDAL.Setup(dal => dal.TagContactsAsync(It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<int>())).Returns(Task.FromResult(false));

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
					dal.GetFilteredListingsAsync(It.IsAny<IEnumerable<string>>(), It.IsAny< IEnumerable<int>>(), It.IsAny<ListingsQueryType>(), It.IsAny<Dictionary<string, object>>(), null, ElasticSearchType.Listings, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<ListingESInfo>, int>(new List<ListingESInfo>(), It.IsAny<int>())));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context(),
					Website = new Website()
				});

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			AsyncTestDelegate testDelegate =
				async () => await contactsBL.UpdateContactTagAsync(new ContactTag());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_RemoveTagsAsync()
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
			AsyncTestDelegate testDelegate = async () => await contactsBL.RemoveTagsAsync(It.IsNotNull<IEnumerable<IntValue>>());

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
					dal.GetFilteredListingsAsync(It.IsAny<IEnumerable<string>>(), It.IsAny< IEnumerable<int>>(), It.IsAny<ListingsQueryType>(), It.IsAny<Dictionary<string, object>>(), null, ElasticSearchType.Listings, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<ListingESInfo>, int>(new List<ListingESInfo>(), It.IsAny<int>())));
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
		public async Task Test_GetETeamMembersAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingSearchFiltersBL = new Mock<IListingSearchFilters>();
			var listingsDAL = new Mock<IListingsDAL>();
			var dxServiceProxyBL = new Mock<IDXServiceProxyBL>();

			contactsDAL.Setup(dal => dal.GetETeamMembersAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<ETeamMemberInfo>>(new List<ETeamMemberInfo>()));

			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context(),
					Website = new Website()
				});

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, appUserProvider.Object,
				configurationBL.Object, listingSearchFiltersBL.Object, listingsDAL.Object, dxServiceProxyBL.Object);

			//Act
			var result = await contactsBL.GetETeamMembersAsync();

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
				.Returns(new ApplicationUser { Website = new Website(), CurrentContext = new Context { IdAppUserContext = 1 } });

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
			var agentFollowUpContactsGetter = new Mock<IAgentFollowUpContactsGetter>();
			var clearingCenterManagerFollowUpContactsGetter = new Mock<IClearingCenterManagerFollowUpContactsGetter>();
			var clearingCenterConsultantFollowUpContactsGetter = new Mock<IClearingCenterConsultantFollowUpContactsGetter>();
			var cityRealtyManagerFollowUpContactsGetter = new Mock<ICityRealtyManagerFollowUpContactsGetter>();
			var cityRealtyConsultantFollowUpContactsGetter = new Mock<ICityRealtyConsultantFollowUpContactsGetter>();
			var authorizationManager = new Mock<IAuthorizationManager>();

			contactsDAL.Setup(dal => dal.SearchFollowUpContactsAsync(It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<DateTime?>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(),
				It.IsAny<bool>(), It.IsAny<string>())).Returns(Task.FromResult(
				new Tuple<IEnumerable<ContactESInfo>, int>(new List<ContactESInfo>(), It.IsAny<int>())));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			configurationBL.Setup(config => config.GetFollowUpLeadConfigurationInfoAsync())
				.Returns(Task.FromResult(new FollowUpLeadConfiguration() { Rules = "{test:3}" }));

			timeZoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime?>(), It.IsAny<int>()))
				.Returns(DateTime.Now);

			agentFollowUpContactsGetter.Setup(provider => provider.GetAsync(It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<DateTime?>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(),
				It.IsAny<bool>(), It.IsAny<string>())).Returns(
				Task.FromResult(new Tuple<IEnumerable<ContactESInfo>, int>(new List<ContactESInfo>(), 0)));

			var contactsBL = new ContactsBL(contactsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				authorizationManager.Object, configurationBL.Object, agentFollowUpContactsGetter.Object,
				clearingCenterManagerFollowUpContactsGetter.Object,
				clearingCenterConsultantFollowUpContactsGetter.Object, cityRealtyManagerFollowUpContactsGetter.Object,
				cityRealtyConsultantFollowUpContactsGetter.Object);

			//Act
			var result = await contactsBL.SearchFollowUpContactsAsync("test", It.IsAny<bool>(), It.IsAny<int>(),
				It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>());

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
		public async Task Test_MatchingRentersByAgentSearcher_GetAsync()
		{
			//Arrange
			var matchingRentersByAgentResultsGetter = new Mock<IMatchingRentersByAgentResultsGetter>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();

			matchingRentersByAgentResultsGetter.Setup(
					getter => getter.GetAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<LandlordESInfo>()))
				.Returns(Task.FromResult<IEnumerable<ContactESInfo>>(new List<ContactESInfo>()));

			var matchingRentersByAgentSearcher = new MatchingRentersByAgentSearcher(matchingRentersByAgentResultsGetter.Object, contactInfoByContactESInfoGetter.Object);

			//Act
			var result = await matchingRentersByAgentSearcher.GetAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<LandlordESInfo>());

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
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			accountDAL.Setup(
				dal =>
					dal.GetApplicationUserInfoByIdAppUserAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<ApplicationUserInfo>(new ApplicationUserInfo()));

			contactsByContactIdsResultGetter.Setup(getter =>
					getter.GetAsync(It.IsAny<IEnumerable<int>>(),
						It.IsAny<IEnumerable<Expression<Func<ContactESInfo, object>>>>()))
				.Returns(Task.FromResult<IEnumerable<ContactESInfo>>(new List<ContactESInfo>()));


			matchingRentersByAgentSearcher.Setup(agentSearcher =>
					agentSearcher.GetAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<LandlordESInfo>()))
				.Returns(Task.FromResult<IEnumerable<Contact>>(new List<Contact>()));

			var matchingRentersSearcher = new MatchingRentersSearcher(matchingRentersByAgentSearcher.Object,
				accountDAL.Object, contactsByContactIdsResultGetter.Object, applicationUserProvider.Object);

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
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			contactsByContactIdsResultGetter.Setup(getter =>
					getter.GetAsync(It.IsAny<IEnumerable<int>>(),
						It.IsAny<IEnumerable<Expression<Func<ContactESInfo, object>>>>()))
				.Returns(Task.FromResult<IEnumerable<ContactESInfo>>(new List<ContactESInfo>()));


			matchingRentersByAgentSearcher.Setup(agentSearcher =>
					agentSearcher.GetAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<LandlordESInfo>()))
				.Returns(Task.FromResult<IEnumerable<Contact>>(new List<Contact>()));

			var matchingRentersSearcher = new MatchingRentersSearcher(matchingRentersByAgentSearcher.Object,
				accountDAL.Object, contactsByContactIdsResultGetter.Object, applicationUserProvider.Object);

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
							getter.GetMatchingResidentialBuyerIdsByAgentAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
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
							getter.GetOwnMatchingResidentialBuyerIdsWithRankAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()))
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

			agentsWithMatchingResidentialBuyersGetter.Setup(getter =>
					getter.GetAsync(It.IsAny<IList<int>>(), It.IsAny<DateTime?>(), It.IsAny<SellerESInfo>()))
				.Returns(Task.FromResult<IDictionary<string, int>>(new Dictionary<string, int>()));

			contactsByContactIdsResultGetter
				.Setup(
					getter =>
						getter.GetAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<IEnumerable<Expression<Func<ContactESInfo, object>>>>()))
				.Returns(Task.FromResult<IEnumerable<ContactESInfo>>(new List<ContactESInfo>()));

			matchingResidentialBuyerIdsGetter
				.Setup(
					getter =>
						getter.GetMatchingResidentialBuyersIdsFromOtherAgentsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult<IEnumerable<int>>(new List<int>()));

			var agentsWithMatchingResidentialBuyersSearcher = new AgentsWithMatchingResidentialBuyersSearcher(agentsWithMatchingResidentialBuyersGetter.Object, contactsByContactIdsResultGetter.Object, matchingResidentialBuyerIdsGetter.Object, accountDAL.Object);

			//Act
			var result = await agentsWithMatchingResidentialBuyersSearcher.GetAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);

		}

		[Test]
		public async Task Test_MatchingResidentialBuyersSearcher_ListingOwnMatchingBuyers_GetAsync()
		{
			//Arrange
			var listingsBL = new Mock<IListingsBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var matchingResidentialBuyersByIdsSearcher = new Mock<IMatchingResidentialBuyersByIdsSearcher>();
			var matchingResidentialBuyerIdsGetter = new Mock<IMatchingResidentialBuyerIdsGetter>();
			var rankByContactIdsGetter = new Mock<IRankByContactIdsGetter>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context { IdAppUser = 1 }
				});

			matchingResidentialBuyerIdsGetter
				.Setup(
						getter =>
							getter.GetListingOwnMatchingResidentialBuyersIdsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult<IEnumerable<ContactRankInfo>>(new List<ContactRankInfo>()));

			matchingResidentialBuyersByIdsSearcher
				.Setup(
					searcher => searcher.GetAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<SellerESInfo>()))
				.Returns(Task.FromResult<IEnumerable<Contact>>(new List<Contact>()));

			listingsBL
				.Setup(listings => listings.GetRecordsByIdsAsync(null, new string[] { "123-l-567-234598" }, new string[] { "address" }, ElasticSearchType.Listings))
				.Returns(Task.FromResult(new Tuple<IEnumerable<ListingES>, int>(new List<ListingES>(), 0)));

			rankByContactIdsGetter
				.Setup(getter => getter.GetAsync(It.IsAny<IEnumerable<IntValueInfo>>()))
				.Returns(Task.FromResult<IEnumerable<ContactRankInfo>>(new List<ContactRankInfo>()));

			var matchingResidentialBuyersSearcher = new MatchingResidentialBuyersSearcher(matchingResidentialBuyerIdsGetter.Object, matchingResidentialBuyersByIdsSearcher.Object, applicationUserProvider.Object, listingsBL.Object, rankByContactIdsGetter.Object);

			//Act
			var result = await matchingResidentialBuyersSearcher.GetAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_AgentsWithMatchingResidentialBuyersSearcherForListing_GetAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var agentsWithMatchingResidentialBuyersGetter = new Mock<IAgentsWithMatchingResidentialBuyersGetter>();
			var contactsByContactIdsResultGetter = new Mock<IContactsByContactIdsResultGetter>();
			var matchingResidentialBuyerIdsGetter = new Mock<IMatchingResidentialBuyerIdsGetter>();
			var listingsBL = new Mock<IListingsBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();


			accountDAL.Setup(dal =>
					dal.GetApplicationUsersByIdAgentsAsync(It.IsAny<IEnumerable<string>>()))
				.Returns(Task.FromResult<IEnumerable<ApplicationUserInfo>>(new List<ApplicationUserInfo>()));

			agentsWithMatchingResidentialBuyersGetter.Setup(getter =>
					getter.GetAsync(It.IsAny<IList<int>>(), It.IsAny<DateTime?>(), It.IsAny<SellerESInfo>()))
				.Returns(Task.FromResult<IDictionary<string, int>>(new Dictionary<string, int>()));

			contactsByContactIdsResultGetter.Setup(getter => getter.GetAsync(
					It.IsAny<IEnumerable<int>>(), It.IsAny<IEnumerable<Expression<Func<ContactESInfo, object>>>>()))
				.Returns(Task.FromResult<IEnumerable<ContactESInfo>>(new List<ContactESInfo>()));

			matchingResidentialBuyerIdsGetter.Setup(getter =>
					getter.GetListingMatchingResidentialBuyersIdsFromOtherAgents(It.IsAny<int>(),
						It.IsAny<IEnumerable<StringValueInfo>>(), It.IsAny<string>(), It.IsAny<string>(),
						It.IsAny<string>()))
				.Returns(Task.FromResult<IEnumerable<int>>(new List<int>()));

			listingsBL
				.Setup(listings => listings.GetRecordsByIdsAsync(null, new string[] { "123-l-567-234598" }, new string[] { "address" }, ElasticSearchType.Listings))
				.Returns(Task.FromResult(new Tuple<IEnumerable<ListingES>, int>(new List<ListingES>(), 0)));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context { IdAppUserContext = 1 }
				});

			var agentsWithMatchingResidentialBuyersSearcher = new AgentsWithMatchingResidentialBuyersSearcher(agentsWithMatchingResidentialBuyersGetter.Object, contactsByContactIdsResultGetter.Object, matchingResidentialBuyerIdsGetter.Object, accountDAL.Object, listingsBL.Object, applicationUserProvider.Object);

			//Act
			var result = await agentsWithMatchingResidentialBuyersSearcher.GetAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);

		}

		
		[Test]
		public async Task Test_AddLeadListingAssociationAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			var contactsBL = new ContactsBL(contactsDAL.Object, applicationUserProvider.Object);

			contactsDAL.Setup(dal => dal.AddLeadListingAssociationAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));
			//Act
			var result = await contactsBL.AddLeadListingAssociationAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_DeleteLeadListingAssociationAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context() { IdAppUserContext = 1}
				});

			var contactsBL = new ContactsBL(contactsDAL.Object, applicationUserProvider.Object);

			contactsDAL.Setup(dal => dal.DeleteLeadListingAssociationAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(1));
			//Act
			var result = await contactsBL.DeleteLeadListingAssociationAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

	}
}