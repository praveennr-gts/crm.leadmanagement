using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// AutoActivateNewListingSlidesAsync, which used to maintain the FeedListingIds column
	/// alongside the flag.
	/// </summary>
	/// <remarks>
	/// The daily snapshot keeps that baseline now, for every user whether the flag is on or off, so
	/// the toggle is just a flag write - and no longer costs an Elasticsearch query.
	/// </remarks>
	[TestFixture]
	public class MediaCarouselDisplayOptionTest : MediaCarouselSyncTestBase
	{
		[SetUp]
		public void Setup()
		{
			SetupMediaCarouselBL();

			mediaCarouselDAL
				.Setup(dal => dal.SetAutoActivateNewListingSlidesAsync(It.IsAny<int>(), It.IsAny<bool>()))
				.ReturnsAsync(1);
		}

		[Test]
		public async Task Test_AutoActivateNewListingSlidesAsync_WhenEnabling_WritesTheFlag()
		{
			//Arrange

			//Act
			var result = await mediaCarouselBL.AutoActivateNewListingSlidesAsync(IdAppUser, true);

			//Assert
			Assert.IsTrue(result);
			mediaCarouselDAL.Verify(dal => dal.SetAutoActivateNewListingSlidesAsync(IdAppUser, true), Times.Once);
		}

		[Test]
		public async Task Test_AutoActivateNewListingSlidesAsync_WhenDisabling_WritesTheFlag()
		{
			//Arrange

			//Act
			var result = await mediaCarouselBL.AutoActivateNewListingSlidesAsync(IdAppUser, false);

			//Assert
			Assert.IsTrue(result);
			mediaCarouselDAL.Verify(dal => dal.SetAutoActivateNewListingSlidesAsync(IdAppUser, false), Times.Once);
		}

		[Test]
		public async Task Test_AutoActivateNewListingSlidesAsync_WhenTheFlagFailsToWrite_ReturnsFalse()
		{
			//Arrange
			mediaCarouselDAL
				.Setup(dal => dal.SetAutoActivateNewListingSlidesAsync(It.IsAny<int>(), It.IsAny<bool>()))
				.ReturnsAsync(0);

			//Act
			var result = await mediaCarouselBL.AutoActivateNewListingSlidesAsync(IdAppUser, true);

			//Assert
			Assert.IsFalse(result);
		}

		[Test]
		public async Task Test_AutoActivateNewListingSlidesAsync_Always_DoesNotQueryTheFeed()
		{
			//Arrange
			// Enabling the flag used to re-read the whole feed to seed the CSV snapshot.

			//Act
			await mediaCarouselBL.AutoActivateNewListingSlidesAsync(IdAppUser, true);

			//Assert
			listingsBL.Verify(bl => bl.GetExclusiveListingsFeedAsync(), Times.Never);
			feedSnapshotDAL.Verify(dal => dal.SaveSnapshotAsync(It.IsAny<int>(), It.IsAny<bool>(),
				It.IsAny<System.DateTime>(), It.IsAny<IEnumerable<string>>()), Times.Never);
		}
	}
}
