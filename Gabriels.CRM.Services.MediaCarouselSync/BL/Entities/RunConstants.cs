namespace Gabriels.CRM.Services.MediaCarouselSync.BL.Entities
{
	/// <summary>Status values written to MediaCarouselSyncRuns.Status.</summary>
	public static class RunStatus
	{
		public const string Running = "Running";

		public const string Succeeded = "Succeeded";

		public const string PartialSuccess = "PartialSuccess";

		public const string Failed = "Failed";

		/// <summary>Stopped by the pre-flight safety guard; no user was processed.</summary>
		public const string Aborted = "Aborted";
	}

	/// <summary>What started a run.</summary>
	public static class TriggerTypes
	{
		public const string Scheduled = "Scheduled";

		public const string Manual = "Manual";
	}
}
