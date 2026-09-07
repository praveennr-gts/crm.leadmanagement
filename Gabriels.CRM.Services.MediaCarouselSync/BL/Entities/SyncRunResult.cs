using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.Services.MediaCarouselSync.BL.Entities
{
	/// <summary>
	/// Everything one run did, aggregated across users. Built up from parallel tasks, then
	/// projected into the run log row and the summary e-mail.
	/// </summary>
	public class SyncRunResult
	{
		public ConcurrentBag<UserSyncOutcome> Outcomes { get; } = new ConcurrentBag<UserSyncOutcome>();

		public ConcurrentBag<UserSyncFailure> Failures { get; } = new ConcurrentBag<UserSyncFailure>();

		/// <summary>Agents configured to show brokerage listings - not this service's concern.</summary>
		public int UsersSkippedBrokerSource { get; set; }

		/// <summary>Extra broker/admin rows sharing a carousel already processed for their website.</summary>
		public int UsersSkippedDuplicateWebsite { get; set; }

		/// <summary>Repeat rows for one user - the stored procedure returns one row per context.</summary>
		public int UsersSkippedDuplicateRow { get; set; }

		/// <summary>True when the pre-flight guard stopped the run before any user was touched.</summary>
		public bool AbortedBySafetyGuard { get; set; }

		public int SafetyGuardSampleSize { get; set; }

		public int UsersProcessed => Outcomes.Count + Failures.Count;

		public int UsersModified => Outcomes.Count(outcome => outcome.WasModified);

		public int UsersFailed => Failures.Count;

		public double FailureRatePercent =>
			UsersProcessed == 0 ? 0.0 : Failures.Count * 100.0 / UsersProcessed;

		public IEnumerable<UserSyncOutcome> ModifiedOutcomes =>
			Outcomes.Where(outcome => outcome.WasModified);

		public int SlidesRemoved => Outcomes.Sum(outcome => outcome.RemovedSlideIds.Count);

		public int SlidesRemovedNoImage => Outcomes.Sum(outcome => outcome.RemovedNoImageSlideIds.Count);

		public int SlidesAutoActivated => Outcomes.Sum(outcome => outcome.AutoActivatedSlideIds.Count);

		public int FallbacksApplied => Outcomes.Count(outcome => outcome.FallbackSlideIds.Any());

		public int MutualExclusivityCleanups =>
			Outcomes.Count(outcome => outcome.MutualExclusivitySlideIds.Any());

		public int AutoActivateReEnabled => Outcomes.Count(outcome => outcome.AutoActivateReEnabled);

		public int BaselineOnlyUsers => Outcomes.Count(outcome => outcome.SnapshotBaselineOnly);

		public int CarouselsReordered => Outcomes.Count(outcome => outcome.SlidesReordered);

		/// <summary>True when any user raised an alert, whatever the run status.</summary>
		public bool HasAlerts => Outcomes.Any(outcome => outcome.Alerts.Any());

		/// <summary>Alert code to affected users, for the summary e-mail.</summary>
		public IDictionary<string, List<int>> GetAlertsByType()
		{
			var alertsByType = new Dictionary<string, List<int>>();
			foreach (var outcome in Outcomes)
			{
				foreach (var alert in outcome.Alerts.Distinct())
				{
					if (!alertsByType.TryGetValue(alert, out var idAppUsers))
					{
						idAppUsers = new List<int>();
						alertsByType.Add(alert, idAppUsers);
					}

					idAppUsers.Add(outcome.IdAppUser);
				}
			}

			return alertsByType;
		}
	}

	/// <summary>One user that threw after every retry was used up.</summary>
	public class UserSyncFailure
	{
		public int IdAppUser { get; set; }

		public int IdWebsite { get; set; }

		public bool IsAgent { get; set; }

		public string ErrorMessage { get; set; }
	}
}
