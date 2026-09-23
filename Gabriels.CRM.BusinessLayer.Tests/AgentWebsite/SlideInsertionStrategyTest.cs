using Gabriels.CRM.BusinessLayer.AgentWebsite.Insertion;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// The OrderNo model as the strategies enforce it: active slides contiguous 1..N, new slides
	/// appended or inserted at random with later slides shifted by one, existing order preserved.
	/// </summary>
	[TestFixture]
	public class SlideInsertionStrategyTest
	{
		private static Slide Active(int idSlide, int orderNo)
			=> new Slide { IdSlide = idSlide, OrderNo = orderNo, Active = SlideActiveFlag.Active, Type = "custom" };

		private static Slide New(string idListing)
			=> new Slide { IdSlide = 0, IdListing = idListing, Active = SlideActiveFlag.Active, Type = "listing" };

		// ---- append ----

		[Test]
		public void Append_PlacesNewSlidesAfterTheLastActiveOne_InOrder()
		{
			var active = new List<Slide> { Active(1, 1), Active(2, 2), Active(3, 3) };
			var added = new List<Slide> { New("a"), New("b") };

			var shifted = new AppendToEndInsertionStrategy().AssignOrderNo(active, added);

			Assert.That(added.Select(slide => slide.OrderNo), Is.EqualTo(new[] { 4, 5 }));
			Assert.That(shifted, Is.Empty, "nothing existing moves on append");
		}

		[Test]
		public void Append_OnEmptyCarousel_StartsAtOne()
		{
			var added = new List<Slide> { New("a") };

			new AppendToEndInsertionStrategy().AssignOrderNo(new List<Slide>(), added);

			Assert.That(added.Single().OrderNo, Is.EqualTo(1));
		}

		[Test]
		public void Append_HealsGapsInTheExistingSequence_AndReportsWhatItChanged()
		{
			var active = new List<Slide> { Active(1, 1), Active(2, 3), Active(3, 7) };

			var shifted = new AppendToEndInsertionStrategy().AssignOrderNo(active, new List<Slide> { New("a") });

			Assert.That(active.Select(slide => slide.OrderNo), Is.EqualTo(new[] { 1, 2, 3 }));
			Assert.That(shifted.Select(slide => slide.IdSlide), Is.EquivalentTo(new[] { 2, 3 }));
		}

		// ---- random ----

		[Test]
		public void Random_InsertsWithinOneToCountPlusOne_AndKeepsTheResultContiguous()
		{
			for (var attempt = 0; attempt < 50; attempt++)
			{
				var active = new List<Slide> { Active(1, 1), Active(2, 2), Active(3, 3), Active(4, 4) };
				var added = new List<Slide> { New("a") };

				new RandomizedInsertionStrategy().AssignOrderNo(active, added);

				Assert.That(added.Single().OrderNo, Is.InRange(1, 5));
				Assert.That(active.Select(slide => slide.OrderNo).OrderBy(orderNo => orderNo),
					Is.EqualTo(new[] { 1, 2, 3, 4, 5 }), "the carousel stays a contiguous 1..N");
			}
		}

		[Test]
		public void Random_ShiftsOnlyTheSlidesAfterTheInsertionPoint_AndPreservesTheirOrder()
		{
			for (var attempt = 0; attempt < 50; attempt++)
			{
				var active = new List<Slide> { Active(1, 1), Active(2, 2), Active(3, 3), Active(4, 4) };
				var added = new List<Slide> { New("a") };

				var shifted = new RandomizedInsertionStrategy().AssignOrderNo(active, added);
				var position = added.Single().OrderNo;

				// Before the insertion point nothing moved; from it on, everything moved by exactly one.
				foreach (var slide in active.Where(slide => slide.IdSlide > 0))
				{
					var original = slide.IdSlide;               // ids equal the original OrderNo in this fixture
					Assert.That(slide.OrderNo, Is.EqualTo(original < position ? original : original + 1));
				}

				Assert.That(shifted.Select(slide => slide.IdSlide),
					Is.EquivalentTo(Enumerable.Range(position, 5 - position)), "shifted = the ones at or after the insertion point");
			}
		}

		[Test]
		public void Random_SeveralNewSlides_EachPositionedAgainstTheUpdatedCarousel()
		{
			for (var attempt = 0; attempt < 30; attempt++)
			{
				var active = new List<Slide> { Active(1, 1), Active(2, 2) };
				var added = new List<Slide> { New("a"), New("b"), New("c") };

				new RandomizedInsertionStrategy().AssignOrderNo(active, added);

				var all = active.Select(slide => slide.OrderNo).OrderBy(orderNo => orderNo).ToList();
				Assert.That(all, Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
				Assert.That(added.Select(slide => slide.OrderNo).Distinct().Count(), Is.EqualTo(3));
			}
		}

		[Test]
		public void Random_NeverReportsANewSlideAsShifted()
		{
			var active = new List<Slide> { Active(1, 1) };
			var added = new List<Slide> { New("a"), New("b") };

			var shifted = new RandomizedInsertionStrategy().AssignOrderNo(active, added);

			Assert.That(shifted.All(slide => slide.IdSlide > 0), Is.True);
		}

		// ---- normalise ----

		[Test]
		public void Normalise_IsStableForTies_AndReturnsOnlyWhatChanged()
		{
			var active = new List<Slide> { Active(30, 2), Active(10, 2), Active(20, 5) };

			var changed = SlideOrdering.Normalise(active);

			Assert.That(active.OrderBy(slide => slide.OrderNo).Select(slide => slide.IdSlide), Is.EqualTo(new[] { 10, 30, 20 }));
			Assert.That(changed.Select(slide => slide.IdSlide), Is.EquivalentTo(new[] { 10, 20 }));
		}

		// ---- factory ----

		[Test]
		public void Factory_PicksByTheDisplayOption()
		{
			Assert.That(SlideInsertionStrategyFactory.Create(false), Is.InstanceOf<AppendToEndInsertionStrategy>());
			Assert.That(SlideInsertionStrategyFactory.Create(true), Is.InstanceOf<RandomizedInsertionStrategy>());
		}
	}
}
