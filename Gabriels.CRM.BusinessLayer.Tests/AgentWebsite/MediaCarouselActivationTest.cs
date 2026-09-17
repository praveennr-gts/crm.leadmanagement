using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// Activation, deactivation and reorder under the OrderNo model, through the agent website
	/// studio's public methods: the database holds active listing slides only; only active slides
	/// carry an OrderNo, contiguous 1..N; inactive slides carry 0.
	/// </summary>
	[TestFixture]
	public class MediaCarouselActivationTest : MediaCarouselSyncTestBase
	{
		// ---- activation ----

		[Test]
		public async Task ActivatingAFeedListing_CreatesTheRowActive_AtTheEnd()
		{
			GivenOtherSlide(orderNo: 1);
			GivenOtherSlide(orderNo: 2);
			GivenUserFeed(BuildListing("L1"));
			var syntheticId = (await mediaCarouselBL.GetAgentWebsiteSlidesAsync(BuildUser(), SlideType.listing.ToString()))
				.Single(slide => slide.IdListing == "L1").IdSlide;

			var result = await mediaCarouselBL.ActivateAgentWebsiteSlidesAsync(BuildUser(), syntheticId, null, false, false, false, true);

			Assert.That(result, Is.True);
			var created = slidesInDb.Single(slide => slide.IdListing == "L1");
			Assert.That(created.IdSlide, Is.GreaterThan(0), "a real row now");
			Assert.That(created.Active, Is.EqualTo(SlideActiveFlag.Active));
			Assert.That(created.OrderNo, Is.EqualTo(3), "appended after the two active slides");
			Assert.That(created.SlideOrigin, Is.EqualTo(SlideOrigin.AgentSelected), "AgentListings source -> agent's own pick");
		}

		[Test]
		public async Task ActivatingAnInactiveCustomSlide_GivesItThePositionAfterTheLastActiveOne()
		{
			GivenOtherSlide(orderNo: 1);
			GivenOtherSlide(orderNo: 2);
			var inactive = GivenOtherSlide(active: false, orderNo: 0);

			var result = await mediaCarouselBL.ActivateAgentWebsiteSlidesAsync(BuildUser(), inactive, null, false, false, false, true);

			Assert.That(result, Is.True);
			var slide = slidesInDb.Single(s => s.IdSlide == inactive);
			Assert.That(slide.Active, Is.EqualTo(SlideActiveFlag.Active));
			Assert.That(slide.OrderNo, Is.EqualTo(3));
		}

		[Test]
		public async Task ActivatingAllListings_CreatesOnlyTheOnesNotYetOnTheCarousel_AsOneContiguousBlock()
		{
			GivenOtherSlide(orderNo: 1);
			GivenListingSlide("L1", orderNo: 2);
			GivenUserFeed(BuildListing("L1"), BuildListing("L2"), BuildListing("L3"), BuildListing("L4", withImage: false));

			var result = await mediaCarouselBL.ActivateAgentWebsiteSlidesAsync(BuildUser(), null, null, true, false, false, true);

			Assert.That(result, Is.True);
			Assert.That(slidesInDb.Count(slide => slide.IdListing == "L1"), Is.EqualTo(1), "not duplicated");
			Assert.That(slidesInDb.Any(slide => slide.IdListing == "L4"), Is.False, "imageless listings are left out of a bulk activation");
			Assert.That(ActiveSlidesInOrder().Select(slide => slide.OrderNo), Is.EqualTo(new[] { 1, 2, 3, 4 }));
			Assert.That(ActiveSlidesInOrder().Skip(2).Select(slide => slide.IdListing), Is.EquivalentTo(new[] { "L2", "L3" }));
		}

		[Test]
		public async Task ActivatingASlideThatIsAlreadyActive_ChangesNothing_AndSucceeds()
		{
			var idSlide = GivenListingSlide("L1", orderNo: 1);
			GivenUserFeed(BuildListing("L1"));

			var result = await mediaCarouselBL.ActivateAgentWebsiteSlidesAsync(BuildUser(), idSlide, null, false, false, false, true);

			Assert.That(result, Is.True);
			Assert.That(slidesInDb.Single().OrderNo, Is.EqualTo(1));
		}

		[Test]
		public async Task ActivatingAnUnknownSyntheticId_Fails()
		{
			GivenUserFeed(BuildListing("L1"));

			var result = await mediaCarouselBL.ActivateAgentWebsiteSlidesAsync(BuildUser(), 999999, null, false, false, false, true);

			Assert.That(result, Is.False);
			Assert.That(slidesInDb, Is.Empty);
		}

		[Test]
		public async Task ActivatingWithRandomOrder_InsertsSomewhere_AndKeepsTheCarouselContiguous()
		{
			displayOption.UseMediaInRandomOrder = true;
			var first = GivenOtherSlide(orderNo: 1);
			var second = GivenOtherSlide(orderNo: 2);
			var third = GivenOtherSlide(orderNo: 3);
			GivenUserFeed(BuildListing("L1"));
			var syntheticId = (await mediaCarouselBL.GetAgentWebsiteSlidesAsync(BuildUser(), SlideType.listing.ToString()))
				.Single().IdSlide;

			await mediaCarouselBL.ActivateAgentWebsiteSlidesAsync(BuildUser(), syntheticId, null, false, false, false, true);

			var ordered = ActiveSlidesInOrder();
			Assert.That(ordered.Select(slide => slide.OrderNo), Is.EqualTo(new[] { 1, 2, 3, 4 }));
			// The three existing slides keep their relative order whatever position the new one took.
			var existingOrder = ordered.Where(slide => slide.IdListing == null).Select(slide => slide.IdSlide).ToList();
			Assert.That(existingOrder, Is.EqualTo(new[] { first, second, third }));
		}

		// ---- deactivation ----

		[Test]
		public async Task DeactivatingAListingSlide_DeletesTheRow_AndClosesTheGap()
		{
			GivenOtherSlide(orderNo: 1);
			var listing = GivenListingSlide("L1", orderNo: 2);
			var last = GivenOtherSlide(orderNo: 3);
			GivenUserFeed(BuildListing("L1"));

			var result = await mediaCarouselBL.ActivateAgentWebsiteSlidesAsync(BuildUser(), listing, null, false, false, false, false);

			Assert.That(result, Is.True);
			Assert.That(slidesInDb.Any(slide => slide.IdSlide == listing), Is.False, "a persisted listing slide is always active - deactivating deletes it");
			Assert.That(slidesInDb.Single(slide => slide.IdSlide == last).OrderNo, Is.EqualTo(2), "the gap closed");
		}

		[Test]
		public async Task DeactivatingACustomSlide_ZeroesItsOrderNo_AndClosesTheGap()
		{
			GivenOtherSlide(orderNo: 1);
			var middle = GivenOtherSlide(orderNo: 2);
			var last = GivenOtherSlide(orderNo: 3);

			var result = await mediaCarouselBL.ActivateAgentWebsiteSlidesAsync(BuildUser(), middle, null, false, false, false, false);

			Assert.That(result, Is.True);
			var deactivated = slidesInDb.Single(slide => slide.IdSlide == middle);
			Assert.That(deactivated.Active, Is.EqualTo(SlideActiveFlag.Inactive));
			Assert.That(deactivated.OrderNo, Is.EqualTo(0), "an inactive slide has no position");
			Assert.That(slidesInDb.Single(slide => slide.IdSlide == last).OrderNo, Is.EqualTo(2));
		}

		[Test]
		public async Task DeactivatingASyntheticId_IsANoOp_AndSucceeds()
		{
			GivenUserFeed(BuildListing("L1"));

			var result = await mediaCarouselBL.ActivateAgentWebsiteSlidesAsync(BuildUser(), 151679775, null, false, false, false, false);

			Assert.That(result, Is.True);
			Assert.That(slidesInDb, Is.Empty);
		}

		[Test]
		public async Task DeactivatingAllListings_DeletesEveryListingRow_AndLeavesOtherTypesAlone()
		{
			var custom = GivenOtherSlide(orderNo: 1);
			GivenListingSlide("L1", orderNo: 2);
			GivenListingSlide("L2", orderNo: 3);
			var neighborhood = GivenOtherSlide(type: NeighborhoodType, orderNo: 4);

			var result = await mediaCarouselBL.ActivateAgentWebsiteSlidesAsync(BuildUser(), null, null, true, false, false, false);

			Assert.That(result, Is.True);
			Assert.That(slidesInDb.Select(slide => slide.IdSlide), Is.EquivalentTo(new[] { custom, neighborhood }));
			Assert.That(ActiveSlidesInOrder().Select(slide => slide.OrderNo), Is.EqualTo(new[] { 1, 2 }));
		}

		// ---- reorder ----

		[Test]
		public async Task Reorder_MovesAmongActiveSlidesOnly_AndIgnoresInactiveOnes()
		{
			var a = GivenOtherSlide(orderNo: 1);
			var b = GivenListingSlide("L1", orderNo: 2);
			var c = GivenOtherSlide(orderNo: 3);
			GivenOtherSlide(active: false, orderNo: 0);

			var result = await mediaCarouselBL.ReorderAgentWebsiteSlidesAsync(BuildUser(), b, 3);

			Assert.That(result, Is.True);
			Assert.That(ActiveSlidesInOrder().Select(slide => slide.IdSlide), Is.EqualTo(new[] { a, c, b }));
			Assert.That(slidesInDb.Single(slide => slide.Active == SlideActiveFlag.Inactive).OrderNo, Is.EqualTo(0), "untouched");
		}

		[Test]
		public async Task Reorder_ToTheCurrentPosition_IsANoOpThatSucceeds()
		{
			GivenOtherSlide(orderNo: 1);
			var b = GivenOtherSlide(orderNo: 2);

			Assert.That(await mediaCarouselBL.ReorderAgentWebsiteSlidesAsync(BuildUser(), b, 2), Is.True);
			Assert.That(ActiveSlidesInOrder().Select(slide => slide.OrderNo), Is.EqualTo(new[] { 1, 2 }));
		}

		[Test]
		public async Task Reorder_OfAnInactiveSlide_OrBeyondTheActiveCount_Fails()
		{
			GivenOtherSlide(orderNo: 1);
			var active = GivenOtherSlide(orderNo: 2);
			var inactive = GivenOtherSlide(active: false, orderNo: 0);

			Assert.That(await mediaCarouselBL.ReorderAgentWebsiteSlidesAsync(BuildUser(), inactive, 1), Is.False);
			Assert.That(await mediaCarouselBL.ReorderAgentWebsiteSlidesAsync(BuildUser(), active, 3), Is.False, "only two active slides");
		}

		// ---- the agent screen under the feed model ----

		[Test]
		public async Task AgentWebsiteSlides_ShowActiveRowsAndFeedCandidates_NeverInactiveListingRows()
		{
			GivenOtherSlide(orderNo: 1);
			GivenListingSlide("L1", orderNo: 2);
			GivenUserFeed(BuildListing("L1"), BuildListing("L2"));

			var slides = (await mediaCarouselBL.GetAgentWebsiteSlidesAsync(BuildUser())).ToList();

			var l1 = slides.Single(slide => slide.IdListing == "L1");
			var l2 = slides.Single(slide => slide.IdListing == "L2");
			Assert.That(l1.Active, Is.EqualTo(SlideActiveFlag.Active).IgnoreCase);
			Assert.That(l1.IdSlide, Is.GreaterThan(0), "the persisted one carries its real id");
			Assert.That(l2.Active, Is.EqualTo(SlideActiveFlag.Inactive).IgnoreCase, "a feed candidate");
			Assert.That(l2.IdSlide, Is.Not.EqualTo(0), "with a synthetic id the activation call can name");
		}

		[Test]
		public async Task AnAgentIsRefusedOnTheBrokerWebsiteStudio()
		{
			GivenOtherSlide(orderNo: 1);

			var refused = await mediaCarouselBL.ActivateBrokerWebsiteSlidesAsync(BuildUser(isBroker: false), null, true, false, false, false, false);

			Assert.That(refused, Is.False, "an agent has no broker website");
			Assert.That(slidesInDb.Single().Active, Is.EqualTo(SlideActiveFlag.Active), "nothing was touched");
		}
	}
}
