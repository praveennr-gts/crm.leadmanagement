using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Moq;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// The carousel's ListingSource decides which feed the screen and the activation candidates
	/// come from. A BrokerListings carousel shows brokerage listings; slides actually on the carousel
	/// are shown whatever the feed says.
	/// </summary>
	/// <remarks>
	/// The defect this pins down: a brokerage listing picked through the picker was active in the
	/// database and missing from getAgentWebsiteSlides, because the screen read the agent's own feed
	/// and then dropped every persisted slide not found in it.
	/// </remarks>
	[TestFixture]
	public class MediaCarouselListingSourceTest : MediaCarouselSyncTestBase
	{
		[SetUp]
		public void Setup()
		{
			SetupMediaCarouselBL();
			GivenUserFeed();
			GivenBrokerageFeed();
		}

		[Test]
		public async Task BrokerListingsCarousel_ShowsThePickedBrokerageSlide_ActiveWithItsRealId()
		{
			//Arrange
			displayOption.ListingSource = ListingSource.BrokerListings;
			var picked = GivenListingSlide("BROKERAGE-1", slideOrigin: SlideOrigin.BrokerSelected, orderNo: 1);
			GivenUserFeed(BuildListing("MINE-1"));                 // the agent's own feed - irrelevant here
			GivenBrokerageFeed(BuildListing("BROKERAGE-2"));       // the picked listing is not even in it

			//Act
			var slides = (await mediaCarouselBL.GetAgentWebsiteSlidesAsync(BuildUser())).ToList();

			//Assert
			var shown = slides.Single(slide => slide.IdListing == "BROKERAGE-1");
			Assert.That(shown.IdSlide, Is.EqualTo(picked), "the persisted slide, with its real id");
			Assert.That(shown.Active, Is.EqualTo("Y").IgnoreCase);
		}

		[Test]
		public async Task BrokerListingsCarousel_TakesItsCandidatesFromTheBrokerageFeed()
		{
			//Arrange
			displayOption.ListingSource = ListingSource.BrokerListings;
			GivenUserFeed(BuildListing("MINE-1"));
			GivenBrokerageFeed(BuildListing("BROKERAGE-1"), BuildListing("BROKERAGE-2"));

			//Act
			var slides = (await mediaCarouselBL.GetAgentWebsiteSlidesAsync(BuildUser(), SlideType.listing.ToString())).ToList();

			//Assert
			Assert.That(slides.Select(slide => slide.IdListing), Is.EquivalentTo(new[] { "BROKERAGE-1", "BROKERAGE-2" }));
			Assert.That(slides.All(slide => slide.Active == "N"), Is.True, "candidates, not on the carousel yet");
			listingsBL.Verify(bl => bl.GetExclusiveListingsFeedAsync(), Times.Never, "the agent's own feed is not consulted");
		}

		[Test]
		public async Task AgentListingsCarousel_TakesItsCandidatesFromTheAgentsOwnFeed()
		{
			//Arrange
			displayOption.ListingSource = ListingSource.AgentListings;
			GivenUserFeed(BuildListing("MINE-1"));
			GivenBrokerageFeed(BuildListing("BROKERAGE-1"));

			//Act
			var slides = (await mediaCarouselBL.GetAgentWebsiteSlidesAsync(BuildUser(), SlideType.listing.ToString())).ToList();

			//Assert
			Assert.That(slides.Select(slide => slide.IdListing), Is.EquivalentTo(new[] { "MINE-1" }));
			listingsBL.Verify(bl => bl.GetBrokerListingsFeedAsync(), Times.Never);
		}

		[Test]
		public async Task ActivatingABrokerageCandidate_ThroughTheAgentStudio_Works()
		{
			//Arrange
			displayOption.ListingSource = ListingSource.BrokerListings;
			GivenBrokerageFeed(BuildListing("BROKERAGE-1"));
			var syntheticId = (await mediaCarouselBL.GetAgentWebsiteSlidesAsync(BuildUser(), SlideType.listing.ToString()))
				.Single().IdSlide;

			//Act
			var result = await mediaCarouselBL.ActivateAgentWebsiteSlidesAsync(BuildUser(), syntheticId, null, false, false, false, true);

			//Assert
			Assert.That(result, Is.True);
			var created = SlideFor("BROKERAGE-1");
			Assert.That(created.Active, Is.EqualTo("Y"));
			Assert.That(created.SlideOrigin, Is.EqualTo(SlideOrigin.BrokerSelected), "brokerage source -> broker pick");
		}

		[Test]
		public async Task ASlideWhoseListingLeftTheFeed_StaysOnTheScreen_UntilTheSyncRemovesIt()
		{
			//Arrange
			displayOption.ListingSource = ListingSource.AgentListings;
			var stale = GivenListingSlide("GONE", orderNo: 1);
			GivenUserFeed(BuildListing("MINE-1"));

			//Act
			var slides = (await mediaCarouselBL.GetAgentWebsiteSlidesAsync(BuildUser(), SlideType.listing.ToString())).ToList();

			//Assert
			Assert.That(slides.Single(slide => slide.IdListing == "GONE").IdSlide, Is.EqualTo(stale),
				"it is live on the website; the screen must not pretend otherwise");
		}

		[Test]
		public async Task FeedCheck_DoesNothing_ForABrokerListingsCarousel()
		{
			//Arrange
			displayOption.AutoActivate = true;
			displayOption.ListingSource = ListingSource.BrokerListings;
			GivenUserFeed(BuildListing("NEW"));
			GivenSnapshot("SEEN");

			//Act
			var result = await mediaCarouselBL.CheckAgentWebsiteNewFeedListingsAsync(BuildUser());

			//Assert
			Assert.That(result, Is.True, "completed - a curated carousel has nothing to auto-activate");
			Assert.That(slidesInDb, Is.Empty);
			listingsBL.Verify(bl => bl.GetExclusiveListingsFeedAsync(), Times.Never);
		}
	}
}
