using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.PropertyMarketingPackage;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.PropertyMarketingPackage;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.PropertyMarketingPackage
{
	[TestFixture]
	public class PropertyMarketingPackageBLTest
	{
		[Test]
		public async Task Test_CheckIfListingHasAcceptedPackageRequest()
		{
			//Arrange
			var propertyMarketingPackageDAL = new Mock<IPropertyMarketingPackageDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			propertyMarketingPackageDAL.Setup(dal => dal.CheckIfListingHasAcceptedPackageRequest(It.IsAny<string>(), It.IsAny<int>())).Returns(Task.FromResult(true));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser
			{
				CurrentContext = new Context()
			});

			var propertyMarketingPackageBL = new PropertyMarketingPackageBL(propertyMarketingPackageDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await propertyMarketingPackageBL.CheckIfListingHasAcceptedPackageRequest(It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}
	}
}
