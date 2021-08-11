using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.ListingSearch;
using Gabriels.CRM.BusinessLayer.Tags.Getters;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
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
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;

namespace Gabriels.CRM.BusinessLayer.Tests.Tags
{
	[TestFixture]
	public class AppUserTagsGetterTest
	{
		public Mock<IAuthorizationManager> authorizationManager;
		public Mock<IApplicationUserProvider> applicationUserProvider;
		public Mock<ApplicationUser> appUser;
		public Mock<Context> context;
		public Mock<ITagsContactsCountGetter> tagContactsNumberGetter;
		public Mock<ITagsContactsCountForClearingCenterManagerGetter> tagsContactsCountForClearingCenterManagerGetter;
		public Mock<IAccountDAL> accountDAL;
		public Mock<IContactsDAL> contactsDAL;
		public Mock<IConfigurationBL> configurationBL;

		[SetUp]
		public void Setup()
		{
			authorizationManager = new Mock<IAuthorizationManager>();
			applicationUserProvider = new Mock<IApplicationUserProvider>();
			appUser = new Mock<ApplicationUser>();
			context = new Mock<Context>();
			tagContactsNumberGetter = new Mock<ITagsContactsCountGetter>();
			tagsContactsCountForClearingCenterManagerGetter = new Mock<ITagsContactsCountForClearingCenterManagerGetter>();
			accountDAL = new Mock<IAccountDAL>();
			contactsDAL = new Mock<IContactsDAL>();
			configurationBL = new Mock<IConfigurationBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
		}

		[Test]
		public async Task Test_GetAsync()
		{
			//Arrange
			tagContactsNumberGetter.Setup(getter => getter.GetAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<List<int>>(), It.IsAny<List<string>>()))
				.Returns(Task.FromResult((IDictionary<string, long?>)new Dictionary<string, long?>()));

			contactsDAL.Setup(dal => dal.GetContactTagsAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>()))
					.Returns(Task.FromResult((IEnumerable<ContactTagInfo>)new List<ContactTagInfo>()));


			var appUserTagsGetter = new AppUserTagsSearcher(authorizationManager.Object, applicationUserProvider.Object, tagContactsNumberGetter.Object, tagsContactsCountForClearingCenterManagerGetter.Object, accountDAL.Object, contactsDAL.Object, configurationBL.Object);

			//Act
			var result = await appUserTagsGetter.GetAsync(It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_ForClearingCenterManagerGetAsync()
		{
			//Arrange
			authorizationManager.Setup(manger => manger.UserHasClearingCenterManagerBehaviour).Returns(true);

			tagContactsNumberGetter.Setup(getter => getter.GetAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<List<int>>(), It.IsAny<List<string>>()))
				.Returns(Task.FromResult((IDictionary<string, long?>)new Dictionary<string, long?>()));

			contactsDAL.Setup(dal => dal.GetContactTagsAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(Task.FromResult((IEnumerable<ContactTagInfo>)new List<ContactTagInfo>()));


			var appUserTagsGetter = new AppUserTagsSearcher(authorizationManager.Object, applicationUserProvider.Object, tagContactsNumberGetter.Object, tagsContactsCountForClearingCenterManagerGetter.Object, accountDAL.Object, contactsDAL.Object, configurationBL.Object);

			//Act
			var result = await appUserTagsGetter.GetAsync(It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetTagsWithCountForDripAsync()
		{
			//Arrange
			tagContactsNumberGetter.Setup(getter => getter.GetAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<List<int>>(), It.IsAny<List<string>>()))
				.Returns(Task.FromResult((IDictionary<string, long?>)new Dictionary<string, long?>()));

			contactsDAL.Setup(dal => dal.GetContactTagsForDripAsync(It.IsAny<int>(), It.IsAny<IEnumerable<StringValueInfo>>(), It.IsAny<bool>()))
					.Returns(Task.FromResult((IEnumerable<ContactTagInfo>)new List<ContactTagInfo>()));


			var appUserTagsGetter = new AppUserTagsSearcher(authorizationManager.Object, applicationUserProvider.Object, tagContactsNumberGetter.Object, tagsContactsCountForClearingCenterManagerGetter.Object, accountDAL.Object, contactsDAL.Object, configurationBL.Object);

			//Act
			var result = await appUserTagsGetter.GetTagsWithCountForDripAsync(It.IsAny<IEnumerable<StringValue>>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}