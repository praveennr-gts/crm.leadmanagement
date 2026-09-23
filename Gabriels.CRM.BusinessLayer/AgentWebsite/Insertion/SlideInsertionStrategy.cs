using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite.Insertion
{
	/// <summary>
	/// Decides where newly activated slides go in a carousel.
	/// </summary>
	/// <remarks>
	/// The OrderNo model this serves: only ACTIVE slides carry an OrderNo, contiguous 1..N per
	/// carousel; inactive slides carry 0. A strategy is handed the carousel's active slides and the
	/// slides being added, assigns each new slide its OrderNo, and - when it inserts in between -
	/// shifts the active slides that now come after it. It never reorders slides it did not have to
	/// touch: a carousel the user arranged by hand stays arranged.
	///
	/// Callers persist two batches: the returned shifted slides (an update) and the new slides (an
	/// insert). SaveSlides cannot do both in one call.
	/// </remarks>
	public interface ISlideInsertionStrategy
	{
		/// <summary>
		/// Assigns OrderNo to every slide in <paramref name="newSlides"/>, positioned among
		/// <paramref name="activeSlides"/>. Active slides are first normalised to a contiguous 1..N by
		/// their current OrderNo, so a carousel with gaps self-heals on the next insert.
		/// </summary>
		/// <param name="activeSlides">The carousel's active, persisted slides. Mutated: OrderNo may change.</param>
		/// <param name="newSlides">The slides being added. Mutated: OrderNo is set.</param>
		/// <returns>The active slides whose OrderNo changed and must be saved.</returns>
		IReadOnlyList<Slide> AssignOrderNo(List<Slide> activeSlides, List<Slide> newSlides);
	}

	/// <summary>
	/// New slides go to the end, in the order given. Nothing existing moves.
	/// </summary>
	public class AppendToEndInsertionStrategy : ISlideInsertionStrategy
	{
		public IReadOnlyList<Slide> AssignOrderNo(List<Slide> activeSlides, List<Slide> newSlides)
		{
			var shifted = SlideOrdering.Normalise(activeSlides);

			var nextOrderNo = activeSlides.Count + 1;
			foreach (var slide in newSlides)
			{
				slide.OrderNo = nextOrderNo++;
			}

			return shifted;
		}
	}

	/// <summary>
	/// Each new slide is inserted at a random position; the active slides from that position on
	/// shift down by one. The relative order of everything already there is preserved.
	/// </summary>
	public class RandomizedInsertionStrategy : ISlideInsertionStrategy
	{
		private static readonly Random Random = new Random();

		public IReadOnlyList<Slide> AssignOrderNo(List<Slide> activeSlides, List<Slide> newSlides)
		{
			var changed = new HashSet<Slide>(SlideOrdering.Normalise(activeSlides));

			// Positions are 1..count+1: anywhere between the existing slides, or after the last one.
			// Each new slide joins the active list so the next one is positioned against it too.
			foreach (var slide in newSlides)
			{
				int position;
				lock (Random)
				{
					position = Random.Next(1, activeSlides.Count + 2);
				}

				foreach (var later in activeSlides.Where(active => active.OrderNo >= position))
				{
					later.OrderNo++;
					if (later.IdSlide > 0)
					{
						changed.Add(later);
					}
				}

				slide.OrderNo = position;
				activeSlides.Add(slide);
			}

			return changed.ToList();
		}
	}

	/// <summary>
	/// The one rule every strategy shares.
	/// </summary>
	public static class SlideOrdering
	{
		/// <summary>
		/// Renumbers active slides to a contiguous 1..N by their current OrderNo (stable for ties),
		/// in place. Returns the slides whose OrderNo changed.
		/// </summary>
		public static IReadOnlyList<Slide> Normalise(List<Slide> activeSlides)
		{
			var changed = new List<Slide>();
			var orderNo = 1;

			foreach (var slide in activeSlides.OrderBy(slide => slide.OrderNo).ThenBy(slide => slide.IdSlide).ToList())
			{
				if (slide.OrderNo != orderNo)
				{
					slide.OrderNo = orderNo;
					changed.Add(slide);
				}

				orderNo++;
			}

			return changed;
		}
	}

	public static class SlideInsertionStrategyFactory
	{
		private static readonly ISlideInsertionStrategy AppendToEnd = new AppendToEndInsertionStrategy();
		private static readonly ISlideInsertionStrategy Randomized = new RandomizedInsertionStrategy();

		/// <summary>Picks the strategy for a carousel from its display option.</summary>
		public static ISlideInsertionStrategy Create(bool useMediaInRandomOrder)
			=> useMediaInRandomOrder ? Randomized : AppendToEnd;
	}
}
