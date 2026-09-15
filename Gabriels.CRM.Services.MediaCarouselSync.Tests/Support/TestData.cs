using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.Services.MediaCarouselSync.BL.Entities;
using Gabriels.CRM.Services.MediaCarouselSync.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.Services.MediaCarouselSync.Tests.Support
{
	/// <summary>
	/// Builders for the objects the run orchestration works with.
	/// </summary>
	public static class TestData
	{
		public static SyncServiceSettings Settings(int maxDegreeOfParallelism = 4, int perUserRetryCount = 0,
			int failureRateThresholdPercent = 25, int safetyGuardSampleSize = 30,
			int backgroundListingSlideCount = 10, int fallbackListingCount = 10,
			int snapshotRetentionDays = 7, bool emailEnabled = true)
			=> new SyncServiceSettings
			{
				RunTimesLocal = new List<TimeSpan> { TimeSpan.FromHours(8) },
				MaxDegreeOfParallelism = maxDegreeOfParallelism,
				PerUserRetryCount = perUserRetryCount,
				FailureRateThresholdPercent = failureRateThresholdPercent,
				BackgroundListingSlideCount = backgroundListingSlideCount,
				FallbackListingCount = fallbackListingCount,
				SafetyGuardSampleSize = safetyGuardSampleSize,
				SnapshotRetentionDays = snapshotRetentionDays,
				HttpPrefix = "http://localhost:5005/",
				EmailEnabled = emailEnabled,
				EmailSmtpHost = "smtp.test",
				EmailSmtpPort = 25,
				EmailFromAddress = "sync@test",
				EmailFromName = "Sync",
				EmailToAddresses = new List<string> { "ops@test" },
				DefaultConnectionString = "Server=.;Database=CRM_Test;"
			};

		public static ActiveAppUser Agent(int idAppUser, int idWebsite = 10, bool autoActivateEnabled = true,
			int activeSlidesCount = 3, int listingSlidesCount = 3, string listingSource = null,
			bool useMediaInRandomOrder = false)
			=> new ActiveAppUser
			{
				IdAppUser = idAppUser,
				IdWebsite = idWebsite,
				IsAgent = true,
				AutoActivateEnabled = autoActivateEnabled,
				UseMediaInRandomOrder = useMediaInRandomOrder,
				ListingSource = listingSource ?? ListingSource.AgentListings,
				ActiveSlidesCount = activeSlidesCount,
				ListingSlidesCount = listingSlidesCount,
				ContextAccountHierarchies = new List<string>()
			};

		public static ActiveAppUser Broker(int idAppUser, int idWebsite = 10, bool autoActivateEnabled = false,
			int activeSlidesCount = 3, int listingSlidesCount = 3)
			=> new ActiveAppUser
			{
				IdAppUser = idAppUser,
				IdWebsite = idWebsite,
				IsAgent = false,
				AutoActivateEnabled = autoActivateEnabled,
				ListingSource = ListingSource.AgentListings,
				ActiveSlidesCount = activeSlidesCount,
				ListingSlidesCount = listingSlidesCount,
				ContextAccountHierarchies = new List<string>()
			};

		public static UserSyncOutcome Outcome(int idAppUser, bool modified = false, params string[] alerts)
		{
			var outcome = new UserSyncOutcome
			{
				IdAppUser = idAppUser,
				IdWebsite = 10,
				IsAgent = true
			};

			if (modified)
			{
				outcome.RemovedSlideIds.Add(1);
			}

			outcome.Alerts.AddRange(alerts);
			return outcome;
		}

		public static List<ListingES> Feed(params string[] idListings)
			=> idListings.Select(idListing => new ListingES
			{
				IdListing = idListing,
				Photos = new List<KeyValuePair<int, string>>
				{
					new KeyValuePair<int, string>(0, $"https://images/{idListing}.jpg")
				}
			}).ToList();
	}
}
