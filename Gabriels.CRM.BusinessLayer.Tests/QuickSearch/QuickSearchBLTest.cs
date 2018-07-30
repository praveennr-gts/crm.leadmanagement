using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.QuickSearch;
using Gabriels.CRM.BusinessLayer.QuickSearch;
using Gabriels.CRM.BusinessLayer.QuickSearch.Searcher;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.QuickSearch
{
	[TestFixture]
	public class QuickSearchBLTest
	{
		[Test]
		public async Task Test_GetQuickSearchResultAsync()
		{
			//Arrange
			var quickSearchConfigurationBL = new Mock<IQuickSearchConfigurationBL>();
			var quickSearchersProvider = new Mock<IQuickSearchersProvider>();

			quickSearchConfigurationBL.Setup(bl => bl.GetQuickSearchConfigurationAsync())
				.Returns(() => Task.FromResult(new QuickSearchConfiguration
				{
					Sections = new[]
					{
						new QuickSearchSectionConfiguration
						{
							Name = string.Empty,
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
			quickSearchersProvider.Setup(provider => provider.GetQuickSearchersDictionaryByCurrentWebsiteConfigurationAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
				.Returns(Task.FromResult(new Dictionary<string, Task<IEnumerable<QuickSearchResultItem>>>
				{
					{ typeof(LeadsDetailsSearcher).Name, Task.FromResult<IEnumerable<QuickSearchResultItem>>(new List<QuickSearchResultItem>{new QuickSearchResultItem()}) }
				}));

			var quickSearchBL = new QuickSearchBL(quickSearchConfigurationBL.Object, quickSearchersProvider.Object);

			//Act
			var result = await quickSearchBL.GetQuickSearchResultAsync(It.IsAny<string>(), It.IsAny<CancellationToken>());

			//Assert
			Assert.IsNotEmpty(result.Sections.ToArray()[0].Results);
		}
	}
}
