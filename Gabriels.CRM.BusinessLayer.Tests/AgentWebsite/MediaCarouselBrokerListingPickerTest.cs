using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// The Broker Listings picker and the studio screen are built by one method, so they always
	/// agree: every persisted active slide is shown, whatever the feed says.
	/// </summary>
	/// <remarks>
	/// Until 24 Sep the picker had its own builder, which dropped a persisted slide whose listing
	/// had left the brokerage feed and returned nothing at all when the feed came back empty - the
	/// same defect the screen had until 18 Sep. The slide was still live on the website, but the
	/// picker hid it, so it could not be seen as selected or taken off the carousel.
	/// </remarks>
	[TestFixture]
	public class MediaCarouselBrokerListingPickerTest : MediaCarouselSyncTestBase
	{
		[SetUp]
		public void Setup()
		{
			SetupMediaCarouselBL();
			displayOption.ListingSource = ListingSource.BrokerListings;
			GivenUserFeed();
			GivenBrokerageFeed();
		}

		[Test]
		public async Task Picker_PersistedSlideWhoseListingLeftTheFeed_IsShownActiveWithItsRealId()
		{
			//Arrange
			var picked = GivenListingSlide("GONE", SlideOrigin.BrokerSelected, orderNo: 1);
			GivenBrokerageFeed(BuildListing("B1"));

			//Act
			var slides = (await mediaCarouselBL.GetBrokerListingSlidesAsync(IdAppUser, WebsiteStudio.AgentWebsite)).ToList();

			//Assert
			var gone = slides.Single(slide => slide.IdListing == "GONE");
			Assert.That(gone.IdSlide, Is.EqualTo(picked), "the persisted row, with its real id");
			Assert.That(gone.Active, Is.EqualTo("Y").IgnoreCase, "still live on the website until the sync removes it");

			var candidate = slides.Single(slide => slide.IdListing == "B1");
			Assert.That(candidate.Active, Is.EqualTo("N").IgnoreCase);
			Assert.That(candidate.IsSynthetic(), Is.True, "a feed candidate carries a synthetic id");
		}

		[Test]
		public async Task Picker_WhenTheFeedIsEmpty_ShowsThePersistedActiveSlides()
		{
			//Arrange
			// An empty brokerage feed - an Elasticsearch hiccup, or the enableOnlyBrokerListings flag.
			var picked = GivenListingSlide("P1", SlideOrigin.BrokerSelected, orderNo: 1);
			GivenBrokerageFeed();

			//Act
			var slides = (await mediaCarouselBL.GetBrokerListingSlidesAsync(IdAppUser, WebsiteStudio.AgentWebsite)).ToList();

			//Assert
			Assert.That(slides.Select(slide => slide.IdSlide), Is.EqualTo(new[] { picked }),
				"an empty feed must not hide what is live");
		}

		[Test]
		public async Task Picker_AndScreen_ReturnTheSameListingSlides()
		{
			//Arrange
			// An agent on Broker Listings: the screen reads the brokerage feed too, so the two lists
			// must be identical - same listings, same active flags.
			GivenListingSlide("ON-CAROUSEL", SlideOrigin.BrokerSelected, orderNo: 1);
			GivenListingSlide("LEFT-THE-FEED", SlideOrigin.BrokerSelected, orderNo: 2);
			GivenBrokerageFeed(BuildListing("ON-CAROUSEL"), BuildListing("CANDIDATE"));

			//Act
			var picker = (await mediaCarouselBL.GetBrokerListingSlidesAsync(IdAppUser, WebsiteStudio.AgentWebsite)).ToList();
			var screen = (await mediaCarouselBL.GetAgentWebsiteSlidesAsync(BuildUser(), SlideType.listing.ToString())).ToList();

			//Assert
			Assert.That(picker.Select(slide => slide.IdListing + ":" + slide.Active.ToUpperInvariant()),
				Is.EquivalentTo(screen.Select(slide => slide.IdListing + ":" + slide.Active.ToUpperInvariant())));
			Assert.That(picker.Select(slide => slide.IdListing),
				Is.EquivalentTo(new[] { "ON-CAROUSEL", "LEFT-THE-FEED", "CANDIDATE" }));
		}

		[Test]
		public async Task Picker_BulkActivation_DoesNotDuplicateAPersistedSlideWhoseListingLeftTheFeed()
		{
			//Arrange
			// The persisted slide now appears in the list the activation reads; it must still be
			// recognised as already on the carousel.
			GivenListingSlide("LEFT-THE-FEED", SlideOrigin.BrokerSelected, orderNo: 1);
			GivenBrokerageFeed(BuildListing("B1"));

			//Act
			var result = await mediaCarouselBL.ActivateBrokerListingSlideAsync(IdAppUser, null, null, WebsiteStudio.AgentWebsite);

			//Assert
			Assert.That(result, Is.True);
			Assert.That(slidesInDb.Count(slide => slide.IdListing == "LEFT-THE-FEED"), Is.EqualTo(1), "not duplicated");
			Assert.That(SlideFor("B1").Active, Is.EqualTo("Y"), "the candidate was created active");
		}

		[Test]
		public async Task Picker_SingleActivationOfAPersistedSlide_IsAlreadyDone()
		{
			//Arrange
			var picked = GivenListingSlide("LEFT-THE-FEED", SlideOrigin.BrokerSelected, orderNo: 1);
			GivenBrokerageFeed(BuildListing("B1"));

			//Act
			var result = await mediaCarouselBL.ActivateBrokerListingSlideAsync(IdAppUser, picked, null, WebsiteStudio.AgentWebsite);

			//Assert
			Assert.That(result, Is.True, "already active - a success, not a change");
			Assert.That(slidesInDb.Count, Is.EqualTo(1), "nothing created");
		}
	}
}
