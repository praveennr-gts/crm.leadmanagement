using Autofac;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Services.MediaCarouselSync.BL;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.Core
{
	/// <summary>
	/// Singleton gate ensuring only one sync run executes at a time, regardless of whether
	/// it was triggered by the scheduler or the HTTP control endpoint.
	/// </summary>
	/// <remarks>
	/// Resolves <see cref="IMediaCarouselSyncBL"/> per run from a fresh Autofac lifetime scope,
	/// so DAL/BL dependencies are correctly scoped per run.
	/// </remarks>
	public class JobRunner
	{
		private readonly ILifetimeScope _rootScope;
		private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);

		private DateTime? _currentRunStartedAtUtc;
		private string _currentRunTriggerType;

		public JobRunner(ILifetimeScope rootScope)
		{
			_rootScope = rootScope;
		}

		public bool IsRunning => _currentRunStartedAtUtc.HasValue;

		public DateTime? CurrentRunStartedAtUtc => _currentRunStartedAtUtc;

		public string CurrentRunTriggerType => _currentRunTriggerType;

		/// <summary>
		/// Attempts to acquire the gate and run one sync.
		/// Returns <see cref="RunOutcome.AlreadyRunning"/> immediately if another run is in progress.
		/// </summary>
		public async Task<RunOutcome> TryRunAsync(string triggerType)
		{
			// Non-blocking acquire: get the gate or fail fast.
			if (!await _gate.WaitAsync(0).ConfigureAwait(false))
			{
				ExceptionLogger.LogInfo(new CRMException(
					$"MediaCarouselSync: trigger '{triggerType}' rejected — " +
					$"a run is already in progress (since {_currentRunStartedAtUtc:O}, " +
					$"trigger {_currentRunTriggerType})."));
				return RunOutcome.AlreadyRunning;
			}

			_currentRunStartedAtUtc = DateTime.UtcNow;
			_currentRunTriggerType = triggerType;

			try
			{
				// Fresh lifetime scope per run so scoped registrations behave correctly.
				using (var runScope = _rootScope.BeginLifetimeScope())
				{
					var orchestrator = runScope.Resolve<IMediaCarouselSyncBL>();
					await orchestrator.RunSyncAsync(triggerType).ConfigureAwait(false);
				}
				return RunOutcome.Started;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					"MediaCarouselSync: unhandled error in JobRunner.TryRunAsync.", ex));
				// We've already logged; rethrow so the trigger source can decide what to do.
				throw;
			}
			finally
			{
				_currentRunStartedAtUtc = null;
				_currentRunTriggerType = null;
				_gate.Release();
			}
		}
	}
}
