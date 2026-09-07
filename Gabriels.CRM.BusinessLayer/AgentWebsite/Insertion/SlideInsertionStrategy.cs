using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite.Insertion
{
	/// <summary>
	/// Decides the OrderNo given to slides entering a Media Carousel.
	/// </summary>
	/// <remarks>
	/// Selected per user from DisplayOption.UseMediaInRandomOrder.
	/// Before this existed, new listing slides were saved without an OrderNo at all, so every
	/// new slide landed on OrderNo 0 - they collided with each other and sorted ahead of the
	/// whole carousel. That is the insertion defect this replaces.
	/// </remarks>
	public interface ISlideInsertionStrategy
	{
		/// <summary>
		/// Assigns OrderNo to slides about to be inserted.
		/// </summary>
		/// <param name="existingSlides">Every slide already in the carousel, any type, any state.</param>
		/// <param name="newSlides">Slides about to be created. Mutated in place.</param>
		void AssignOrderNo(IEnumerable<Slide> existingSlides, IEnumerable<Slide> newSlides);

		/// <summary>
		/// True when the whole carousel must be reshuffled and re-saved after an insert.
		/// </summary>
		bool RequiresReorderAfterInsert { get; }

		/// <summary>
		/// Reshuffles an entire carousel. Only called when <see cref="RequiresReorderAfterInsert" />
		/// is true and slides were actually added.
		/// </summary>
		/// <param name="slides">Every slide in the carousel. OrderNo is rewritten in place.</param>
		void Reorder(List<Slide> slides);
	}

	/// <summary>
	/// Appends new slides after the current highest OrderNo, leaving existing slides untouched.
	/// </summary>
	public class AppendToEndInsertionStrategy : ISlideInsertionStrategy
	{
		public bool RequiresReorderAfterInsert => false;

		public void AssignOrderNo(IEnumerable<Slide> existingSlides, IEnumerable<Slide> newSlides)
		{
			var slidesToInsert = (newSlides ?? Enumerable.Empty<Slide>()).ToList();
			if (!slidesToInsert.Any())
			{
				return;
			}

			// Anchor on the actual maximum rather than on the slide count - OrderNo is not
			// guaranteed dense, and deletions leave gaps behind.
			var existing = (existingSlides ?? Enumerable.Empty<Slide>()).ToList();
			var nextOrderNo = existing.Any()
				? existing.Max(slide => slide.OrderNo) + 1
				: 1;

			foreach (var slide in slidesToInsert)
			{
				slide.OrderNo = nextOrderNo++;
			}
		}

		public void Reorder(List<Slide> slides)
		{
			// Nothing to do - append preserves the existing order by definition.
		}
	}

	/// <summary>
	/// Appends new slides, then reshuffles the entire carousel so slides appear in a fresh
	/// random order. Applies to every slide type, not just listing slides.
	/// </summary>
	public class RandomizedInsertionStrategy : ISlideInsertionStrategy
	{
		/// <remarks>
		/// Random is not thread-safe and the sync processes users in parallel, so every use is
		/// wrapped in a lock - same approach as SlideHelper.
		/// </remarks>
		private static readonly Random Random = new Random();

		public bool RequiresReorderAfterInsert => true;

		public void AssignOrderNo(IEnumerable<Slide> existingSlides, IEnumerable<Slide> newSlides)
		{
			// Insert at the end first; Reorder rewrites every OrderNo immediately afterwards.
			// Doing it this way keeps the insert payload valid on its own, so a failure between
			// the two steps leaves a correctly ordered carousel rather than a pile of zeroes.
			new AppendToEndInsertionStrategy().AssignOrderNo(existingSlides, newSlides);
		}

		public void Reorder(List<Slide> slides)
		{
			if (slides == null || slides.Count < 2)
			{
				return;
			}

			// Fisher-Yates over a copy of the list, then write dense OrderNo values back.
			var shuffled = slides.ToList();
			lock (Random)
			{
				for (var i = shuffled.Count - 1; i > 0; i--)
				{
					var j = Random.Next(i + 1);
					var swap = shuffled[i];
					shuffled[i] = shuffled[j];
					shuffled[j] = swap;
				}
			}

			for (var i = 0; i < shuffled.Count; i++)
			{
				shuffled[i].OrderNo = i + 1;
			}
		}
	}

	/// <summary>
	/// Resolves the insertion strategy for a user.
	/// </summary>
	public static class SlideInsertionStrategyFactory
	{
		private static readonly ISlideInsertionStrategy AppendToEnd = new AppendToEndInsertionStrategy();

		private static readonly ISlideInsertionStrategy Randomized = new RandomizedInsertionStrategy();

		/// <param name="useMediaInRandomOrder">DisplayOption.UseMediaInRandomOrder for the user.</param>
		public static ISlideInsertionStrategy Create(bool useMediaInRandomOrder)
			=> useMediaInRandomOrder ? Randomized : AppendToEnd;
	}
}
