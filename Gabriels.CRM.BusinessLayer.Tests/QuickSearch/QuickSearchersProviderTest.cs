using System.Threading;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Contacts.Searchers;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.BusinessLayer.QuickSearch;
using Gabriels.CRM.BusinessLayer.QuickSearch.Searcher;
using Gabriels.CRM.Common.Authorization;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.QuickSearch
{
	[TestFixture]
	public class QuickSearchersProviderTest
	{
		[Test]
		public async Task Test_GetQuickSearchersDictionaryByCurrentWebsiteConfigurationAsync_When_Null_Config_Returns_Empty_Dictionary()
		{
			//Arrange
			var quickSearchConfigurationBL = new Mock<IQuickSearchConfigurationBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var quickSearcherFactory = new Mock<IQuickSearcherFactory>();

			quickSearchConfigurationBL.Setup(bl => bl.GetQuickSearchConfigurationAsync()).Returns(() => Task.FromResult<QuickSearchConfiguration>(null));

			var quickSearchersProvider = new QuickSearchersProvider(quickSearchConfigurationBL.Object, applicationUserProvider.Object, quickSearcherFactory.Object);

			//Act
			var result = await quickSearchersProvider.GetQuickSearchersDictionaryByCurrentWebsiteConfigurationAsync(It.IsAny<string>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsEmpty(result);
		}

		[Test]
		public async Task Test_GetQuickSearchersDictionaryByCurrentWebsiteConfigurationAsync()
		{
			//Arrange
			var quickSearchConfigurationBL = new Mock<IQuickSearchConfigurationBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var quickSearcherFactory = new Mock<IQuickSearcherFactory>();

			quickSearchConfigurationBL.Setup(bl => bl.GetQuickSearchConfigurationAsync())
				.Returns(() => Task.FromResult(new QuickSearchConfiguration
				{
					Sections = new []
					{
						new QuickSearchSectionConfiguration
						{
							Searchers = new []
							{
								new QuickSearcherConfiguration
								{
									TypeName = typeof(LeadsDetailsSearcher).Name
								}, 
							}
						}, 
					}
				}));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			quickSearcherFactory.Setup(factory => factory.GetSearcher(It.IsAny<string>())).Returns(new LeadsDetailsSearcher(It.IsAny<IApplicationUserProvider>(), It.IsAny<IContactsBL>(), It.IsAny<IContactsSearcher>()));

			var quickSearchersProvider = new QuickSearchersProvider(quickSearchConfigurationBL.Object, applicationUserProvider.Object, quickSearcherFactory.Object);

			//Act
			var result = await quickSearchersProvider.GetQuickSearchersDictionaryByCurrentWebsiteConfigurationAsync(It.IsAny<string>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotEmpty(result);
		}
	}
}
