using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Services.MediaCarouselSync.BL.Entities;
using Gabriels.CRM.Services.MediaCarouselSync.Configuration;
using Gabriels.CRM.Services.MediaCarouselSync.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.Workers
{
	/// <summary>
	/// Fires <see cref="JobRunner.TryRunAsync"/> at each configured time-of-day
	/// (local time), every day. Supports multiple times via the
	/// <c>Scheduler.RunTimesLocal</c> appSetting (CSV of HH:mm).
	/// </summary>
	/// <remarks>
	/// One <see cref="Timer"/> instance is rescheduled after each fire; we don't
	/// keep N timers. After each fire we recompute next-run from <c>DateTime.Now</c>
	/// rather than "previous + interval", which prevents drift and self-corrects
	/// after long-running jobs.
	///
	/// Behavior at startup mid-day: the missed earlier slot is NOT retroactively
	/// fired — the next scheduled slot is the first time strictly after Now.
	/// </remarks>
	public class DailyScheduler : IDisposable
	{
		private readonly JobRunner _jobRunner;
		private readonly IReadOnlyList<TimeSpan> _runTimes;
		private readonly object _sync = new object();

		private Timer _timer;
		private bool _disposed;

		public DailyScheduler(JobRunner jobRunner, SyncServiceSettings settings)
		{
			_jobRunner = jobRunner;
			_runTimes = settings.RunTimesLocal;
		}

		public void Start()
		{
			lock (_sync)
			{
				if (_timer != null)
				{
					return;
				}

				ExceptionLogger.LogInfo(new CRMException(
					$"DailyScheduler starting. Run times (local): " +
					$"{string.Join(", ", _runTimes.Select(t => t.ToString(@"hh\:mm")))}."));

				_timer = new Timer(OnTimer, null, Timeout.Infinite, Timeout.Infinite);
				ScheduleNext();
			}
		}

		public void Stop()
		{
			lock (_sync)
			{
				if (_timer == null)
				{
					return;
				}

				ExceptionLogger.LogInfo(new CRMException("DailyScheduler stopping."));
				_timer.Dispose();
				_timer = null;
			}
		}

		public void Dispose()
		{
			if (_disposed)
			{
				return;
			}
			_disposed = true;
			Stop();
		}

		// ----------------------------------------------------------------------

		private void ScheduleNext()
		{
			var now = DateTime.Now; // local time, by design
			var nextRun = ComputeNextRun(now, _runTimes);
			var delay = nextRun - now;

			if (delay < TimeSpan.Zero)
			{
				delay = TimeSpan.Zero;
			}

			ExceptionLogger.LogInfo(new CRMException(
				$"DailyScheduler: next run at {nextRun:yyyy-MM-dd HH:mm:ss} (in {delay})."));

			_timer.Change((long)delay.TotalMilliseconds, Timeout.Infinite);
		}

		/// <summary>
		/// Returns the next DateTime strictly greater than <paramref name="now"/> that matches
		/// one of the configured times-of-day. If no time today qualifies, returns the first
		/// configured time of tomorrow.
		/// </summary>
		internal static DateTime ComputeNextRun(DateTime now, IReadOnlyList<TimeSpan> times)
		{
			var today = now.Date;

			foreach (var t in times) // times is already sorted ascending in settings
			{
				var candidate = today.Add(t);
				if (candidate > now)
				{
					return candidate;
				}
			}

			// All of today's slots already passed — pick first slot tomorrow.
			return today.AddDays(1).Add(times[0]);
		}

		private void OnTimer(object state)
		{
			// Run the job, then schedule the next slot.
			// We deliberately do NOT await — the timer callback returns void.
			// Errors are logged and swallowed; the schedule keeps rolling.
			_ = FireAsync();
		}

		private async Task FireAsync()
		{
			try
			{
				ExceptionLogger.LogInfo(new CRMException(
					$"DailyScheduler: scheduled trigger fired at {DateTime.Now:yyyy-MM-dd HH:mm:ss}."));

				var outcome = await _jobRunner.TryRunAsync(TriggerTypes.Scheduled).ConfigureAwait(false);

				if (outcome == RunOutcome.AlreadyRunning)
				{
					ExceptionLogger.LogInfo(new CRMException(
						"DailyScheduler: scheduled run skipped — a run was already in progress."));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					"DailyScheduler: scheduled run threw unhandled exception.", ex));
			}
			finally
			{
				// Schedule the next slot regardless of what happened.
				try
				{
					lock (_sync)
					{
						if (_timer != null)
						{
							ScheduleNext();
						}
					}
				}
				catch (Exception ex)
				{
					ExceptionLogger.LogException(new CRMException(
						"DailyScheduler: failed to schedule next run.", ex));
				}
			}
		}
	}
}
