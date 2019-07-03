using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.QuickSearch;
using Gabriels.CRM.BusinessLayer.QuickSearch.Searcher;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Gabriels.CRM.DataAccessLayerContracts.QuickSearch;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.QuickSearch
{
	[TestFixture]
	public class QuickSearcherFactoryTest
	{

		private QuickSearcherFactory _factory { get; set; }

		[SetUp]
		public void Setup()
		{
			_factory = new QuickSearcherFactory(
								() => new LeadsDetailsSearcher(It.IsAny<IApplicationUserProvider>(), It.IsAny<ILeadsDetailsQuickSearchResultsGetter>()),
								() => new LeadsAdditionalDocsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new MyListingsDocumentsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new MyListingsDetailsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new MyListingsAdditionalDocsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new MLSListingsDocumentsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new MLSListingsDetailsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new MLSListingsAdditionalDocsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new ExpiredListingsDetailsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new PocketListingsDetailsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new ListingAlertsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new MassEmailsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new TemplatesSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new ContactDetailsSearcher(It.IsAny<IApplicationUserProvider>(), It.IsAny<IContactDetailsQuickSearchResultsGetter>()),
								() => new BusinessDealsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new BusinessDocumentsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new BusinessReportsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new ServiceProvidersSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new TeamsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new UsersSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new RSVPSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new AQProjectDetailsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new AEProjectDetailsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new CustomerDetailsSearcher(It.IsAny<IApplicationUserProvider>(), It.IsAny<ICustomerDetailsQuickSearchResultsGetter>()),
								() => new PMPProjectDetailsSearcher(It.IsAny<IQuickSearcherDAL>()),
								() => new WorkflowDetailsSearcher(It.IsAny<IQuickSearcherDAL>())

			);
		}

		[Test]
		public void Test_GetSearcher_LeadsDetailsSearcher()
		{
			//Arrange
			
			//Act
			var result = _factory.GetSearcher(typeof(LeadsDetailsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<LeadsDetailsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_MyListingsDocumentsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(MyListingsDocumentsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<MyListingsDocumentsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_MyListingsDetailsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(MyListingsDetailsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<MyListingsDetailsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_MyListingsAdditionalDocsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(MyListingsAdditionalDocsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<MyListingsAdditionalDocsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_MLSListingsDocumentsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(MLSListingsDocumentsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<MLSListingsDocumentsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_MLSListingsDetailsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(MLSListingsDetailsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<MLSListingsDetailsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_MLSListingsAdditionalDocsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(MLSListingsAdditionalDocsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<MLSListingsAdditionalDocsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_ExpiredListingsDetailsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(ExpiredListingsDetailsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<ExpiredListingsDetailsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_PocketListingsDetailsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(PocketListingsDetailsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<PocketListingsDetailsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_ListingAlertsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(ListingAlertsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<ListingAlertsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_MassEmailsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(MassEmailsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<MassEmailsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_TemplatesSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(TemplatesSearcher).Name);

			//Assert
			Assert.IsInstanceOf<TemplatesSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_ContactDetailsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(ContactDetailsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<ContactDetailsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_BusinessDealsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(BusinessDealsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<BusinessDealsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_BusinessDocumentsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(BusinessDocumentsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<BusinessDocumentsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_BusinessReportsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(BusinessReportsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<BusinessReportsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_ServiceProvidersSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(ServiceProvidersSearcher).Name);

			//Assert
			Assert.IsInstanceOf<ServiceProvidersSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_TeamsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(TeamsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<TeamsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_UsersSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(UsersSearcher).Name);

			//Assert
			Assert.IsInstanceOf<UsersSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_RSVPSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(RSVPSearcher).Name);

			//Assert
			Assert.IsInstanceOf<RSVPSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_AQProjectDetailsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(AQProjectDetailsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<AQProjectDetailsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_AEProjectDetailsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(AEProjectDetailsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<AEProjectDetailsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_CustomerDetailsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(CustomerDetailsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<CustomerDetailsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_PMPProjectDetailsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(PMPProjectDetailsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<PMPProjectDetailsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_WorkflowDetailsSearcher()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(typeof(WorkflowDetailsSearcher).Name);

			//Assert
			Assert.IsInstanceOf<WorkflowDetailsSearcher>(result);
		}

		[Test]
		public void Test_GetSearcher_When_No_Match_Returns_Null()
		{
			//Arrange

			//Act
			var result = _factory.GetSearcher(It.IsAny<string>());

			//Assert
			Assert.IsNull(result);
		}
	}
}
