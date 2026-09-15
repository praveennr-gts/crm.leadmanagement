using Autofac;
using Gabriels.CRM.Services.MediaCarouselSync.BL;
using Gabriels.CRM.Services.MediaCarouselSync.BL.Entities;
using Gabriels.CRM.Services.MediaCarouselSync.Core;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.Tests.Core
{
	/// <summary>
	/// The gate that keeps the scheduler and the trigger endpoint from running at once.
	/// </summary>
	/// <remarks>
	/// Two runs over the same carousels in parallel would each delete slides the other had just
	/// read, so this is the one piece of concurrency control the service has.
	/// </remarks>
	[TestFixture]
	public class JobRunnerTest
	{
		private IContainer _container;
		private GatedSyncBL _syncBL;

		[SetUp]
		public void Setup()
		{
			_syncBL = new GatedSyncBL();

			var builder = new ContainerBuilder();
			builder.RegisterInstance(_syncBL).As<IMediaCarouselSyncBL>();
			_container = builder.Build();
		}

		[TearDown]
		public void TearDown()
		{
			_container?.Dispose();
		}

		[Test]
		public async Task Test_TryRunAsync_WhenNothingIsRunning_StartsTheRun()
		{
			//Arrange
			var jobRunner = new JobRunner(_container);
			_syncBL.CompleteImmediately();

			//Act
			var outcome = await jobRunner.TryRunAsync(TriggerTypes.Scheduled);

			//Assert
			Assert.AreEqual(RunOutcome.Started, outcome);
			Assert.AreEqual(1, _syncBL.Runs);
			Assert.AreEqual(TriggerTypes.Scheduled, _syncBL.LastTriggerType);
		}

		[Test]
		public async Task Test_TryRunAsync_WhenARunIsAlreadyInProgress_RejectsTheSecondOne()
		{
			//Arrange
			var jobRunner = new JobRunner(_container);
			var firstRun = jobRunner.TryRunAsync(TriggerTypes.Scheduled);
			await _syncBL.WaitUntilStarted();

			//Act
			var secondOutcome = await jobRunner.TryRunAsync(TriggerTypes.Manual);

			//Assert
			Assert.AreEqual(RunOutcome.AlreadyRunning, secondOutcome);
			Assert.AreEqual(1, _syncBL.Runs);

			_syncBL.CompleteImmediately();
			await firstRun;
		}

		[Test]
		public async Task Test_TryRunAsync_WhileRunning_ReportsTheRunAsInProgress()
		{
			//Arrange
			var jobRunner = new JobRunner(_container);
			var run = jobRunner.TryRunAsync(TriggerTypes.Manual);
			await _syncBL.WaitUntilStarted();

			//Act
			var isRunning = jobRunner.IsRunning;
			var triggerType = jobRunner.CurrentRunTriggerType;
			var startedAt = jobRunner.CurrentRunStartedAtUtc;

			//Assert
			Assert.IsTrue(isRunning);
			Assert.AreEqual(TriggerTypes.Manual, triggerType);
			Assert.IsNotNull(startedAt);

			_syncBL.CompleteImmediately();
			await run;
		}

		[Test]
		public async Task Test_TryRunAsync_WhenTheRunFinishes_ReleasesTheGate()
		{
			//Arrange
			var jobRunner = new JobRunner(_container);
			_syncBL.CompleteImmediately();
			await jobRunner.TryRunAsync(TriggerTypes.Scheduled);

			//Act
			var secondOutcome = await jobRunner.TryRunAsync(TriggerTypes.Manual);

			//Assert
			Assert.AreEqual(RunOutcome.Started, secondOutcome);
			Assert.AreEqual(2, _syncBL.Runs);
			Assert.IsFalse(jobRunner.IsRunning);
		}

		[Test]
		public void Test_TryRunAsync_WhenTheRunThrows_StillReleasesTheGate()
		{
			//Arrange
			// A failed run must not wedge the service until someone restarts it.
			var jobRunner = new JobRunner(_container);
			_syncBL.FailWith(new InvalidOperationException("boom"));

			//Act

			//Assert
			Assert.ThrowsAsync<InvalidOperationException>(async () =>
				await jobRunner.TryRunAsync(TriggerTypes.Scheduled));
			Assert.IsFalse(jobRunner.IsRunning);
			Assert.IsNull(jobRunner.CurrentRunTriggerType);
		}

		/// <summary>
		/// A sync business layer whose run can be held open, so a second trigger meets a run in
		/// progress rather than a race.
		/// </summary>
		private class GatedSyncBL : IMediaCarouselSyncBL
		{
			private readonly TaskCompletionSource<bool> _started = new TaskCompletionSource<bool>();
			private TaskCompletionSource<SyncRunResult> _completion = new TaskCompletionSource<SyncRunResult>();
			private Exception _failure;

			public int Runs { get; private set; }

			public string LastTriggerType { get; private set; }

			public void CompleteImmediately()
			{
				_completion = new TaskCompletionSource<SyncRunResult>();
				_completion.SetResult(new SyncRunResult());
			}

			public void FailWith(Exception exception)
			{
				_failure = exception;
			}

			public Task WaitUntilStarted()
			{
				return _started.Task;
			}

			public Task<SyncRunResult> RunSyncAsync(string triggerType)
			{
				Runs++;
				LastTriggerType = triggerType;
				_started.TrySetResult(true);

				if (_failure != null)
				{
					throw _failure;
				}

				return _completion.Task;
			}
		}
	}
}
