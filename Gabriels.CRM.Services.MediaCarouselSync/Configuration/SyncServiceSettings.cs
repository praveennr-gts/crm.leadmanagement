using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;

namespace Gabriels.CRM.Services.MediaCarouselSync.Configuration
{
	/// <summary>
	/// Strongly-typed view over App.config, read once at service start.
	/// </summary>
	/// <remarks>
	/// Missing or invalid required values throw, so a misconfigured service fails at startup
	/// rather than half way through a run.
	/// The setters are internal rather than private so tests can build an instance directly
	/// instead of rewriting global configuration for every case.
	/// </remarks>
	public class SyncServiceSettings
	{
		// Scheduler
		public IReadOnlyList<TimeSpan> RunTimesLocal { get; internal set; }

		// Run behaviour
		public int MaxDegreeOfParallelism { get; internal set; }

		public int PerUserRetryCount { get; internal set; }

		public int FailureRateThresholdPercent { get; internal set; }

		// Carousel policy
		public int BackgroundListingSlideCount { get; internal set; }

		public int FallbackListingCount { get; internal set; }

		// Safety guard
		public int SafetyGuardSampleSize { get; internal set; }

		// Snapshots
		public int SnapshotRetentionDays { get; internal set; }

		// HTTP control endpoint
		public string HttpPrefix { get; internal set; }

		// E-mail
		public bool EmailEnabled { get; internal set; }

		public string EmailSmtpHost { get; internal set; }

		public int EmailSmtpPort { get; internal set; }

		public bool EmailUseStartTls { get; internal set; }

		public string EmailUsername { get; internal set; }

		public string EmailPassword { get; internal set; }

		public string EmailFromAddress { get; internal set; }

		public string EmailFromName { get; internal set; }

		public IReadOnlyList<string> EmailToAddresses { get; internal set; }

		public string DefaultConnectionString { get; internal set; }

		public static SyncServiceSettings Load()
		{
			var settings = new SyncServiceSettings
			{
				RunTimesLocal = ParseRunTimes(GetRequired("Scheduler.RunTimesLocal")),

				MaxDegreeOfParallelism = ParseInt("Sync.MaxDegreeOfParallelism", 8, 1, 64),
				PerUserRetryCount = ParseInt("Sync.PerUserRetryCount", 2, 0, 10),
				FailureRateThresholdPercent = ParseInt("Sync.FailureRateThresholdPercent", 25, 0, 100),

				BackgroundListingSlideCount = ParseInt("Carousel.BackgroundListingSlideCount", 10, 1, 100),
				FallbackListingCount = ParseInt("Carousel.FallbackListingCount", 10, 1, 100),

				SafetyGuardSampleSize = ParseInt("Safety.GuardSampleSize", 30, 1, 500),

				SnapshotRetentionDays = ParseInt("Snapshot.RetentionDays", 7, 2, 365),

				HttpPrefix = GetRequired("Http.Prefix"),

				EmailEnabled = ParseBool("Email.Enabled", true),
				EmailSmtpHost = GetOptional("Email.SmtpHost"),
				EmailSmtpPort = ParseInt("Email.SmtpPort", 587, 1, 65535),
				EmailUseStartTls = ParseBool("Email.UseStartTls", true),
				EmailUsername = GetOptional("Email.Username"),
				EmailPassword = GetOptional("Email.Password"),
				EmailFromAddress = GetOptional("Email.FromAddress"),
				EmailFromName = GetOptional("Email.FromName") ?? "CRM - Media Carousel Sync",
				EmailToAddresses = (GetOptional("Email.ToAddresses") ?? string.Empty)
					.Split(',')
					.Select(address => address.Trim())
					.Where(address => !string.IsNullOrWhiteSpace(address))
					.ToList()
			};

			if (!settings.HttpPrefix.EndsWith("/", StringComparison.Ordinal))
			{
				settings.HttpPrefix += "/";
			}

			var connectionString = ConfigurationManager.ConnectionStrings["Default"];
			if (connectionString == null || string.IsNullOrWhiteSpace(connectionString.ConnectionString))
			{
				throw new ConfigurationErrorsException("Connection string 'Default' is missing.");
			}

			settings.DefaultConnectionString = connectionString.ConnectionString;

			return settings;
		}

		private static string GetRequired(string key)
		{
			var value = ConfigurationManager.AppSettings[key];
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new ConfigurationErrorsException($"Required appSetting '{key}' is missing or empty.");
			}

			return value.Trim();
		}

		private static string GetOptional(string key)
		{
			var value = ConfigurationManager.AppSettings[key];
			return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
		}

		private static int ParseInt(string key, int defaultValue, int min, int max)
		{
			var raw = ConfigurationManager.AppSettings[key];
			if (string.IsNullOrWhiteSpace(raw))
			{
				return defaultValue;
			}

			if (!int.TryParse(raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
			{
				throw new ConfigurationErrorsException($"appSetting '{key}' is not a valid integer: '{raw}'.");
			}

			if (value < min || value > max)
			{
				throw new ConfigurationErrorsException($"appSetting '{key}' is outside [{min}, {max}]: {value}.");
			}

			return value;
		}

		private static bool ParseBool(string key, bool defaultValue)
		{
			var raw = ConfigurationManager.AppSettings[key];
			if (string.IsNullOrWhiteSpace(raw))
			{
				return defaultValue;
			}

			if (!bool.TryParse(raw.Trim(), out var value))
			{
				throw new ConfigurationErrorsException($"appSetting '{key}' is not a valid boolean: '{raw}'.");
			}

			return value;
		}

		/// <summary>
		/// Parses the CSV of local run times, e.g. "08:00, 13:15, 23:23".
		/// </summary>
		private static IReadOnlyList<TimeSpan> ParseRunTimes(string csv)
		{
			var parts = csv.Split(',')
				.Select(part => part.Trim())
				.Where(part => !string.IsNullOrWhiteSpace(part))
				.ToList();

			if (!parts.Any())
			{
				throw new ConfigurationErrorsException("appSetting 'Scheduler.RunTimesLocal' has no valid entries.");
			}

			var runTimes = new List<TimeSpan>(parts.Count);
			foreach (var part in parts)
			{
				if (!TimeSpan.TryParseExact(part, new[] { @"hh\:mm", @"h\:mm" },
					    CultureInfo.InvariantCulture, out var runTime))
				{
					throw new ConfigurationErrorsException(
						$"appSetting 'Scheduler.RunTimesLocal' contains an invalid time: '{part}'. Use HH:mm.");
				}

				if (runTime < TimeSpan.Zero || runTime >= TimeSpan.FromDays(1))
				{
					throw new ConfigurationErrorsException(
						$"appSetting 'Scheduler.RunTimesLocal' time is out of range: '{part}'.");
				}

				runTimes.Add(runTime);
			}

			return runTimes.Distinct().OrderBy(runTime => runTime).ToList();
		}
	}
}
