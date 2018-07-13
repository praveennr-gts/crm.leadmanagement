using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.BusinessLayer.QuickSearch;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.DataAccessLayer.Entities.QuickSearch;
using Gabriels.CRM.DataAccessLayerContracts.QuickSearch;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.QuickSearch
{
	[TestFixture]
	public class QuickSearchConfigurationBLTest
	{
		[Test]
		public async Task Test_GetQuickSearchConfigurationAsync_WhenNoRecord_Returns_Null()
		{
			//Arrange
			var quickSearchConfigurationDAL = new Mock<IQuickSearchConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var authorizationManager = new Mock<IAuthorizationManager>();
			var jsSerializer = new Mock<IJSSerializer>();

			quickSearchConfigurationDAL.Setup(dal => dal.GetQuickSearchConfigurationAsync(It.IsAny<int>())).Returns(() => Task.FromResult<QuickSearchConfigurationInfo>(null));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var quickSearchConfigurationBL = new QuickSearchConfigurationBL(quickSearchConfigurationDAL.Object, applicationUserProvider.Object, authorizationManager.Object, jsSerializer.Object);

			//Act
			var result = await quickSearchConfigurationBL.GetQuickSearchConfigurationAsync();

			//Assert
			Assert.IsNull(result);
		}

		[Test]
		public async Task Test_GetQuickSearchConfigurationAsync_WhenEmptyOrNullConfiguration_Returns_Null()
		{
			//Arrange
			var quickSearchConfigurationDAL = new Mock<IQuickSearchConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var authorizationManager = new Mock<IAuthorizationManager>();
			var jsSerializer = new Mock<IJSSerializer>();

			quickSearchConfigurationDAL.Setup(dal => dal.GetQuickSearchConfigurationAsync(It.IsAny<int>())).Returns(() => Task.FromResult(new QuickSearchConfigurationInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var quickSearchConfigurationBL = new QuickSearchConfigurationBL(quickSearchConfigurationDAL.Object, applicationUserProvider.Object, authorizationManager.Object, jsSerializer.Object);

			//Act
			var result = await quickSearchConfigurationBL.GetQuickSearchConfigurationAsync();

			//Assert
			Assert.IsNull(result);
		}

		[Test]
		public async Task Test_GetQuickSearchConfigurationAsync_Searchers_Should_Be_Removed_When_Permission_Missing()
		{
			//Arrange
			var quickSearchConfigurationDAL = new Mock<IQuickSearchConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var authorizationManager = new Mock<IAuthorizationManager>();
			var jsSerializer = new Mock<IJSSerializer>();

			quickSearchConfigurationDAL.Setup(dal => dal.GetQuickSearchConfigurationAsync(It.IsAny<int>())).Returns(() => Task.FromResult(new QuickSearchConfigurationInfo { Json = "test" }));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });
			authorizationManager.Setup(manager => manager.IsUserAuthorized(It.IsAny<IEnumerable<string>>(), It.IsAny<int>())).Returns(false);
			jsSerializer.Setup(serializer => serializer.Deserialize<QuickSearchConfiguration>(It.IsAny<string>()))
				.Returns(new QuickSearchConfiguration
				{
					Sections = new[]
					{
						new QuickSearchSectionConfiguration
						{
							Searchers = new[]
							{
								new QuickSearcherConfiguration(),
							}
						},
					}
				});

			var quickSearchConfigurationBL = new QuickSearchConfigurationBL(quickSearchConfigurationDAL.Object, applicationUserProvider.Object, authorizationManager.Object, jsSerializer.Object);

			//Act
			var result = await quickSearchConfigurationBL.GetQuickSearchConfigurationAsync();

			//Assert
			Assert.IsEmpty(result.Sections.ToArray()[0].Searchers);
		}

		[Test]
		public async Task Test_GetQuickSearchConfigurationAsync_QuickLinks_Should_Be_Removed_When_Permission_Missing()
		{
			//Arrange
			var quickSearchConfigurationDAL = new Mock<IQuickSearchConfigurationDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var authorizationManager = new Mock<IAuthorizationManager>();
			var jsSerializer = new Mock<IJSSerializer>();

			quickSearchConfigurationDAL.Setup(dal => dal.GetQuickSearchConfigurationAsync(It.IsAny<int>())).Returns(() => Task.FromResult(new QuickSearchConfigurationInfo { Json = "test" }));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });
			authorizationManager.Setup(manager => manager.IsUserAuthorized(It.IsAny<IEnumerable<string>>(), It.IsAny<int>())).Returns(false);
			jsSerializer.Setup(serializer => serializer.Deserialize<QuickSearchConfiguration>(It.IsAny<string>()))
				.Returns(new QuickSearchConfiguration
				{
					QuickLinks = new []
					{
						new QuickLinkConfiguration(), 
					}
				});

			var quickSearchConfigurationBL = new QuickSearchConfigurationBL(quickSearchConfigurationDAL.Object, applicationUserProvider.Object, authorizationManager.Object, jsSerializer.Object);

			//Act
			var result = await quickSearchConfigurationBL.GetQuickSearchConfigurationAsync();

			//Assert
			Assert.IsEmpty(result.QuickLinks);
		}
	}
}
