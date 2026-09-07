namespace Gabriels.CRM.Services.MediaCarouselSync.Configuration
{
	/// <summary>
	/// Copy and templates for the run summary e-mail.
	/// </summary>
	/// <remarks>
	/// Wording lives here rather than in App.config on the "would ops change this at 3am without
	/// a developer" test - they would change the SMTP host or the recipients, not the layout.
	/// A summary is only sent when the run failed or raised alerts; a clean run stays silent.
	/// </remarks>
	public static class EmailConstants
	{
		/// <summary>Args: {0} run id, {1} status, {2} anomaly suffix.</summary>
		public const string SummarySubjectFormat = "[CRM MediaCarouselSync] Run #{0} - {1}{2}";

		public const string AnomalySubjectSuffix = " (anomalies)";

		/// <summary>
		/// Args: {0} run id, {1} status, {2} started, {3} duration, {4} users block,
		/// {5} actions block, {6} alerts block, {7} error detail.
		/// </summary>
		public const string SummaryBodyFormat =
@"Run #{0} - {1}
Started {2} UTC, took {3}.

Users
{4}

Actions
{5}

Alerts
{6}

{7}

Run log:     SELECT * FROM MediaCarouselSyncRuns WHERE Id = {0};
Audit trail: SELECT * FROM MediaCarouselSyncAudit WHERE IdRun = {0} ORDER BY IdAppUser, CreatedAtUtc;

- CRM Media Carousel Sync";

		public const string NoTopLevelError =
			"No top-level error - see FailedUsersJson on the run log row for per-user detail.";

		public const string NoAlerts = "  None.";

		/// <summary>Body used when the pre-flight safety guard stops the run.</summary>
		public const string SafetyGuardAbortSubject =
			"[CRM MediaCarouselSync] Run #{0} ABORTED - feed appears to be down";

		/// <summary>Args: {0} run id, {1} sample size.</summary>
		public const string SafetyGuardAbortBodyFormat =
@"Run #{0} was aborted before processing any user.

All {1} sampled agents returned an empty listings feed while holding active listing slides.
That pattern means the feed is unavailable rather than that every one of those agents was
delisted overnight, so the run stopped instead of deleting their carousels.

No slides were changed. The next scheduled run will proceed normally once the feed recovers.

- CRM Media Carousel Sync";
	}
}
