using Gabriels.CRM.BusinessLayer.Listings.Instructions;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Moq;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Listings
{
	[TestFixture]
	public class ListingInstructionsBLTest
	{
		[Test]
		public async Task Test_UpdateInstructionsAsync()
		{
			var listingsInstructionsDAL = new Mock<IListingsInstructionsDAL>();
			
			//Arrange
			listingsInstructionsDAL.Setup(dal => dal.UpdateInstructionsAsync(It.IsAny<string>(), It.IsAny<char>(), It.IsAny<char>(),
				It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(Task.FromResult(1));

			//Act
			var listingInstructionsBL = new ListingInstructionsBL(listingsInstructionsDAL.Object);
			var result = await listingInstructionsBL.UpdateInstructionsAsync(It.IsAny<string>(), It.IsAny<char>(),
				It.IsAny<char>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetInstructionsAsync()
		{
			var listingsInstructionsDAL = new Mock<IListingsInstructionsDAL>();

			//Arrange
			listingsInstructionsDAL.Setup(dal => dal.GetInstructionsAsync(It.IsAny<string>()))
				.Returns(Task.FromResult(new ListingInstructionsInfo()));

			//Act
			var listingInstructionsBL = new ListingInstructionsBL(listingsInstructionsDAL.Object);
			var result = await listingInstructionsBL.GetInstructionsAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

	}
}
