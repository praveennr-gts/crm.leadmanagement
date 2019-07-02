using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.QuickSearch.Searcher;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayer.Entities.QuickSearch;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Gabriels.CRM.DataAccessLayerContracts.QuickSearch;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.QuickSearch
{
	[TestFixture]
	public class SearcherTest
	{
		[Test]
		public async Task Test_AEProjectDetailsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new AEProjectDetailsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetAEProjectDetailsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_AQProjectDetailsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new AQProjectDetailsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetAQProjectDetailsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_BusinessDealsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new BusinessDealsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetBusinessDealsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_BusinessDocumentsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new BusinessDocumentsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetBusinessDocumentsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_BusinessReportsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new BusinessReportsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetBusinessReportsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_ContactDetailsSearcher()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var contactDetailsQuickSearchResultsGetter = new Mock<IContactDetailsQuickSearchResultsGetter>();
			contactDetailsQuickSearchResultsGetter.Setup(getter => getter.GetAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<ContactESInfo>()));

			var searcher = new ContactDetailsSearcher(applicationUserProvider.Object, contactDetailsQuickSearchResultsGetter.Object);	

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_ExpiredListingsDetailsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new ExpiredListingsDetailsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetExpiredListingsDetailsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_LeadsAdditionalDocsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new LeadsAdditionalDocsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetLeadsAdditionalDocsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_LeadsDetailsSearcher()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var leadsDetailsQuickSearchResultsGetter = new Mock<ILeadsDetailsQuickSearchResultsGetter>();
			leadsDetailsQuickSearchResultsGetter.Setup(getter => getter.GetAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<ContactESInfo>()));

			var searcher = new LeadsDetailsSearcher(applicationUserProvider.Object, leadsDetailsQuickSearchResultsGetter.Object);

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_ListingAlertsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new ListingAlertsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetListingAlertsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_MassEmailsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new MassEmailsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetMassEmailsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_MLSListingsAdditionalDocsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new MLSListingsAdditionalDocsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetMLSListingsAdditionalDocsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_MLSListingsDetailsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new MLSListingsDetailsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetMLSListingsDetailsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_MLSListingsDocumentsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new MLSListingsDocumentsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetMLSListingsDocumentsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_MyListingsAdditionalDocsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new MyListingsAdditionalDocsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetMyListingsAdditionalDocsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_MyListingsDetailsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new MyListingsDetailsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetMyListingsDetailsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_MyListingsDocumentsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new MyListingsDocumentsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetMyListingsDocumentsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_PocketListingsDetailsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new PocketListingsDetailsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetPocketListingsDetailsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_RSVPSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new RSVPSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetRSVPQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_ServiceProvidersSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new ServiceProvidersSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetServiceProvidersQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_TeamsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new TeamsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetTeamsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_TemplatesSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new TemplatesSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetTemplatesQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UsersSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new UsersSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetUsersQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_CustomerDetailsSearcher()
		{
			//Arrange
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var customerDetailsQuickSearchResultsGetter = new Mock<ICustomerDetailsQuickSearchResultsGetter>();
			customerDetailsQuickSearchResultsGetter.Setup(getter => getter.GetAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<ContactESInfo>()));

			var searcher = new CustomerDetailsSearcher(applicationUserProvider.Object, customerDetailsQuickSearchResultsGetter.Object);

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_WorkflowDetailsSearcher()
		{
			//Arrange
			var quickSearcherDAL = new Mock<IQuickSearcherDAL>();
			var searcher = new WorkflowDetailsSearcher(quickSearcherDAL.Object);

			quickSearcherDAL.Setup(dal => dal.GetWorkflowDetailsQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(() => Task.FromResult(Enumerable.Empty<QuickSearchResultItemInfo>()));

			//Act
			var result = await searcher.GetQuickSearchResultsAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
