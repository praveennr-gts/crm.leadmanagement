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
		[Test]
		public async Task Test_GetAsync()
		{
			//Arrange
			var authorizationManager = new Mock<IAuthorizationManager>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var tagContactsNumberGetter = new Mock<ITagsContactsCountGetter>();
			var tagsContactsCountForClearingCenterManagerGetter = new Mock<ITagsContactsCountForClearingCenterManagerGetter>();
			var accountDAL = new Mock<IAccountDAL>();
			var contactsDAL = new Mock<IContactsDAL>();
			var configurationBL = new Mock<IConfigurationBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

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
			var authorizationManager = new Mock<IAuthorizationManager>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var tagContactsNumberGetter = new Mock<ITagsContactsCountGetter>();
			var tagsContactsCountForClearingCenterManagerGetter = new Mock<ITagsContactsCountForClearingCenterManagerGetter>();
			var accountDAL = new Mock<IAccountDAL>();
			var contactsDAL = new Mock<IContactsDAL>();
			var configurationBL = new Mock<IConfigurationBL>();

			authorizationManager.Setup(manger => manger.UserHasClearingCenterManagerBehaviour).Returns(true);

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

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
	}
}