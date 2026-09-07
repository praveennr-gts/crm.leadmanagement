using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.Services.MediaCarouselSync.BL;
using Gabriels.CRM.Services.MediaCarouselSync.BL.Entities;
using Gabriels.CRM.Services.MediaCarouselSync.Configuration;
using Gabriels.CRM.Services.MediaCarouselSync.DAL;
using Gabriels.CRM.Services.MediaCarouselSync.DAL.Entities;
using Gabriels.CRM.Services.MediaCarouselSync.Notifications;
using Gabriels.CRM.Services.MediaCarouselSync.Tests.Support;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.Tests.BL
{
	/// <summary>
	/// The run orchestration: who gets processed, the pre-flight guard, retries, run status and
	/// what ends up in the run log.
	/// </summary>
	[TestFixture]
	public class MediaCarouselSyncBLTest
	{
		private const long IdRun = 77;

		public Mock<IActiveUsersBL> activeUsersBL;
		public Mock<IMediaCarouselBL> mediaCarouselBL;
		public Mock<IListingsBL> listingsBL;
		public Mock<IMediaCarouselSyncDAL> mediaCarouselSyncDAL;
		public Mock<IFeedSnapshotDAL> feedSnapshotDAL;
		public Mock<IEmailNotifier> emailNotifier;
		public ProcessingRunInfo completedRun;

		[SetUp]
		public void Setup()
		{
			completedRun = null;

			activeUsersBL = new Mock<IActiveUsersBL>();
			mediaCarouselBL = new Mock<IMediaCarouselBL>();
			listingsBL = new Mock<IListingsBL>();
			mediaCarouselSyncDAL = new Mock<IMediaCarouselSyncDAL>();
			feedSnapshotDAL = new Mock<IFeedSnapshotDAL>();
			emailNotifier = new Mock<IEmailNotifier>();

			mediaCarouselSyncDAL
				.Setup(dal => dal.StartRunAsync(It.IsAny<string>(), It.IsAny<DateTime>()))
				.ReturnsAsync(IdRun);
			mediaCarouselSyncDAL
				.Setup(dal => dal.CompleteRunAsync(It.IsAny<ProcessingRunInfo>()))
				.ReturnsAsync((ProcessingRunInfo runInfo) =>
				{
					completedRun = runInfo;
					return 1;
				});
			mediaCarouselSyncDAL
				.Setup(dal => dal.SaveAuditEntriesAsync(It.IsAny<IEnumerable<SyncAuditEntry>>()))
				.ReturnsAsync(1);

			feedSnapshotDAL
				.Setup(dal => dal.PurgeSnapshotsAsync(It.IsAny<DateTime>()))
				.ReturnsAsync(0);

			// A non-empty feed by default, so the safety guard passes unless a test says otherwise.
			listingsBL
				.Setup(bl => bl.GetExclusiveListingsFeedAsync(It.IsAny<ListingsQueryContext>()))
				.ReturnsAsync(TestData.Feed("L1"));

			mediaCarouselBL
				.Setup(bl => bl.SyncListingSlidesAsync(It.IsAny<SlideSyncContext>()))
				.ReturnsAsync((SlideSyncContext context) => TestData.Outcome(context.IdAppUser));
		}

		// ---- user selection --------------------------------------------------

		[Test]
		public async Task Test_RunSyncAsync_WhenAgentUsesBrokerageListings_SkipsThem()
		{
			//Arrange
			GivenUsers(
				TestData.Agent(1),
				TestData.Agent(2, listingSource: ListingSource.BrokerListings));

			//Act
			var result = await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.AreEqual(1, result.UsersSkippedBrokerSource);
			Assert.AreEqual(1, result.UsersProcessed);
			mediaCarouselBL.Verify(bl => bl.SyncListingSlidesAsync(
				It.Is<SlideSyncContext>(context => context.IdAppUser == 2)), Times.Never);
		}

		[Test]
		public async Task Test_RunSyncAsync_WhenSeveralAdminsShareABrokerage_ProcessesTheCarouselOnce()
		{
			//Arrange
			// One carousel per website. Processing a second admin would run the same carousel twice,
			// in parallel, against itself.
			GivenUsers(
				TestData.Broker(10, idWebsite: 500),
				TestData.Broker(11, idWebsite: 500),
				TestData.Broker(12, idWebsite: 501));

			//Act
			var result = await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.AreEqual(1, result.UsersSkippedDuplicateWebsite);
			Assert.AreEqual(2, result.UsersProcessed);
		}

		[Test]
		public async Task Test_RunSyncAsync_WhenAUserAppearsOncePerContext_ProcessesThemOnce()
		{
			//Arrange
			// The stored procedure joins AppUser_Contexts, so a user with several contexts comes
			// back several times.
			GivenUsers(TestData.Agent(1), TestData.Agent(1), TestData.Agent(1));

			//Act
			var result = await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.AreEqual(2, result.UsersSkippedDuplicateRow);
			Assert.AreEqual(1, result.UsersProcessed);
		}

		[Test]
		public async Task Test_RunSyncAsync_WhenNobodyToProcess_SucceedsWithoutTouchingAnything()
		{
			//Arrange
			GivenUsers();

			//Act
			var result = await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.AreEqual(0, result.UsersProcessed);
			Assert.AreEqual(RunStatus.Succeeded, completedRun.Status);
			mediaCarouselBL.Verify(bl => bl.SyncListingSlidesAsync(It.IsAny<SlideSyncContext>()), Times.Never);
		}

		// ---- safety guard ----------------------------------------------------

		[Test]
		public async Task Test_RunSyncAsync_WhenEverySampledFeedIsEmpty_AbandonsTheRun()
		{
			//Arrange
			// A feed returning nothing for every sampled agent means the feed is down, not that all
			// of them were delisted overnight.
			GivenUsers(TestData.Agent(1), TestData.Agent(2), TestData.Agent(3));
			GivenEmptyFeeds();

			//Act
			var result = await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.IsTrue(result.AbortedBySafetyGuard);
			Assert.AreEqual(RunStatus.Aborted, completedRun.Status);
			mediaCarouselBL.Verify(bl => bl.SyncListingSlidesAsync(It.IsAny<SlideSyncContext>()), Times.Never);
			emailNotifier.Verify(notifier => notifier.SendAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
		}

		[Test]
		public async Task Test_RunSyncAsync_WhenOneSampledFeedHasListings_Continues()
		{
			//Arrange
			// A single non-empty feed is enough - the feed is up, and empty feeds are real.
			GivenUsers(TestData.Agent(1), TestData.Agent(2));
			listingsBL
				.SetupSequence(bl => bl.GetExclusiveListingsFeedAsync(It.IsAny<ListingsQueryContext>()))
				.ReturnsAsync(new List<ListingES>())
				.ReturnsAsync(TestData.Feed("L1"));

			//Act
			var result = await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.IsFalse(result.AbortedBySafetyGuard);
			Assert.AreEqual(2, result.UsersProcessed);
		}

		[Test]
		public async Task Test_RunSyncAsync_WhenNoAgentHoldsListingSlides_SkipsTheGuard()
		{
			//Arrange
			// Nothing an empty feed could destroy, so the sample would prove nothing.
			GivenUsers(TestData.Agent(1, listingSlidesCount: 0), TestData.Broker(10, listingSlidesCount: 0));
			GivenEmptyFeeds();

			//Act
			var result = await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.IsFalse(result.AbortedBySafetyGuard);
			Assert.AreEqual(2, result.UsersProcessed);
		}

		[Test]
		public async Task Test_RunSyncAsync_WhenSampledFeedsThrow_TreatsThemAsInconclusiveAndContinues()
		{
			//Arrange
			// An exception is not evidence of an empty feed, so it leaves the sample rather than
			// counting towards an abort.
			GivenUsers(TestData.Agent(1), TestData.Agent(2));
			listingsBL
				.Setup(bl => bl.GetExclusiveListingsFeedAsync(It.IsAny<ListingsQueryContext>()))
				.ThrowsAsync(new InvalidOperationException("elasticsearch unavailable"));

			//Act
			var result = await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.IsFalse(result.AbortedBySafetyGuard);
			Assert.AreNotEqual(RunStatus.Aborted, completedRun.Status);
		}

		[Test]
		public async Task Test_RunSyncAsync_WhenGuardSampleSizeIsSmall_OnlySamplesThatMany()
		{
			//Arrange
			GivenUsers(TestData.Agent(1), TestData.Agent(2), TestData.Agent(3), TestData.Agent(4));
			var settings = TestData.Settings(safetyGuardSampleSize: 2, maxDegreeOfParallelism: 1);

			//Act
			await BuildSyncBL(settings).RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			// two guard reads, and none during processing - the per-user feed read happens inside
			// the business layer, which is mocked here.
			listingsBL.Verify(bl => bl.GetExclusiveListingsFeedAsync(It.IsAny<ListingsQueryContext>()), Times.Exactly(2));
		}

		// ---- per-user failures ----------------------------------------------

		[Test]
		public async Task Test_RunSyncAsync_WhenAUserKeepsFailing_RecordsThemAndCarriesOn()
		{
			//Arrange
			GivenUsers(TestData.Agent(1), TestData.Agent(2));
			mediaCarouselBL
				.Setup(bl => bl.SyncListingSlidesAsync(It.Is<SlideSyncContext>(context => context.IdAppUser == 1)))
				.ThrowsAsync(new InvalidOperationException("boom"));

			//Act
			var result = await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.AreEqual(1, result.UsersFailed);
			Assert.AreEqual(2, result.UsersProcessed);
			Assert.AreEqual("boom", result.Failures.Single().ErrorMessage);
			Assert.AreEqual(1, result.Outcomes.Count);
		}

		[Test]
		public async Task Test_RunSyncAsync_WhenAUserSucceedsOnRetry_RecordsTheOutcome()
		{
			//Arrange
			GivenUsers(TestData.Agent(1));
			mediaCarouselBL
				.SetupSequence(bl => bl.SyncListingSlidesAsync(It.IsAny<SlideSyncContext>()))
				.ThrowsAsync(new InvalidOperationException("transient"))
				.ReturnsAsync(TestData.Outcome(1));

			//Act
			var result = await BuildSyncBL(TestData.Settings(perUserRetryCount: 1)).RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.AreEqual(0, result.UsersFailed);
			Assert.AreEqual(1, result.Outcomes.Count);
		}

		// ---- run status ------------------------------------------------------

		[Test]
		public async Task Test_RunSyncAsync_WhenNothingFails_StatusIsSucceeded()
		{
			//Arrange
			GivenUsers(TestData.Agent(1), TestData.Agent(2));

			//Act
			await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.AreEqual(RunStatus.Succeeded, completedRun.Status);
		}

		[Test]
		public async Task Test_RunSyncAsync_WhenFailuresAreUnderTheThreshold_StatusIsPartialSuccess()
		{
			//Arrange
			// One in five is 20%, under the 25% threshold.
			GivenUsers(TestData.Agent(1), TestData.Agent(2), TestData.Agent(3), TestData.Agent(4), TestData.Agent(5));
			GivenUserFails(1);

			//Act
			await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.AreEqual(RunStatus.PartialSuccess, completedRun.Status);
		}

		[Test]
		public async Task Test_RunSyncAsync_WhenFailuresExceedTheThreshold_StatusIsFailed()
		{
			//Arrange
			// Two in three is well over 25%.
			GivenUsers(TestData.Agent(1), TestData.Agent(2), TestData.Agent(3));
			GivenUserFails(1);
			GivenUserFails(2);

			//Act
			await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.AreEqual(RunStatus.Failed, completedRun.Status);
		}

		[Test]
		public async Task Test_RunSyncAsync_WhenTheRunFails_SendsTheSummary()
		{
			//Arrange
			GivenUsers(TestData.Agent(1));
			GivenUserFails(1);

			//Act
			await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			emailNotifier.Verify(notifier => notifier.SendAsync(
				It.Is<string>(subject => subject.Contains(IdRun.ToString())), It.IsAny<string>()), Times.Once);
		}

		[Test]
		public async Task Test_RunSyncAsync_WhenTheRunIsCleanAndQuiet_SendsNothing()
		{
			//Arrange
			GivenUsers(TestData.Agent(1));

			//Act
			await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			emailNotifier.Verify(notifier => notifier.SendAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
		}

		[Test]
		public async Task Test_RunSyncAsync_WhenAUserRaisesAnAlert_SendsTheSummaryEvenThoughItSucceeded()
		{
			//Arrange
			GivenUsers(TestData.Agent(1));
			mediaCarouselBL
				.Setup(bl => bl.SyncListingSlidesAsync(It.IsAny<SlideSyncContext>()))
				.ReturnsAsync(TestData.Outcome(1, alerts: SyncAlertTypes.FallbackProducedNoSlides));

			//Act
			await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.AreEqual(RunStatus.Succeeded, completedRun.Status);
			emailNotifier.Verify(notifier => notifier.SendAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
		}

		[Test]
		public async Task Test_RunSyncAsync_WhenSendingTheSummaryThrows_StillCompletesTheRun()
		{
			//Arrange
			// A broken mail server must not turn a finished run into a lost one.
			GivenUsers(TestData.Agent(1));
			GivenUserFails(1);
			emailNotifier
				.Setup(notifier => notifier.SendAsync(It.IsAny<string>(), It.IsAny<string>()))
				.ThrowsAsync(new InvalidOperationException("smtp down"));

			//Act
			var result = await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.IsNotNull(completedRun);
			Assert.AreEqual(1, result.UsersFailed);
		}

		// ---- bookkeeping -----------------------------------------------------

		[Test]
		public async Task Test_RunSyncAsync_WhenAUserProducesAuditEntries_FlushesThemForThatUser()
		{
			//Arrange
			// Per user, not per run: a run that dies half way still explains what it already did.
			GivenUsers(TestData.Agent(1));
			var outcome = TestData.Outcome(1, modified: true);
			outcome.AuditEntries.Add(new SyncAuditEntry { IdAppUser = 1, ActionType = SyncActionTypes.SlideRemoved });
			mediaCarouselBL
				.Setup(bl => bl.SyncListingSlidesAsync(It.IsAny<SlideSyncContext>()))
				.ReturnsAsync(outcome);

			//Act
			await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			mediaCarouselSyncDAL.Verify(dal => dal.SaveAuditEntriesAsync(
				It.Is<IEnumerable<SyncAuditEntry>>(entries => entries.Count() == 1)), Times.Once);
		}

		[Test]
		public async Task Test_RunSyncAsync_WhenAUserChangedNothing_WritesNoAuditEntries()
		{
			//Arrange
			GivenUsers(TestData.Agent(1));

			//Act
			await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			mediaCarouselSyncDAL.Verify(dal => dal.SaveAuditEntriesAsync(
				It.IsAny<IEnumerable<SyncAuditEntry>>()), Times.Never);
		}

		[Test]
		public async Task Test_RunSyncAsync_Always_PurgesSnapshotsPastTheRetentionWindow()
		{
			//Arrange
			GivenUsers(TestData.Agent(1));
			var expectedCutoff = DateTime.UtcNow.Date.AddDays(-7);

			//Act
			await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			feedSnapshotDAL.Verify(dal => dal.PurgeSnapshotsAsync(expectedCutoff), Times.Once);
		}

		[Test]
		public async Task Test_RunSyncAsync_Always_BuildsTheContextFromTheStoredProcedureRow()
		{
			//Arrange
			// No per-user configuration lookups - everything the pass needs travels on the row.
			GivenUsers(TestData.Agent(7, idWebsite: 99, autoActivateEnabled: true,
				activeSlidesCount: 5, listingSlidesCount: 4, useMediaInRandomOrder: true));
			SlideSyncContext captured = null;
			mediaCarouselBL
				.Setup(bl => bl.SyncListingSlidesAsync(It.IsAny<SlideSyncContext>()))
				.ReturnsAsync((SlideSyncContext context) =>
				{
					captured = context;
					return TestData.Outcome(context.IdAppUser);
				});

			//Act
			await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.AreEqual(7, captured.IdAppUser);
			Assert.AreEqual(99, captured.IdWebsite);
			Assert.IsTrue(captured.IsAgent);
			Assert.IsTrue(captured.AutoActivateEnabled);
			Assert.IsTrue(captured.UseMediaInRandomOrder);
			Assert.AreEqual(5, captured.ActiveSlidesCount);
			Assert.AreEqual(4, captured.ListingSlidesCount);
			Assert.AreEqual(IdRun, captured.IdRun);
			Assert.AreEqual(10, captured.BackgroundListingSlideCount);
		}

		[Test]
		public async Task Test_RunSyncAsync_Always_RecordsTheSkipCountsOnTheRunLog()
		{
			//Arrange
			GivenUsers(
				TestData.Agent(1),
				TestData.Agent(2, listingSource: ListingSource.BrokerListings),
				TestData.Broker(10, idWebsite: 500),
				TestData.Broker(11, idWebsite: 500));

			//Act
			await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.AreEqual(2, completedRun.UsersSkipped);
			Assert.AreEqual(2, completedRun.UsersProcessed);
		}

		[Test]
		public async Task Test_RunSyncAsync_WhenLoadingUsersThrows_StillClosesTheRunLog()
		{
			//Arrange
			activeUsersBL
				.Setup(bl => bl.GetActiveAgentsAndBrokersAsync())
				.ThrowsAsync(new InvalidOperationException("stored procedure missing"));

			//Act
			await BuildSyncBL().RunSyncAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.IsNotNull(completedRun);
			Assert.AreEqual(RunStatus.Failed, completedRun.Status);
			StringAssert.Contains("stored procedure missing", completedRun.ErrorMessage);
		}

		// ---- helpers ---------------------------------------------------------

		private MediaCarouselSyncBL BuildSyncBL(SyncServiceSettings settings = null)
			=> new MediaCarouselSyncBL(activeUsersBL.Object, mediaCarouselBL.Object, listingsBL.Object,
				mediaCarouselSyncDAL.Object, feedSnapshotDAL.Object, emailNotifier.Object,
				settings ?? TestData.Settings());

		private void GivenUsers(params ActiveAppUser[] users)
			=> activeUsersBL
				.Setup(bl => bl.GetActiveAgentsAndBrokersAsync())
				.ReturnsAsync(users.ToList());

		private void GivenEmptyFeeds()
			=> listingsBL
				.Setup(bl => bl.GetExclusiveListingsFeedAsync(It.IsAny<ListingsQueryContext>()))
				.ReturnsAsync(new List<ListingES>());

		private void GivenUserFails(int idAppUser)
			=> mediaCarouselBL
				.Setup(bl => bl.SyncListingSlidesAsync(It.Is<SlideSyncContext>(context => context.IdAppUser == idAppUser)))
				.ThrowsAsync(new InvalidOperationException("boom"));
	}
}
