using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.Services.MediaCarouselSync.BL.Entities;
using NUnit.Framework;
using System.Linq;

namespace Gabriels.CRM.Services.MediaCarouselSync.Tests.BL
{
	/// <summary>
	/// Run-level aggregation - the numbers that end up in the run log and the summary e-mail.
	/// </summary>
	[TestFixture]
	public class SyncRunResultTest
	{
		public SyncRunResult syncRunResult;

		[SetUp]
		public void Setup()
		{
			syncRunResult = new SyncRunResult();
		}

		[Test]
		public void Test_UsersProcessed_Always_CountsOutcomesAndFailures()
		{
			//Arrange
			syncRunResult.Outcomes.Add(new UserSyncOutcome { IdAppUser = 1 });
			syncRunResult.Outcomes.Add(new UserSyncOutcome { IdAppUser = 2 });
			syncRunResult.Failures.Add(new UserSyncFailure { IdAppUser = 3 });

			//Act

			//Assert
			Assert.AreEqual(3, syncRunResult.UsersProcessed);
			Assert.AreEqual(1, syncRunResult.UsersFailed);
		}

		[Test]
		public void Test_UsersModified_WhenNothingChanged_CountsNobody()
		{
			//Arrange
			syncRunResult.Outcomes.Add(new UserSyncOutcome { IdAppUser = 1 });

			//Act

			//Assert
			Assert.AreEqual(0, syncRunResult.UsersModified);
			Assert.IsEmpty(syncRunResult.ModifiedOutcomes);
		}

		[Test]
		public void Test_UsersModified_WhenSlidesChanged_CountsThatUser()
		{
			//Arrange
			var outcome = new UserSyncOutcome { IdAppUser = 1 };
			outcome.AutoActivatedSlideIds.Add(10);
			syncRunResult.Outcomes.Add(outcome);

			//Act

			//Assert
			Assert.AreEqual(1, syncRunResult.UsersModified);
		}

		[Test]
		public void Test_FailureRatePercent_WhenNobodyProcessed_IsZeroRatherThanUndefined()
		{
			//Arrange

			//Act

			//Assert
			Assert.AreEqual(0.0, syncRunResult.FailureRatePercent);
		}

		[Test]
		public void Test_FailureRatePercent_Always_IsAShareOfEveryoneProcessed()
		{
			//Arrange
			syncRunResult.Outcomes.Add(new UserSyncOutcome { IdAppUser = 1 });
			syncRunResult.Outcomes.Add(new UserSyncOutcome { IdAppUser = 2 });
			syncRunResult.Outcomes.Add(new UserSyncOutcome { IdAppUser = 3 });
			syncRunResult.Failures.Add(new UserSyncFailure { IdAppUser = 4 });

			//Act

			//Assert
			Assert.AreEqual(25.0, syncRunResult.FailureRatePercent);
		}

		[Test]
		public void Test_ActionTotals_Always_SumAcrossEveryUser()
		{
			//Arrange
			var first = new UserSyncOutcome { IdAppUser = 1 };
			first.RemovedSlideIds.AddRange(new[] { 1, 2 });
			first.RemovedNoImageSlideIds.Add(3);
			first.AutoActivatedSlideIds.Add(4);
			first.FallbackSlideIds.Add(5);
			first.AutoActivateReEnabled = true;

			var second = new UserSyncOutcome { IdAppUser = 2 };
			second.RemovedSlideIds.Add(6);
			second.MutualExclusivitySlideIds.Add(7);
			second.SnapshotBaselineOnly = true;

			syncRunResult.Outcomes.Add(first);
			syncRunResult.Outcomes.Add(second);

			//Act

			//Assert
			Assert.AreEqual(3, syncRunResult.SlidesRemoved);
			Assert.AreEqual(1, syncRunResult.SlidesRemovedNoImage);
			Assert.AreEqual(1, syncRunResult.SlidesAutoActivated);
			Assert.AreEqual(1, syncRunResult.FallbacksApplied);
			Assert.AreEqual(1, syncRunResult.MutualExclusivityCleanups);
			Assert.AreEqual(1, syncRunResult.AutoActivateReEnabled);
			Assert.AreEqual(1, syncRunResult.BaselineOnlyUsers);
		}

		[Test]
		public void Test_HasAlerts_WhenNobodyRaisedOne_IsFalse()
		{
			//Arrange
			syncRunResult.Outcomes.Add(new UserSyncOutcome { IdAppUser = 1 });

			//Act

			//Assert
			Assert.IsFalse(syncRunResult.HasAlerts);
			Assert.IsEmpty(syncRunResult.GetAlertsByType());
		}

		[Test]
		public void Test_GetAlertsByType_Always_GroupsTheAffectedUsers()
		{
			//Arrange
			var first = new UserSyncOutcome { IdAppUser = 1 };
			first.Alerts.Add(SyncAlertTypes.FallbackProducedNoSlides);
			var second = new UserSyncOutcome { IdAppUser = 2 };
			second.Alerts.Add(SyncAlertTypes.FallbackProducedNoSlides);
			syncRunResult.Outcomes.Add(first);
			syncRunResult.Outcomes.Add(second);

			//Act
			var alerts = syncRunResult.GetAlertsByType();

			//Assert
			Assert.IsTrue(syncRunResult.HasAlerts);
			Assert.AreEqual(1, alerts.Count);
			CollectionAssert.AreEquivalent(new[] { 1, 2 }, alerts[SyncAlertTypes.FallbackProducedNoSlides]);
		}

		[Test]
		public void Test_GetAlertsByType_WhenAUserRaisesTheSameAlertTwice_CountsThemOnce()
		{
			//Arrange
			var outcome = new UserSyncOutcome { IdAppUser = 1 };
			outcome.Alerts.Add(SyncAlertTypes.FallbackProducedNoSlides);
			outcome.Alerts.Add(SyncAlertTypes.FallbackProducedNoSlides);
			syncRunResult.Outcomes.Add(outcome);

			//Act
			var alerts = syncRunResult.GetAlertsByType();

			//Assert
			Assert.AreEqual(1, alerts[SyncAlertTypes.FallbackProducedNoSlides].Count);
		}
	}
}
