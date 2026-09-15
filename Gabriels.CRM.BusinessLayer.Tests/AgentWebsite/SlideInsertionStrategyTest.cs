using Gabriels.CRM.BusinessLayer.AgentWebsite.Insertion;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// Slide ordering. Before this existed, new listing slides were saved without an OrderNo, so
	/// every one landed on 0 - they collided with each other and sorted ahead of the carousel.
	/// </summary>
	[TestFixture]
	public class SlideInsertionStrategyTest
	{
		[Test]
		public void Test_AppendToEnd_WhenCarouselHasSlides_ContinuesFromTheHighestOrderNo()
		{
			//Arrange
			var strategy = new AppendToEndInsertionStrategy();
			var existing = BuildSlides(1, 2, 3);
			var newSlides = BuildSlides(0, 0);

			//Act
			strategy.AssignOrderNo(existing, newSlides);

			//Assert
			Assert.AreEqual(4, newSlides[0].OrderNo);
			Assert.AreEqual(5, newSlides[1].OrderNo);
		}

		[Test]
		public void Test_AppendToEnd_WhenOrderNoHasGaps_AnchorsOnTheMaximumNotTheCount()
		{
			//Arrange
			// Deletions leave gaps, so counting slides would reuse an OrderNo already taken.
			var strategy = new AppendToEndInsertionStrategy();
			var existing = BuildSlides(1, 7, 12);
			var newSlides = BuildSlides(0);

			//Act
			strategy.AssignOrderNo(existing, newSlides);

			//Assert
			Assert.AreEqual(13, newSlides[0].OrderNo);
		}

		[Test]
		public void Test_AppendToEnd_WhenCarouselIsEmpty_StartsAtOne()
		{
			//Arrange
			var strategy = new AppendToEndInsertionStrategy();
			var newSlides = BuildSlides(0, 0);

			//Act
			strategy.AssignOrderNo(new List<Slide>(), newSlides);

			//Assert
			Assert.AreEqual(1, newSlides[0].OrderNo);
			Assert.AreEqual(2, newSlides[1].OrderNo);
		}

		[Test]
		public void Test_AppendToEnd_Always_LeavesExistingSlidesUntouched()
		{
			//Arrange
			var strategy = new AppendToEndInsertionStrategy();
			var existing = BuildSlides(4, 9);
			var newSlides = BuildSlides(0);

			//Act
			strategy.AssignOrderNo(existing, newSlides);

			//Assert
			Assert.AreEqual(4, existing[0].OrderNo);
			Assert.AreEqual(9, existing[1].OrderNo);
		}

		[Test]
		public void Test_AppendToEnd_WhenNothingToInsert_DoesNothing()
		{
			//Arrange
			var strategy = new AppendToEndInsertionStrategy();
			var existing = BuildSlides(1);

			//Act
			strategy.AssignOrderNo(existing, new List<Slide>());

			//Assert
			Assert.AreEqual(1, existing[0].OrderNo);
		}

		[Test]
		public void Test_AppendToEnd_RequiresReorderAfterInsert_IsFalse()
		{
			//Arrange
			var strategy = new AppendToEndInsertionStrategy();

			//Act

			//Assert
			Assert.IsFalse(strategy.RequiresReorderAfterInsert);
		}

		[Test]
		public void Test_Randomized_RequiresReorderAfterInsert_IsTrue()
		{
			//Arrange
			var strategy = new RandomizedInsertionStrategy();

			//Act

			//Assert
			Assert.IsTrue(strategy.RequiresReorderAfterInsert);
		}

		[Test]
		public void Test_Randomized_Reorder_ProducesDenseOrderNumbersFromOne()
		{
			//Arrange
			var strategy = new RandomizedInsertionStrategy();
			var slides = BuildSlides(3, 17, 42, 8);

			//Act
			strategy.Reorder(slides);

			//Assert
			CollectionAssert.AreEquivalent(new[] { 1, 2, 3, 4 }, slides.Select(slide => slide.OrderNo).ToArray());
		}

		[Test]
		public void Test_Randomized_Reorder_KeepsEverySlideExactlyOnce()
		{
			//Arrange
			// Every slide type is reshuffled, and none may be lost or duplicated in the process.
			var strategy = new RandomizedInsertionStrategy();
			var slides = BuildSlides(1, 2, 3, 4, 5);
			for (var index = 0; index < slides.Count; index++)
			{
				slides[index].IdSlide = index + 100;
			}

			//Act
			strategy.Reorder(slides);

			//Assert
			Assert.AreEqual(5, slides.Select(slide => slide.IdSlide).Distinct().Count());
			Assert.AreEqual(5, slides.Select(slide => slide.OrderNo).Distinct().Count());
		}

		[Test]
		public void Test_Randomized_Reorder_WhenFewerThanTwoSlides_LeavesThemAlone()
		{
			//Arrange
			var strategy = new RandomizedInsertionStrategy();
			var slides = BuildSlides(9);

			//Act
			strategy.Reorder(slides);

			//Assert
			Assert.AreEqual(9, slides[0].OrderNo);
		}

		[Test]
		public void Test_Randomized_AssignOrderNo_AppendsBeforeTheReshuffle()
		{
			//Arrange
			// Insert first, reshuffle second: if the run fails between the two steps the carousel is
			// still correctly ordered rather than a pile of zeroes.
			var strategy = new RandomizedInsertionStrategy();
			var existing = BuildSlides(1, 2);
			var newSlides = BuildSlides(0);

			//Act
			strategy.AssignOrderNo(existing, newSlides);

			//Assert
			Assert.AreEqual(3, newSlides[0].OrderNo);
		}

		[Test]
		public void Test_Create_WhenUseMediaInRandomOrder_ReturnsTheRandomizedStrategy()
		{
			//Arrange

			//Act
			var randomized = SlideInsertionStrategyFactory.Create(true);
			var appendToEnd = SlideInsertionStrategyFactory.Create(false);

			//Assert
			Assert.IsInstanceOf<RandomizedInsertionStrategy>(randomized);
			Assert.IsInstanceOf<AppendToEndInsertionStrategy>(appendToEnd);
		}

		private static List<Slide> BuildSlides(params int[] orderNumbers)
			=> orderNumbers.Select(orderNo => new Slide { OrderNo = orderNo }).ToList();
	}
}
