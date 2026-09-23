using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// The auto-activate flag and the has-new-listings flag, per studio. The toggle is a plain flag
	/// write: the daily snapshot keeps the feed baseline for every user whether the flag is on or off,
	/// so enabling it no longer re-reads the feed.
	/// </summary>
	[TestFixture]
	public class MediaCarouselDisplayOptionTest : MediaCarouselSyncTestBase
	{
		[SetUp]
		public void Setup()
		{
			SetupMediaCarouselBL();
		}

		// ---- auto-activate ----

		[Test]
		public async Task Test_SetAutoActivate_AgentStudio_WritesTheAgentFlag()
		{
			//Act
			var result = await mediaCarouselBL.SetAgentWebsiteAutoActivateNewListingSlidesAsync(BuildUser(), true);

			//Assert
			Assert.IsTrue(result);
			agentWebsiteDAL.Verify(dal => dal.SetAutoActivateNewListingSlidesAsync(IdAppUser, true), Times.Once);
			brokerWebsiteDAL.Verify(dal => dal.SetAutoActivateNewListingSlidesAsync(It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
		}

		[Test]
		public async Task Test_SetAutoActivate_BrokerStudio_WritesTheBrokerFlag()
		{
			//Act
			var result = await mediaCarouselBL.SetBrokerWebsiteAutoActivateNewListingSlidesAsync(BuildUser(isBroker: true), false);

			//Assert
			Assert.IsTrue(result);
			brokerWebsiteDAL.Verify(dal => dal.SetAutoActivateNewListingSlidesAsync(IdAppUser, false), Times.Once);
			agentWebsiteDAL.Verify(dal => dal.SetAutoActivateNewListingSlidesAsync(It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
		}

		[Test]
		public async Task Test_SetAutoActivate_BrokerStudio_RefusesAnAgent()
		{
			//Act
			var result = await mediaCarouselBL.SetBrokerWebsiteAutoActivateNewListingSlidesAsync(BuildUser(isBroker: false), true);

			//Assert
			Assert.IsFalse(result);
			brokerWebsiteDAL.Verify(dal => dal.SetAutoActivateNewListingSlidesAsync(It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
		}

		[Test]
		public async Task Test_SetAutoActivate_WhenTheFlagFailsToWrite_ReturnsFalse()
		{
			//Arrange
			agentWebsiteDAL
				.Setup(dal => dal.SetAutoActivateNewListingSlidesAsync(It.IsAny<int>(), It.IsAny<bool>()))
				.ReturnsAsync(0);

			//Act
			var result = await mediaCarouselBL.SetAgentWebsiteAutoActivateNewListingSlidesAsync(BuildUser(), true);

			//Assert
			Assert.IsFalse(result);
		}

		[Test]
		public async Task Test_GetAutoActivate_ReadsTheStudioTheMethodNames()
		{
			//Arrange
			displayOption.AutoActivate = true;

			//Act
			var agent = await mediaCarouselBL.GetAgentWebsiteAutoActivateNewListingSlidesAsync(BuildUser());
			var broker = await mediaCarouselBL.GetBrokerWebsiteAutoActivateNewListingSlidesAsync(BuildUser(isBroker: true));

			//Assert
			Assert.IsTrue(agent);
			Assert.IsTrue(broker);
			agentWebsiteDAL.Verify(dal => dal.GetAutoActivateNewListingSlidesAsync(IdAppUser), Times.Once);
			brokerWebsiteDAL.Verify(dal => dal.GetAutoActivateNewListingSlidesAsync(IdAppUser), Times.Once);
		}

		[Test]
		public async Task Test_SetAutoActivate_Always_LeavesTheFeedListingIdsColumnAlone_AndDoesNotReadTheFeed()
		{
			//Arrange
			// The column is retired and the snapshot table keeps the baseline; enabling the flag used
			// to re-read the whole feed to seed the CSV snapshot.

			//Act
			await mediaCarouselBL.SetAgentWebsiteAutoActivateNewListingSlidesAsync(BuildUser(), true);
			await mediaCarouselBL.SetBrokerWebsiteAutoActivateNewListingSlidesAsync(BuildUser(isBroker: true), true);

			//Assert
			//Assert
#pragma warning disable CS0612 // asserting the retired member is NOT called - that is the point of the test
			agentWebsiteDAL.Verify(dal => dal.SetFeedListingIdsAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
			brokerWebsiteDAL.Verify(dal => dal.SetFeedListingIdsAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
#pragma warning restore CS0612
			listingsBL.Verify(bl => bl.GetExclusiveListingsFeedAsync(), Times.Never);
			feedSnapshotDAL.Verify(dal => dal.SaveSnapshotAsync(It.IsAny<int>(), It.IsAny<bool>(),
				It.IsAny<System.DateTime>(), It.IsAny<IEnumerable<string>>()), Times.Never);
		}

		// ---- has new listings ----

		[Test]
		public async Task Test_HasNewListingsBeenAdded_PerStudio()
		{
			//Act
			var agentSet = await mediaCarouselBL.SetAgentWebsiteHasNewListingsBeenAddedAsync(BuildUser(), true);
			var brokerSet = await mediaCarouselBL.SetBrokerWebsiteHasNewListingsBeenAddedAsync(BuildUser(isBroker: true), true);
			await mediaCarouselBL.GetAgentWebsiteHasNewListingsBeenAddedAsync(BuildUser());

			//Assert
			Assert.IsTrue(agentSet);
			Assert.IsTrue(brokerSet);
			agentWebsiteDAL.Verify(dal => dal.SetHasNewListingsBeenAddedAsync(IdAppUser, true), Times.Once);
			brokerWebsiteDAL.Verify(dal => dal.SetHasNewListingsBeenAddedAsync(IdAppUser, true), Times.Once);
			agentWebsiteDAL.Verify(dal => dal.GetHasNewListingsBeenAddedAsync(IdAppUser), Times.Once);
		}
	}
}
