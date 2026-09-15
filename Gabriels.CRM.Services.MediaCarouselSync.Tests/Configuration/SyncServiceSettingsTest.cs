using Gabriels.CRM.Services.MediaCarouselSync.Configuration;
using Gabriels.CRM.Services.MediaCarouselSync.Tests.Support;
using NUnit.Framework;
using System;
using System.Configuration;
using System.Linq;

namespace Gabriels.CRM.Services.MediaCarouselSync.Tests.Configuration
{
	/// <summary>
	/// Configuration parsing. A misconfigured service should refuse to start rather than discover
	/// the problem half way through a run, so most of these assert that Load throws.
	/// </summary>
	[TestFixture]
	public class SyncServiceSettingsTest
	{
		[Test]
		public void Test_Load_WhenOnlyRequiredKeysArePresent_UsesTheDefaults()
		{
			//Arrange
			using (new AppSettingsScope())
			{
				//Act
				var settings = SyncServiceSettings.Load();

				//Assert
				Assert.AreEqual(8, settings.MaxDegreeOfParallelism);
				Assert.AreEqual(2, settings.PerUserRetryCount);
				Assert.AreEqual(25, settings.FailureRateThresholdPercent);
				Assert.AreEqual(10, settings.BackgroundListingSlideCount);
				Assert.AreEqual(10, settings.FallbackListingCount);
				Assert.AreEqual(30, settings.SafetyGuardSampleSize);
				Assert.AreEqual(7, settings.SnapshotRetentionDays);
				Assert.IsTrue(settings.EmailEnabled);
			}
		}

		[Test]
		public void Test_Load_WhenValuesAreSupplied_ReadsThem()
		{
			//Arrange
			using (new AppSettingsScope()
				.With("Sync.MaxDegreeOfParallelism", "16")
				.With("Carousel.BackgroundListingSlideCount", "5")
				.With("Safety.GuardSampleSize", "50")
				.With("Email.Enabled", "false")
				.With("Email.ToAddresses", " ops@test , dev@test "))
			{
				//Act
				var settings = SyncServiceSettings.Load();

				//Assert
				Assert.AreEqual(16, settings.MaxDegreeOfParallelism);
				Assert.AreEqual(5, settings.BackgroundListingSlideCount);
				Assert.AreEqual(50, settings.SafetyGuardSampleSize);
				Assert.IsFalse(settings.EmailEnabled);
				CollectionAssert.AreEqual(new[] { "ops@test", "dev@test" }, settings.EmailToAddresses.ToArray());
			}
		}

		[Test]
		public void Test_Load_WhenRunTimesHaveSeveralEntries_ParsesSortsAndDeduplicatesThem()
		{
			//Arrange
			using (new AppSettingsScope().With("Scheduler.RunTimesLocal", " 23:23 ,08:00, 13:15,08:00 "))
			{
				//Act
				var settings = SyncServiceSettings.Load();

				//Assert
				CollectionAssert.AreEqual(
					new[] { TimeSpan.Parse("08:00"), TimeSpan.Parse("13:15"), TimeSpan.Parse("23:23") },
					settings.RunTimesLocal.ToArray());
			}
		}

		[Test]
		public void Test_Load_WhenRunTimesAreMissing_Throws()
		{
			//Arrange
			using (new AppSettingsScope().Without("Scheduler.RunTimesLocal"))
			{
				//Act

				//Assert
				Assert.Throws<ConfigurationErrorsException>(() => SyncServiceSettings.Load());
			}
		}

		[Test]
		public void Test_Load_WhenARunTimeIsMalformed_Throws()
		{
			//Arrange
			using (new AppSettingsScope().With("Scheduler.RunTimesLocal", "08:00, half past nine"))
			{
				//Act

				//Assert
				Assert.Throws<ConfigurationErrorsException>(() => SyncServiceSettings.Load());
			}
		}

		[Test]
		public void Test_Load_WhenRunTimesAreAllBlank_Throws()
		{
			//Arrange
			using (new AppSettingsScope().With("Scheduler.RunTimesLocal", " , , "))
			{
				//Act

				//Assert
				Assert.Throws<ConfigurationErrorsException>(() => SyncServiceSettings.Load());
			}
		}

		[Test]
		public void Test_Load_WhenAnIntegerIsNotANumber_Throws()
		{
			//Arrange
			using (new AppSettingsScope().With("Sync.MaxDegreeOfParallelism", "lots"))
			{
				//Act

				//Assert
				Assert.Throws<ConfigurationErrorsException>(() => SyncServiceSettings.Load());
			}
		}

		[Test]
		public void Test_Load_WhenAnIntegerIsOutOfRange_Throws()
		{
			//Arrange
			// 500 threads against Elasticsearch and SQL is not a configuration, it is an outage.
			using (new AppSettingsScope().With("Sync.MaxDegreeOfParallelism", "500"))
			{
				//Act

				//Assert
				Assert.Throws<ConfigurationErrorsException>(() => SyncServiceSettings.Load());
			}
		}

		[Test]
		public void Test_Load_WhenABooleanIsNotABoolean_Throws()
		{
			//Arrange
			using (new AppSettingsScope().With("Email.Enabled", "yes please"))
			{
				//Act

				//Assert
				Assert.Throws<ConfigurationErrorsException>(() => SyncServiceSettings.Load());
			}
		}

		[Test]
		public void Test_Load_WhenTheHttpPrefixHasNoTrailingSlash_AddsOne()
		{
			//Arrange
			// HttpListener refuses a prefix without one.
			using (new AppSettingsScope().With("Http.Prefix", "http://localhost:6006"))
			{
				//Act
				var settings = SyncServiceSettings.Load();

				//Assert
				Assert.AreEqual("http://localhost:6006/", settings.HttpPrefix);
			}
		}

		[Test]
		public void Test_Load_WhenTheHttpPrefixIsMissing_Throws()
		{
			//Arrange
			using (new AppSettingsScope().Without("Http.Prefix"))
			{
				//Act

				//Assert
				Assert.Throws<ConfigurationErrorsException>(() => SyncServiceSettings.Load());
			}
		}

		[Test]
		public void Test_Load_WhenNoRecipientsAreConfigured_ReturnsAnEmptyListRatherThanNull()
		{
			//Arrange
			using (new AppSettingsScope().Without("Email.ToAddresses"))
			{
				//Act
				var settings = SyncServiceSettings.Load();

				//Assert
				Assert.IsNotNull(settings.EmailToAddresses);
				Assert.IsEmpty(settings.EmailToAddresses);
			}
		}

		[Test]
		public void Test_Load_Always_ReadsTheConnectionString()
		{
			//Arrange
			using (new AppSettingsScope())
			{
				//Act
				var settings = SyncServiceSettings.Load();

				//Assert
				StringAssert.Contains("CRM_Test", settings.DefaultConnectionString);
			}
		}
	}
}
