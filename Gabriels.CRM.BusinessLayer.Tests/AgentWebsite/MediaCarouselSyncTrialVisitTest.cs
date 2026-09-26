using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// The nightly sync never reads slides through GetSlidesAsync - the read whose broker-studio
	/// procedure marks the brokerage's trial period as visited. Every sync read goes through
	/// GetSlidesReadOnlyAsync; the website's reads are unchanged.
	/// </summary>
	/// <remarks>
	/// Until script 22 the sync's own reads set BrokerWebsite_TrialPeriod.IsBrokerWebsiteVisited,
	/// so its first run would have marked every brokerage it processed as visited. One test per
	/// sync path that reads slides: cleanup (with the partial-delete re-read), auto-activation
	/// (with the read-back and mutual exclusivity) and the brokerage fallback.
	/// </remarks>
	[TestFixture]
	public class MediaCarouselSyncTrialVisitTest : MediaCarouselSyncTestBase
	{
		[SetUp]
		public void Setup()
		{
			SetupMediaCarouselBL();
		}

		[TestCase(false, TestName = "Sync_Cleanup_Broker_NeverUsesTheReadThatMarksTheTrialVisited")]
		[TestCase(true, TestName = "Sync_Cleanup_Agent_NeverUsesTheReadThatMarksTheTrialVisited")]
		public async Task Sync_Cleanup_NeverUsesTheReadThatMarksTheTrialVisited(bool isAgent)
		{
			//Arrange
			var gone = GivenListingSlide("GONE-1", orderNo: 1);
			GivenListingSlide("GONE-2", orderNo: 2);
			GivenFeed(BuildListing("OTHER"));
			GivenSnapshot("GONE-1", "GONE-2", "OTHER");

			// The procedure reports one row fewer than asked - a slide removed from the website a
			// moment earlier - so the sync re-reads the carousel to learn which went.
			DeleteOnlyTheFirstRequestedSlide(isAgent);

			var context = BuildContext(isAgent, activeSlidesCount: 2, listingSlidesCount: 2);

			//Act
			var outcome = await mediaCarouselBL.SyncListingSlidesAsync(context);

			//Assert
			Assert.That(outcome.RemovedSlideIds, Is.EqualTo(new[] { gone }),
				"the re-read ran: only the confirmed deletion is recorded");
			AssertTheSyncNeverMarkedTheTrialVisited(isAgent);
		}

		[TestCase(false, TestName = "Sync_AutoActivation_Broker_NeverUsesTheReadThatMarksTheTrialVisited")]
		[TestCase(true, TestName = "Sync_AutoActivation_Agent_NeverUsesTheReadThatMarksTheTrialVisited")]
		public async Task Sync_AutoActivation_NeverUsesTheReadThatMarksTheTrialVisited(bool isAgent)
		{
			//Arrange
			GivenListingSlide("KEEP", orderNo: 1);
			GivenFeed(BuildListing("KEEP"), BuildListing("NEW-1"));
			GivenSnapshot("KEEP");

			var context = BuildContext(isAgent, autoActivateEnabled: true, activeSlidesCount: 1,
				listingSlidesCount: 1);

			//Act
			var outcome = await mediaCarouselBL.SyncListingSlidesAsync(context);

			//Assert
			// A created slide means the read-back ran, and mutual exclusivity read the carousel too.
			Assert.That(outcome.AutoActivatedSlideIds.Count, Is.EqualTo(1), "the new listing was activated");
			AssertTheSyncNeverMarkedTheTrialVisited(isAgent);
		}

		[TestCase(false, TestName = "Sync_Fallback_Broker_NeverUsesTheReadThatMarksTheTrialVisited")]
		[TestCase(true, TestName = "Sync_Fallback_Agent_NeverUsesTheReadThatMarksTheTrialVisited")]
		public async Task Sync_Fallback_NeverUsesTheReadThatMarksTheTrialVisited(bool isAgent)
		{
			//Arrange
			GivenFeed();
			GivenSnapshot();
			GivenFallbackListings(BuildListing("B1"), BuildListing("B2"));

			var context = BuildContext(isAgent, activeSlidesCount: 0, listingSlidesCount: 0);

			//Act
			var outcome = await mediaCarouselBL.SyncListingSlidesAsync(context);

			//Assert
			Assert.That(outcome.FallbackSlideIds.Count, Is.EqualTo(2), "the fallback created the slides");
			AssertTheSyncNeverMarkedTheTrialVisited(isAgent);
		}

		[Test]
		public async Task BrokerWebsiteScreen_StillUsesTheReadThatMarksTheTrialVisited()
		{
			//Arrange
			// The website's behaviour is unchanged by script 22: a broker opening the carousel
			// screen reads through GetSlidesAsync, which marks the trial as visited.
			GivenListingSlide("L1", orderNo: 1);
			GivenOtherSlide(CustomType, orderNo: 2);
			GivenUserFeed(BuildListing("L1"));
			GivenBrokerageFeed(BuildListing("L1"));

			//Act
			var slides = (await mediaCarouselBL.GetBrokerWebsiteSlidesAsync(BuildUser(isBroker: true))).ToList();

			//Assert
			Assert.That(slides, Is.Not.Empty);
			brokerWebsiteDAL.Verify(dal => dal.GetSlidesAsync(IdAppUser, It.IsAny<string>()), Times.AtLeastOnce(),
				"the website's read still marks the trial as visited");
			brokerWebsiteDAL.Verify(dal => dal.GetSlidesReadOnlyAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never(),
				"the read-only variant belongs to the sync");
		}

		// ---- helpers ------------------------------------------------------------------------

		/// <summary>
		/// No sync read may go through GetSlidesAsync, in either studio, and the reads that did
		/// happen went through GetSlidesReadOnlyAsync - so the first check is not passing merely
		/// because nothing was read.
		/// </summary>
		/// <param name="isAgent">Whether the synced carousel is an agent's, in the agent studio.</param>
		private void AssertTheSyncNeverMarkedTheTrialVisited(bool isAgent)
		{
			agentWebsiteDAL.Verify(dal => dal.GetSlidesAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never(),
				"agent studio: the sync must not use the ordinary read");
			brokerWebsiteDAL.Verify(dal => dal.GetSlidesAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never(),
				"broker studio: the ordinary read marks the brokerage's trial as visited");

			if (isAgent)
			{
				agentWebsiteDAL.Verify(dal => dal.GetSlidesReadOnlyAsync(IdAppUser, It.IsAny<string>()), Times.AtLeastOnce());
			}
			else
			{
				brokerWebsiteDAL.Verify(dal => dal.GetSlidesReadOnlyAsync(IdAppUser, It.IsAny<string>()), Times.AtLeastOnce());
			}
		}

		/// <summary>
		/// Makes the studio's bulk delete remove only the first slide it is asked for and report
		/// one, as the procedure does when another slide has already gone.
		/// </summary>
		/// <param name="isAgent">Which studio's DAL to change.</param>
		private void DeleteOnlyTheFirstRequestedSlide(bool isAgent)
		{
			int DeleteFirst(IEnumerable<int> idSlides)
			{
				var first = idSlides.First();
				return slidesInDb.RemoveAll(slide => slide.IdSlide == first);
			}

			if (isAgent)
			{
				agentWebsiteDAL
					.Setup(dal => dal.DeleteSlidesAsync(It.IsAny<int>(), It.IsAny<IEnumerable<int>>()))
					.ReturnsAsync((int idAppUser, IEnumerable<int> idSlides) => DeleteFirst(idSlides));
			}
			else
			{
				brokerWebsiteDAL
					.Setup(dal => dal.DeleteSlidesAsync(It.IsAny<int>(), It.IsAny<IEnumerable<int>>()))
					.ReturnsAsync((int idAppUser, IEnumerable<int> idSlides) => DeleteFirst(idSlides));
			}
		}
	}
}
