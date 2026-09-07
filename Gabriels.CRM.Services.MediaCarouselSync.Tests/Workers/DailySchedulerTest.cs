using Gabriels.CRM.Services.MediaCarouselSync.Workers;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Gabriels.CRM.Services.MediaCarouselSync.Tests.Workers
{
	/// <summary>
	/// Next-run calculation. Getting this wrong either skips a night or fires in a loop.
	/// </summary>
	[TestFixture]
	public class DailySchedulerTest
	{
		[Test]
		public void Test_ComputeNextRun_WhenTodaysSlotIsStillAhead_PicksItToday()
		{
			//Arrange
			var now = new DateTime(2026, 6, 1, 6, 30, 0);

			//Act
			var result = DailyScheduler.ComputeNextRun(now, Times("08:00"));

			//Assert
			Assert.AreEqual(new DateTime(2026, 6, 1, 8, 0, 0), result);
		}

		[Test]
		public void Test_ComputeNextRun_WhenTodaysSlotHasPassed_RollsToTomorrow()
		{
			//Arrange
			var now = new DateTime(2026, 6, 1, 9, 15, 0);

			//Act
			var result = DailyScheduler.ComputeNextRun(now, Times("08:00"));

			//Assert
			Assert.AreEqual(new DateTime(2026, 6, 2, 8, 0, 0), result);
		}

		[Test]
		public void Test_ComputeNextRun_WhenSeveralSlots_PicksTheNextOneAhead()
		{
			//Arrange
			var now = new DateTime(2026, 6, 1, 9, 0, 0);

			//Act
			var result = DailyScheduler.ComputeNextRun(now, Times("08:00", "13:15", "23:23"));

			//Assert
			Assert.AreEqual(new DateTime(2026, 6, 1, 13, 15, 0), result);
		}

		[Test]
		public void Test_ComputeNextRun_WhenEverySlotHasPassed_PicksTheFirstOneTomorrow()
		{
			//Arrange
			var now = new DateTime(2026, 6, 1, 23, 45, 0);

			//Act
			var result = DailyScheduler.ComputeNextRun(now, Times("08:00", "13:15", "23:23"));

			//Assert
			Assert.AreEqual(new DateTime(2026, 6, 2, 8, 0, 0), result);
		}

		[Test]
		public void Test_ComputeNextRun_WhenExactlyOnASlot_PicksTheFollowingOne()
		{
			//Arrange
			// Strictly after, so the run that just fired does not immediately re-arm on itself.
			var now = new DateTime(2026, 6, 1, 8, 0, 0);

			//Act
			var result = DailyScheduler.ComputeNextRun(now, Times("08:00", "13:15"));

			//Assert
			Assert.AreEqual(new DateTime(2026, 6, 1, 13, 15, 0), result);
		}

		[Test]
		public void Test_ComputeNextRun_WhenOnTheLastSlotOfTheDay_RollsToTomorrow()
		{
			//Arrange
			var now = new DateTime(2026, 6, 1, 23, 23, 0);

			//Act
			var result = DailyScheduler.ComputeNextRun(now, Times("08:00", "23:23"));

			//Assert
			Assert.AreEqual(new DateTime(2026, 6, 2, 8, 0, 0), result);
		}

		[Test]
		public void Test_ComputeNextRun_WhenSlotIsMidnight_HandlesTheDayBoundary()
		{
			//Arrange
			var now = new DateTime(2026, 6, 1, 23, 59, 0);

			//Act
			var result = DailyScheduler.ComputeNextRun(now, Times("00:00"));

			//Assert
			Assert.AreEqual(new DateTime(2026, 6, 2, 0, 0, 0), result);
		}

		[Test]
		public void Test_ComputeNextRun_WhenJustBeforeAMidnightSlot_StaysOnTheSameDay()
		{
			//Arrange
			var now = new DateTime(2026, 6, 1, 0, 0, 0).AddSeconds(-1);

			//Act
			var result = DailyScheduler.ComputeNextRun(now, Times("00:00"));

			//Assert
			Assert.AreEqual(new DateTime(2026, 6, 1, 0, 0, 0), result);
		}

		[Test]
		public void Test_ComputeNextRun_WhenTheMonthRollsOver_MovesToTheFirst()
		{
			//Arrange
			var now = new DateTime(2026, 6, 30, 12, 0, 0);

			//Act
			var result = DailyScheduler.ComputeNextRun(now, Times("08:00"));

			//Assert
			Assert.AreEqual(new DateTime(2026, 7, 1, 8, 0, 0), result);
		}

		[Test]
		public void Test_ComputeNextRun_Always_ReturnsATimeInTheFuture()
		{
			//Arrange
			// A next-run time in the past would make the timer fire immediately, over and over.
			var times = Times("08:00", "13:15", "23:23");

			//Act

			//Assert
			for (var hour = 0; hour < 24; hour++)
			{
				var now = new DateTime(2026, 6, 1, hour, 30, 0);
				Assert.Greater(DailyScheduler.ComputeNextRun(now, times), now);
			}
		}

		private static IReadOnlyList<TimeSpan> Times(params string[] values)
		{
			var times = new List<TimeSpan>();
			foreach (var value in values)
			{
				times.Add(TimeSpan.Parse(value));
			}

			// Settings hands them over sorted; ComputeNextRun relies on that.
			times.Sort();
			return times;
		}
	}
}
