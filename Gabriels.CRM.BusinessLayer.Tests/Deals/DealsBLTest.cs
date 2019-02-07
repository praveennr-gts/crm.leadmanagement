using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Deals;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Deals;
using Gabriels.CRM.DataAccessLayerContracts.Deals;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Deals
{
	[TestFixture]
	public class DealsBLTest
	{
		[Test]
		public async Task Test_GetDealTypesAsync()
		{
			//Arrange
			var dealsDAL = new Mock<IDealsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			dealsDAL.Setup(dal => dal.GetDealTypesAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Empty<DealTypeInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  Website = new Website { IdWebsite = 0 }
			  });

			var dealsBL = new DealsBL(dealsDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await dealsBL.GetDealTypesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetDealStatusesAsync()
		{
			//Arrange
			var dealsDAL = new Mock<IDealsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			dealsDAL.Setup(dal => dal.GetDealStatusesTypesAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Empty<DealStatusInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  Website = new Website { IdWebsite = 0 }
			  });

			var dealsBL = new DealsBL(dealsDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await dealsBL.GetDealStatusesTypesAsync();

			//Assert
			Assert.IsNotNull(result);
		}
	}
}