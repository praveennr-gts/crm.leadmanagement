using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.ListingSearch;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.ListingSearch;
using Gabriels.CRM.DataAccessLayerContracts.ListingSearch;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Tests.ListingSearch
{
	[TestFixture]
	public class ListingSearchTemplatesBLTests
	{
		[Test]
		public async Task Test_GetListingSearchTemplatesAsync()
		{
			//Arrange
			
			var listingSearchTemplatesDAL = new Mock<IListingSearchTemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			listingSearchTemplatesDAL.Setup(dal => dal.GetListingSearchTemplateAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult<IEnumerable<ListingSearchTemplateInfo>>(new List<ListingSearchTemplateInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var listingSearchTemplatesBL = new ListingSearchTemplatesBL(listingSearchTemplatesDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await listingSearchTemplatesBL.GetListingSearchTemplatesAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
	
	}
}
