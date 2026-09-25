using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.Services.MediaCarouselSync.BL.Entities;
using Gabriels.CRM.Services.MediaCarouselSync.Configuration;
using Gabriels.CRM.Services.MediaCarouselSync.DAL;
using Gabriels.CRM.Services.MediaCarouselSync.DAL.Entities;
using Gabriels.CRM.Services.MediaCarouselSync.Notifications;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.BL
{
	public class MediaCarouselSyncBL : IMediaCarouselSyncBL
	{
		private readonly IActiveUsersBL _activeUsersBL;
		private readonly IMediaCarouselBL _mediaCarouselBL;
		private readonly IListingsBL _listingsBL;
		private readonly IMediaCarouselSyncDAL _mediaCarouselSyncDAL;
		private readonly IFeedSnapshotDAL _feedSnapshotDAL;
		private readonly IEmailNotifier _emailNotifier;
		private readonly SyncServiceSettings _settings;

		/// <summary>
		/// Creates the sync service's business layer.
		/// </summary>
		/// <param name="activeUsersBL">Supplies the active agents and brokers the run selects from.</param>
		/// <param name="mediaCarouselBL">Syncs each carousel's listing slides.</param>
		/// <param name="listingsBL">Reads the feeds the safety guard samples.</param>
		/// <param name="mediaCarouselSyncDAL">Writes the run log row and the audit entries.</param>
		/// <param name="feedSnapshotDAL">Purges expired feed snapshots, once per run.</param>
		/// <param name="emailNotifier">Sends the run-summary and safety-guard e-mails.</param>
		/// <param name="settings">The service settings: parallelism, retries, the safety-guard sample, snapshot retention, the failure threshold and the listing-slide counts.</param>
		public MediaCarouselSyncBL(IActiveUsersBL activeUsersBL, 
			IMediaCarouselBL mediaCarouselBL,
			IListingsBL listingsBL, 
			IMediaCarouselSyncDAL mediaCarouselSyncDAL,
			IFeedSnapshotDAL feedSnapshotDAL, 
			IEmailNotifier emailNotifier, 
			SyncServiceSettings settings)
		{
			_activeUsersBL = activeUsersBL;
			_mediaCarouselBL = mediaCarouselBL;
			_listingsBL = listingsBL;
			_mediaCarouselSyncDAL = mediaCarouselSyncDAL;
			_feedSnapshotDAL = feedSnapshotDAL;
			_emailNotifier = emailNotifier;
			_settings = settings;
		}

		/// <summary>
		/// Runs one sync: opens the run log row, selects the users, checks that the feed is up, syncs
		/// every selected carousel and purges expired snapshots. The run log row is closed whenever
		/// it was opened, and a summary is e-mailed when the run failed, partly failed or raised
		/// alerts; an aborted run sends the safety-guard alert instead.
		/// </summary>
		/// <param name="triggerType">"Scheduled" or "Manual" - see <see cref="TriggerTypes"/>.</param>
		public async Task<SyncRunResult> RunSyncAsync(string triggerType)
		{
			var startedAt = DateTime.UtcNow;
			var result = new SyncRunResult();
			var status = RunStatus.Running;
			string topLevelError = null;
			long idRun = 0;

			try
			{
				// 1. Open the run log row.
				idRun = await _mediaCarouselSyncDAL.StartRunAsync(triggerType, startedAt);
				ExceptionLogger.LogInfo(new CRMException(
					$"MediaCarouselSync: run #{idRun} started ({triggerType})."));

				// 2. Work out who to process.
				var allUsers = (await _activeUsersBL.GetActiveAgentsAndBrokersAsync()).ToList();
				var usersToProcess = SelectUsersToProcess(allUsers, result);

				ExceptionLogger.LogInfo(new CRMException(string.Join(Environment.NewLine,
					$"MediaCarouselSync: run #{idRun} - {allUsers.Count} rows returned, ",
					$"{usersToProcess.Count} to process, ",
					$"{result.UsersSkippedBrokerSource} skipped (brokerage listings), ",
					$"{result.UsersSkippedDuplicateWebsite} skipped (duplicate brokerage), ",
					$"{result.UsersSkippedDuplicateRow} skipped (duplicate row).")));

				if (!usersToProcess.Any())
				{
					status = RunStatus.Succeeded;
					return result;
				}

				// 3. Pre-flight guard. Stops the run outright if the feed looks unavailable.
				if (!await CheckSafetyGuardAsync(usersToProcess, result))
				{
					status = RunStatus.Aborted;
					await SendSafetyGuardAbortAsync(idRun, result);
					return result;
				}

				// 4. The run itself.
				await ProcessUsersAsync(usersToProcess, result, idRun);

				// 5. Snapshot housekeeping, once per run.
				var purged = await _feedSnapshotDAL.PurgeSnapshotsAsync(
					DateTime.UtcNow.Date.AddDays(-_settings.SnapshotRetentionDays));
				if (purged > 0)
				{
					ExceptionLogger.LogInfo(new CRMException(
						$"MediaCarouselSync: run #{idRun} purged {purged} expired snapshot rows."));
				}

				status = DetermineStatus(result);
				LogRunSummary(idRun, status, result);
			}
			catch (Exception exception)
			{
				status = RunStatus.Failed;
				topLevelError = exception.ToString();
				ExceptionLogger.LogException(new CRMException(
					$"MediaCarouselSync: run #{idRun} threw an unhandled exception.", exception));
			}
			finally
			{
				try
				{
					await CompleteRunAsync(idRun, startedAt, status, result, topLevelError);
				}
				catch (Exception exception)
				{
					ExceptionLogger.LogException(new CRMException(
						$"MediaCarouselSync: could not finalize run #{idRun}.", exception));
				}

				try
				{
					// A clean run says nothing. Only failures and anomalies are worth an e-mail.
					if (status != RunStatus.Aborted
					    && (status == RunStatus.Failed || status == RunStatus.PartialSuccess || result.HasAlerts))
					{
						await SendRunSummaryAsync(idRun, startedAt, status, result, topLevelError);
					}
				}
				catch (Exception exception)
				{
					ExceptionLogger.LogException(new CRMException(
						$"MediaCarouselSync: could not send the summary for run #{idRun}.", exception));
				}
			}

			return result;
		}

		/// <summary>
		/// Filters the stored procedure rows down to the users this service is responsible for.
		/// </summary>
		/// <param name="allUsers">Every row the active agents and brokers query returned.</param>
		/// <param name="result">Collects the skip counters.</param>
		/// <remarks>
		/// Three exclusions:
		///		* agents configured to show brokerage listings - those carousels are not driven by
		///		  the agent's own feed and are left exactly as they are;
		///		* extra broker/admin rows for a brokerage already covered. A brokerage carousel is
		///		  keyed by IdWebsite and shared by every admin on it, so processing a second admin
		///		  would run the same carousel twice, in parallel, against itself;
		///		* repeat rows for the same agent. usp_GetActiveAgentsAndBrokers joins
		///		  AppUser_Contexts, so a user with several contexts comes back once per context.
		///		  Without this guard those rows race each other over one carousel: both read the
		///		  same slides, both try to delete them, and the outcome depends on timing.
		/// </remarks>
		private static List<ActiveAppUser> SelectUsersToProcess(IEnumerable<ActiveAppUser> allUsers,
			SyncRunResult result)
		{
			var usersToProcess = new List<ActiveAppUser>();
			var websitesAlreadyCovered = new HashSet<int>();
			var agentsAlreadyCovered = new HashSet<int>();

			foreach (var user in allUsers)
			{
				if (user.IsAgent)
				{
					if (ListingSource.IsBrokerListings(user.ListingSource))
					{
						result.UsersSkippedBrokerSource++;
						continue;
					}

					if (!agentsAlreadyCovered.Add(user.IdAppUser))
					{
						result.UsersSkippedDuplicateRow++;
						continue;
					}

					usersToProcess.Add(user);
					continue;
				}

				if (!websitesAlreadyCovered.Add(user.IdWebsite))
				{
					result.UsersSkippedDuplicateWebsite++;
					continue;
				}

				if (!agentsAlreadyCovered.Add(user.IdAppUser))
				{
					result.UsersSkippedDuplicateRow++;
					continue;
				}

				usersToProcess.Add(user);
			}

			return usersToProcess;
		}

		/// <summary>
		/// Pre-flight check against a feed outage.
		/// </summary>
		/// <param name="usersToProcess">The users selected for the run; the sample is taken from their agents.</param>
		/// <param name="result">Receives the conclusive sample size, and the abort flag when the run is stopped.</param>
		/// <returns>False when the run must be abandoned.</returns>
		/// <remarks>
		/// Samples the first agents that actually hold listing slides - an agent with no slides
		/// tells us nothing, because there is nothing an empty feed could destroy for them. If
		/// EVERY sampled agent comes back with an empty feed, the feed is down rather than every
		/// one of those agents having been de-listed overnight, and the run stops before deleting
		/// anything. A single non-empty feed is enough to proceed.
		/// Agents whose feed throws are inconclusive, not empty, so they leave the sample.
		/// </remarks>
		private async Task<bool> CheckSafetyGuardAsync(IEnumerable<ActiveAppUser> usersToProcess,
			SyncRunResult result)
		{
			var sample = usersToProcess
				.Where(user => user.IsAgent && user.ListingSlidesCount > 0)
				.Take(_settings.SafetyGuardSampleSize)
				.ToList();

			if (!sample.Any())
			{
				return true;
			}

			var emptyFeeds = 0;
			var inconclusive = 0;

			using (var gate = new SemaphoreSlim(
				       _settings.MaxDegreeOfParallelism,
				       _settings.MaxDegreeOfParallelism))
			{
				var tasks = sample.Select(async user =>
				{
					await gate.WaitAsync().ConfigureAwait(false);
					try
					{
						var feedListings = await _listingsBL.GetExclusiveListingsFeedAsync(
							BuildListingsQueryContext(user));
						if (feedListings == null || !feedListings.Any())
						{
							Interlocked.Increment(ref emptyFeeds);
						}
					}
					catch (Exception exception)
					{
						Interlocked.Increment(ref inconclusive);
						ExceptionLogger.LogInfo(new CRMException(
							$"MediaCarouselSync: safety guard could not read the feed for IdAppUser {user.IdAppUser}: {exception.Message}"));
					}
					finally
					{
						gate.Release();
					}
				});

				await Task.WhenAll(tasks).ConfigureAwait(false);
			}

			var conclusive = sample.Count - inconclusive;
			result.SafetyGuardSampleSize = conclusive;

			if (conclusive <= 0 || emptyFeeds != conclusive)
			{
				return true;
			}

			result.AbortedBySafetyGuard = true;
			ExceptionLogger.LogException(new CRMException(
				$"MediaCarouselSync: ABORTED - all {conclusive} sampled agents returned an empty feed while holding active listing slides. No slides were changed."));
			return false;

		}

		/// <summary>
		/// Syncs the selected users' carousels, up to MaxDegreeOfParallelism at a time.
		/// </summary>
		/// <param name="usersToProcess">The users selected for the run.</param>
		/// <param name="result">Collects each user's outcome or failure.</param>
		/// <param name="idRun">The run the audit entries belong to.</param>
		private async Task ProcessUsersAsync(List<ActiveAppUser> usersToProcess, SyncRunResult result,
			long idRun)
		{
			using (var gate = new SemaphoreSlim(_settings.MaxDegreeOfParallelism,
				       _settings.MaxDegreeOfParallelism))
			{
				var tasks = new List<Task>(usersToProcess.Count);
				foreach (var user in usersToProcess)
				{
					await gate.WaitAsync().ConfigureAwait(false);
					var currentUser = user;
					tasks.Add(Task.Run(async () =>
					{
						try
						{
							await ProcessUserWithRetryAsync(currentUser, result, idRun);
						}
						finally
						{
							gate.Release();
						}
					}));
				}

				await Task.WhenAll(tasks).ConfigureAwait(false);
			}
		}

		/// <summary>
		/// One user, with retries. A user that keeps failing is recorded and the run carries on.
		/// </summary>
		/// <param name="user">The user whose carousel is synced.</param>
		/// <param name="result">Receives the outcome, or the failure once every attempt has failed.</param>
		/// <param name="idRun">The run the audit entries belong to.</param>
		private async Task ProcessUserWithRetryAsync(ActiveAppUser user, SyncRunResult result, long idRun)
		{
			var attempts = _settings.PerUserRetryCount + 1;
			Exception lastException = null;

			for (var attempt = 1; attempt <= attempts; attempt++)
			{
				try
				{
					var context = BuildSlideSyncContext(user, idRun);
					var outcome = await _mediaCarouselBL.SyncListingSlidesAsync(context);

					// Audit is flushed per user,
					// so a run that dies half way still explains what
					// it already did to the carousels it had reached.
					if (outcome.AuditEntries.Any())
					{
						await _mediaCarouselSyncDAL.SaveAuditEntriesAsync(outcome.AuditEntries);
					}

					result.Outcomes.Add(outcome);
					return;
				}
				catch (Exception exception)
				{
					lastException = exception;
					ExceptionLogger.LogInfo(new CRMException(
						$"MediaCarouselSync: IdAppUser {user.IdAppUser} (IsAgent {user.IsAgent}) attempt {attempt} of {attempts} failed."));

					if (attempt < attempts)
					{
						await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt))).ConfigureAwait(false);
					}
				}
			}

			ExceptionLogger.LogException(new CRMException(
				$"MediaCarouselSync: IdAppUser {user.IdAppUser} (IsAgent {user.IsAgent}) failed after {attempts} attempts.",
				lastException));

			result.Failures.Add(new UserSyncFailure
			{
				IdAppUser = user.IdAppUser,
				IdWebsite = user.IdWebsite,
				IsAgent = user.IsAgent,
				ErrorMessage = lastException?.Message ?? "Unknown error"
			});
		}

		/// <summary>
		/// Everything the business layer needs to sync one carousel: whose it is and in which studio,
		/// its settings, the feed query, the configured listing-slide counts and the carousel's
		/// current slide counts.
		/// </summary>
		/// <param name="user">The user whose carousel is synced.</param>
		/// <param name="idRun">The run the audit entries belong to.</param>
		private SlideSyncContext BuildSlideSyncContext(ActiveAppUser user, long idRun)
			=> new SlideSyncContext
			{
				IdAppUser = user.IdAppUser,
				IdWebsite = user.IdWebsite,
				IsAgent = user.IsAgent,
				// USER TYPE and STUDIO are separate facts.
				// The sync never touches default-agent templates, so here they line up:
				// an agent's carousel lives in the agent studio,
				// a brokerage's in the broker studio.
				WebsiteStudio = user.IsAgent ? WebsiteStudio.AgentWebsite : WebsiteStudio.BrokerWebsite,
				AutoActivateEnabled = user.AutoActivateEnabled,
				UseMediaInRandomOrder = user.UseMediaInRandomOrder,
				ListingsQueryContext = BuildListingsQueryContext(user),
				IdRun = idRun,
				BackgroundListingSlideCount = _settings.BackgroundListingSlideCount,
				FallbackListingCount = _settings.FallbackListingCount,
				ActiveSlidesCount = user.ActiveSlidesCount,
				ListingSlidesCount = user.ListingSlidesCount
			};

		/// <summary>
		/// The feed query for a user's carousel, built from the user's row.
		/// </summary>
		/// <param name="user">The user whose feed is read.</param>
		private static ListingsQueryContext BuildListingsQueryContext(ActiveAppUser user)
			=> new ListingsQueryContext
			{
				IsAgent = user.IsAgent,
				WebsiteAccountHierarchy = user.WebsiteAccountHierarchy,
				ListingsQueryAccountFilterType = user.ListingsQueryAccountFilterType,
				PrivateListingsQueryAccountFilterType = user.PrivateListingsQueryAccountFilterType,
				ClientIdWebsite = user.ClientIdWebsite,
				CorpWebsiteAccountHierarchy = user.CorpWebsiteAccountHierarchy,
				WebsiteUrl = user.WebsiteUrl,
				IdAppUserContext = user.IdAppUserContext,
				IdAccountGroup = user.IdAccountGroup,
				IdAgent = user.IdAgent,
				ContextAccountHierarchies = user.ContextAccountHierarchies ?? new List<string>()
			};

		/// <summary>
		/// The run's final status: Succeeded when no user failed, Failed when the failure rate is
		/// above the configured threshold, PartialSuccess otherwise.
		/// </summary>
		/// <param name="result">The finished run's counters.</param>
		private string DetermineStatus(SyncRunResult result)
		{
			if (result.UsersFailed == 0)
			{
				return RunStatus.Succeeded;
			}

			return result.FailureRatePercent > _settings.FailureRateThresholdPercent
				? RunStatus.Failed
				: RunStatus.PartialSuccess;
		}

		/// <summary>
		/// Closes the run log row: final status, user counters, the modified and failed users as
		/// JSON, the top-level error and the duration. Does nothing when the row was never opened.
		/// </summary>
		/// <param name="idRun">The run log row to close; 0 when it was never opened.</param>
		/// <param name="startedAt">When the run started, in UTC.</param>
		/// <param name="status">The run's final status.</param>
		/// <param name="result">The run's counters, outcomes and failures.</param>
		/// <param name="topLevelError">The unhandled exception that ended the run, as text; null when there was none.</param>
		private async Task CompleteRunAsync(long idRun, DateTime startedAt, string status,
			SyncRunResult result, string topLevelError)
		{
			if (idRun == 0)
			{
				// The run log row was never created, so there is nothing to close off.
				return;
			}

			var completedAt = DateTime.UtcNow;

			var modifiedUsers = result.ModifiedOutcomes.Select(outcome => new
				{
					idAppUser = outcome.IdAppUser,
					idWebsite = outcome.IdWebsite,
					isAgent = outcome.IsAgent,
					removedSlideIds = outcome.RemovedSlideIds,
					removedNoImageSlideIds = outcome.RemovedNoImageSlideIds,
					autoActivatedSlideIds = outcome.AutoActivatedSlideIds,
					fallbackSlideIds = outcome.FallbackSlideIds,
					mutualExclusivitySlideIds = outcome.MutualExclusivitySlideIds,
					autoActivateReEnabled = outcome.AutoActivateReEnabled,
					alerts = outcome.Alerts
				})
				.ToList();

			var failedUsers = result.Failures.Select(failure => new
				{
					idAppUser = failure.IdAppUser,
					idWebsite = failure.IdWebsite,
					isAgent = failure.IsAgent,
					errorMessage = failure.ErrorMessage
				})
				.ToList();

			await _mediaCarouselSyncDAL.CompleteRunAsync(new ProcessingRunInfo
			{
				Id = idRun,
				StartedAt = startedAt,
				CompletedAt = completedAt,
				Status = status,
				UsersProcessed = result.UsersProcessed,
				UsersModified = result.UsersModified,
				UsersFailed = result.UsersFailed,
				UsersSkipped = result.UsersSkippedBrokerSource
				               + result.UsersSkippedDuplicateWebsite
				               + result.UsersSkippedDuplicateRow,
				ModifiedUsersJson = modifiedUsers.Any() ? JsonConvert.SerializeObject(modifiedUsers) : null,
				FailedUsersJson = failedUsers.Any() ? JsonConvert.SerializeObject(failedUsers) : null,
				ErrorMessage = topLevelError,
				DurationSeconds = (int)(completedAt - startedAt).TotalSeconds
			});
		}

		/// <summary>
		/// Logs the finished run's status and counters.
		/// </summary>
		/// <param name="idRun">The run's id.</param>
		/// <param name="status">The run's final status.</param>
		/// <param name="result">The run's counters.</param>
		private static void LogRunSummary(long idRun, string status, SyncRunResult result)
			=> ExceptionLogger.LogInfo(new CRMException(string.Join(Environment.NewLine,
				$"MediaCarouselSync: run #{idRun} finished - {status}. ",
				$"Processed {result.UsersProcessed}, ",
				$"modified {result.UsersModified}, ",
				$"failed {result.UsersFailed}. ",
				$"Removed {result.SlidesRemoved}, ",
				$"removed-no-image {result.SlidesRemovedNoImage}, ",
				$"activated {result.SlidesAutoActivated}, ",
				$"fallback {result.FallbacksApplied}, ",
				$"re-enabled {result.AutoActivateReEnabled}, ",
				$"baseline-only {result.BaselineOnlyUsers}.")));

		/// <summary>
		/// E-mails the run summary: user counts, the actions taken on carousels, the alerts and the
		/// top-level error, if any.
		/// </summary>
		/// <param name="idRun">The run's id.</param>
		/// <param name="startedAt">When the run started, in UTC.</param>
		/// <param name="status">The run's final status.</param>
		/// <param name="result">The run's counters and alerts.</param>
		/// <param name="topLevelError">The unhandled exception that ended the run, as text; null when there was none.</param>
		private async Task SendRunSummaryAsync(long idRun, DateTime startedAt, string status,
			SyncRunResult result, string topLevelError)
		{
			var subject = string.Format(EmailConstants.SummarySubjectFormat, idRun, status,
				result.HasAlerts ? EmailConstants.AnomalySubjectSuffix : string.Empty);

			var users = string.Join(Environment.NewLine,
				$"  processed                    {result.UsersProcessed}",
				$"  modified                     {result.UsersModified}",
				$"  failed                       {result.UsersFailed} ({result.FailureRatePercent:F1}%)",
				$"  skipped, brokerage listings  {result.UsersSkippedBrokerSource}",
				$"  skipped, duplicate brokerage {result.UsersSkippedDuplicateWebsite}",
				$"  skipped, duplicate row       {result.UsersSkippedDuplicateRow}"
			);

			var actions = string.Join(Environment.NewLine,
				$"  slides removed, de-listed     {result.SlidesRemoved}",
				$"  slides removed, no image     {result.SlidesRemovedNoImage}",
				$"  slides auto-activated        {result.SlidesAutoActivated}",
				$"  brokerage fallback applied  {result.FallbacksApplied}",
				$"  mutual-exclusivity cleanups  {result.MutualExclusivityCleanups}",
				$"  Auto Activate re-enabled     {result.AutoActivateReEnabled}",
				$"  carousels reshuffled         {result.CarouselsReordered}",
				$"  baseline only, first run     {result.BaselineOnlyUsers}"
			);

			await _emailNotifier.SendAsync(subject, string.Format(
				EmailConstants.SummaryBodyFormat,
				idRun,
				status,
				startedAt.ToString("yyyy-MM-dd HH:mm:ss"),
				TimeSpan.FromSeconds((int)(DateTime.UtcNow - startedAt).TotalSeconds),
				users,
				actions,
				BuildAlertsBlock(result),
				string.IsNullOrEmpty(topLevelError)
					? EmailConstants.NoTopLevelError
					: $"Top-level error:{Environment.NewLine}{topLevelError}"));
		}

		/// <summary>
		/// The alerts section of the summary e-mail: one line per alert type with its user count and
		/// up to 20 of the users.
		/// </summary>
		/// <param name="result">The run whose alerts are listed.</param>
		private static string BuildAlertsBlock(SyncRunResult result)
		{
			var alertsByType = result.GetAlertsByType();
			if (!alertsByType.Any())
			{
				return EmailConstants.NoAlerts;
			}

			return string.Join(Environment.NewLine, alertsByType
				.OrderBy(alert => alert.Key)
				.Select(alert =>
				{
					var sample = string.Join(", ", alert.Value.Take(20));
					var remainder = alert.Value.Count > 20 ? $" (+{alert.Value.Count - 20} more)" : string.Empty;
					return $"  {alert.Key} - {alert.Value.Count} user(s): {sample}{remainder}";
				}));
		}

		/// <summary>
		/// E-mails the alert that the safety guard stopped the run. A failed send is logged, not
		/// thrown.
		/// </summary>
		/// <param name="idRun">The run's id.</param>
		/// <param name="result">The run; supplies the sample size shown in the alert.</param>
		private async Task SendSafetyGuardAbortAsync(long idRun, SyncRunResult result)
		{
			try
			{
				await _emailNotifier.SendAsync(
					string.Format(EmailConstants.SafetyGuardAbortSubject, idRun),
					string.Format(EmailConstants.SafetyGuardAbortBodyFormat, idRun, result.SafetyGuardSampleSize));
			}
			catch (Exception exception)
			{
				ExceptionLogger.LogException(new CRMException(
					$"MediaCarouselSync: could not send the safety guard alert for run #{idRun}.", exception));
			}
		}
	}
}
