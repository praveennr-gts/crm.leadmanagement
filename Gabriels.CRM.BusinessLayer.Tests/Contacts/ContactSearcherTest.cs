using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.Contacts.Searchers;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.ListingSearch;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts
{
	[TestFixture]
	public class ContactSearcherTest
	{
		[Test]
		public async Task Test_SearchContactsAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var contactsForAgentGetter = new Mock<IContactsForAgentGetter>();
			var contactsForAdminGetter = new Mock<IContactsForAdminGetter>();
			var contactsForClearingCenterManagerGetter = new Mock<IContactsForClearingCenterManagerGetter>();
			var contactsForClearingCenterAndCityRealtyGetter = new Mock<IContactsForClearingCenterAndCityRealtyGetter>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var authorizationManager = new Mock<IAuthorizationManager>();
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
			var contactCollectionCityRealtyClearingCenterConsultantProcessor = new Mock<IContactCollectionCityRealtyClearingCenterConsultantProcessor>();
			var contactCollectionParentContactProcessor = new Mock<IContactCollectionParentContactProcessor>();
			var contactCollectionCompanyInfoProcessor = new Mock<IContactCollectionCompanyInfoProcessor>();
			var contactValidatorBL = new Mock<IContactValidatorBL>();

			var accountDAL = new Mock<IAccountDAL>();

			contactsForAgentGetter.Setup(getter => getter.GetAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IEnumerable<int>>(),
				It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<int>(),
				It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<IEnumerable<string>>(),
				It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(),
				It.IsAny<string>(), It.IsAny<IEnumerable<int>>(), It.IsAny<bool>(), It.IsAny<bool>(),
				It.IsAny<IEnumerable<string>>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(
					new Tuple<IEnumerable<ContactESInfo>, int>(new List<ContactESInfo>(), It.IsAny<int>())));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactSearcher = new ContactsSearcher(contactsDAL.Object, contactsForAgentGetter.Object,
				contactsForClearingCenterManagerGetter.Object, authorizationManager.Object,
				applicationUserProvider.Object, configurationBL.Object, accountDAL.Object,
				contactInfoByContactESInfoGetter.Object, metadataMapperFactory.Object,
				contactCollectionConsultantProcessor.Object,
				contactCollectionCityRealtyClearingCenterConsultantProcessor.Object,
				contactCollectionParentContactProcessor.Object, contactCollectionCompanyInfoProcessor.Object,
				contactsForClearingCenterAndCityRealtyGetter.Object, contactsForAdminGetter.Object);

			//Act
			var result = await contactSearcher.SearchContactsAsync(It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<bool>(), It.IsAny<IEnumerable<ContactType>>(), It.IsAny<IEnumerable<ContactType>>(),
				It.IsAny<IEnumerable<IntValue>>(), It.IsAny<IEnumerable<IntValue>>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_SearchContactsForClearingCenterManagerAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var contactsForAgentGetter = new Mock<IContactsForAgentGetter>();
			var contactsForAdminGetter = new Mock<IContactsForAdminGetter>();
			var contactsForClearingCenterManagerGetter = new Mock<IContactsForClearingCenterManagerGetter>();
			var contactsForClearingCenterAndCityRealtyGetter = new Mock<IContactsForClearingCenterAndCityRealtyGetter>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var authorizationManager = new Mock<IAuthorizationManager>();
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
			var contactCollectionCityRealtyClearingCenterConsultantProcessor = new Mock<IContactCollectionCityRealtyClearingCenterConsultantProcessor>();
			var contactCollectionParentContactProcessor = new Mock<IContactCollectionParentContactProcessor>();
			var contactCollectionCompanyInfoProcessor = new Mock<IContactCollectionCompanyInfoProcessor>();
			var contactValidatorBL = new Mock<IContactValidatorBL>();

			var accountDAL = new Mock<IAccountDAL>();

			contactsForClearingCenterManagerGetter.Setup(getter => getter.GetAsync(It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<IEnumerable<int>>(), It.IsAny<IEnumerable<string>>(),
					It.IsAny<IEnumerable<string>>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<IEnumerable<string>>(),
					It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(),
					It.IsAny<IEnumerable<int>>(), It.IsAny<IEnumerable<int>>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(
					new Tuple<IEnumerable<ContactESInfo>, int>(new List<ContactESInfo>(), It.IsAny<int>())));

			authorizationManager.Setup(manger => manger.UserHasClearingCenterManagerBehaviour).Returns(true);

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactSearcher = new ContactsSearcher(contactsDAL.Object, contactsForAgentGetter.Object,
				contactsForClearingCenterManagerGetter.Object, authorizationManager.Object,
				applicationUserProvider.Object, configurationBL.Object, accountDAL.Object,
				contactInfoByContactESInfoGetter.Object, metadataMapperFactory.Object,
				contactCollectionConsultantProcessor.Object,
				contactCollectionCityRealtyClearingCenterConsultantProcessor.Object,
				contactCollectionParentContactProcessor.Object, contactCollectionCompanyInfoProcessor.Object,
				contactsForClearingCenterAndCityRealtyGetter.Object, contactsForAdminGetter.Object);

			//Act
			var result = await contactSearcher.SearchContactsAsync(It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<bool>(), It.IsAny<IEnumerable<ContactType>>(), It.IsAny<IEnumerable<ContactType>>(),
				It.IsAny<IEnumerable<IntValue>>(), It.IsAny<IEnumerable<IntValue>>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_SearchContactsForCityRealtyConsultantAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var contactsForAgentGetter = new Mock<IContactsForAgentGetter>();
			var contactsForAdminGetter = new Mock<IContactsForAdminGetter>();
			var contactsForClearingCenterManagerGetter = new Mock<IContactsForClearingCenterManagerGetter>();
			var contactsForClearingCenterAndCityRealtyGetter = new Mock<IContactsForClearingCenterAndCityRealtyGetter>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var authorizationManager = new Mock<IAuthorizationManager>();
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
			var contactCollectionCityRealtyClearingCenterConsultantProcessor = new Mock<IContactCollectionCityRealtyClearingCenterConsultantProcessor>();
			var contactCollectionParentContactProcessor = new Mock<IContactCollectionParentContactProcessor>();
			var contactCollectionCompanyInfoProcessor = new Mock<IContactCollectionCompanyInfoProcessor>();
			var contactValidatorBL = new Mock<IContactValidatorBL>();

			var accountDAL = new Mock<IAccountDAL>();

			contactsForClearingCenterAndCityRealtyGetter.Setup(getter => getter.GetAsync(It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<IEnumerable<int>>(), It.IsAny<IEnumerable<string>>(),
				It.IsAny<IEnumerable<string>>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<IEnumerable<string>>(),
				It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>(),
				It.IsAny<string>(), It.IsAny<IEnumerable<int>>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(
					new Tuple<IEnumerable<ContactESInfo>, int>(new List<ContactESInfo>(), It.IsAny<int>())));

			authorizationManager.Setup(manger => manger.UserHasCityRealtyConsultantBehaviour).Returns(true);

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactSearcher = new ContactsSearcher(contactsDAL.Object, contactsForAgentGetter.Object,
				contactsForClearingCenterManagerGetter.Object, authorizationManager.Object,
				applicationUserProvider.Object, configurationBL.Object, accountDAL.Object,
				contactInfoByContactESInfoGetter.Object, metadataMapperFactory.Object,
				contactCollectionConsultantProcessor.Object,
				contactCollectionCityRealtyClearingCenterConsultantProcessor.Object,
				contactCollectionParentContactProcessor.Object, contactCollectionCompanyInfoProcessor.Object,
				contactsForClearingCenterAndCityRealtyGetter.Object, contactsForAdminGetter.Object);

			//Act
			var result = await contactSearcher.SearchContactsAsync(It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<bool>(), It.IsAny<IEnumerable<ContactType>>(), It.IsAny<IEnumerable<ContactType>>(),
				It.IsAny<IEnumerable<IntValue>>(), It.IsAny<IEnumerable<IntValue>>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}