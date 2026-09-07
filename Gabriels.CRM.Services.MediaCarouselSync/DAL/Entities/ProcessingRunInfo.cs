using System;

namespace Gabriels.CRM.Services.MediaCarouselSync.DAL.Entities
{
	/// <summary>
	/// A row of MediaCarouselSyncRuns - one per execution of the service.
	/// </summary>
	public class ProcessingRunInfo
	{
		public long Id { get; set; }

		public DateTime StartedAt { get; set; }

		public DateTime? CompletedAt { get; set; }

		/// <summary>Running, Succeeded, PartialSuccess, Failed or Aborted.</summary>
		public string Status { get; set; }

		/// <summary>Scheduled or Manual.</summary>
		public string TriggerType { get; set; }

		public int UsersProcessed { get; set; }

		public int UsersModified { get; set; }

		public int UsersFailed { get; set; }

		/// <summary>Brokerage-listings agents plus duplicate brokerage rows.</summary>
		public int UsersSkipped { get; set; }

		/// <summary>JSON, only users whose carousel actually changed.</summary>
		public string ModifiedUsersJson { get; set; }

		/// <summary>JSON, only users that failed every attempt.</summary>
		public string FailedUsersJson { get; set; }

		public string ErrorMessage { get; set; }

		public int? DurationSeconds { get; set; }
	}
}
