using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.Contacts.Searchers;
using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.Entities.Account;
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
using Gabriels.CRM.DataAccessLayer.Contacts.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts
{
	[TestFixture]
	public class AssignedContactSearcherTest
	{
		[Test]
		public async Task Test_GetAsync()
		{
			//Arrange
			var contactsDAL = new Mock<IContactsDAL>();
			var assignedContactsGetter = new Mock<IAssignedContactsGetter>();
			new Mock<IContactsForClearingCenterManagerGetter>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var elasticSearchConfigurationProvider = new Mock<IElasticSearchConfigurationProvider>();
			var authorizationManager = new Mock<IAuthorizationManager>();
			var contactInfoByContactESInfoGetter = new Mock<IContactInfoByContactESInfoGetter>();
			var metadataMapperFactory = new Mock<IMetadataMapperFactory>();
			var contactCollectionCityRealtyClearingCenterConsultantProcessor = new Mock<IContactCollectionCityRealtyClearingCenterConsultantProcessor>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var accountDAL = new Mock<IAccountDAL>();

			assignedContactsGetter.Setup(
					dal => dal.GetAsync(It.IsAny<string>(), 
						It.IsAny<string>(), It.IsAny<IEnumerable<int>>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(),
						It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>()))
				.Returns(Task.FromResult(
					new Tuple<IEnumerable<ContactESInfo>, int>(new List<ContactESInfo>(), It.IsAny<int>())));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());
			
			timeZoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime?>(), It.IsAny<int>())).Returns(DateTime.Now);

			elasticSearchConfigurationProvider.Setup(provider => provider.Enabled).Returns(true);

			var contactSearcher = new AssignedContactsSearcher(contactsDAL.Object, assignedContactsGetter.Object, authorizationManager.Object, applicationUserProvider.Object, 
				accountDAL.Object, contactInfoByContactESInfoGetter.Object, metadataMapperFactory.Object,
				contactCollectionCityRealtyClearingCenterConsultantProcessor.Object, timeZoneBL.Object);

			//Act
			var result =
				await
					contactSearcher.GetAsync(It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
