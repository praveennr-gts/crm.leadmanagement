using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Listings.ListingsES.Listing;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// The single place the sync reads raw feed fields. The image rule rests entirely on this, so
	/// a wrong answer here either publishes broken slides or deletes good ones.
	/// </summary>
	[TestFixture]
	public class ListingFeedHelperTest
	{
		[Test]
		public void Test_GetImageUrl_WhenFirstPhotoHasAValue_ReturnsIt()
		{
			//Arrange
			var listing = BuildListing("https://images/first.jpg", "https://images/second.jpg");

			//Act
			var result = ListingFeedHelper.GetImageUrl(listing);

			//Assert
			Assert.AreEqual("https://images/first.jpg", result);
		}

		[Test]
		public void Test_GetImageUrl_WhenFirstPhotoIsEmpty_ReturnsTheNextOne()
		{
			//Arrange
			var listing = BuildListing(string.Empty, "https://images/second.jpg");

			//Act
			var result = ListingFeedHelper.GetImageUrl(listing);

			//Assert
			Assert.AreEqual("https://images/second.jpg", result);
		}

		[Test]
		public void Test_GetImageUrl_WhenSinglePhoto_ReturnsIt()
		{
			//Arrange
			// The mapper used to require more than one photo before reading Photos[0], so a listing
			// with exactly one photo produced a slide with no image at all.
			var listing = BuildListing("https://images/only.jpg");

			//Act
			var result = ListingFeedHelper.GetImageUrl(listing);

			//Assert
			Assert.AreEqual("https://images/only.jpg", result);
		}

		[Test]
		public void Test_GetImageUrl_WhenNoPhotos_ReturnsEmpty()
		{
			//Arrange
			var listing = BuildListing();

			//Act
			var result = ListingFeedHelper.GetImageUrl(listing);

			//Assert
			Assert.AreEqual(string.Empty, result);
		}

		[Test]
		public void Test_GetImageUrl_WhenPhotosIsNull_ReturnsEmpty()
		{
			//Arrange
			var listing = new ListingES { IdListing = "L1", Photos = null };

			//Act
			var result = ListingFeedHelper.GetImageUrl(listing);

			//Assert
			Assert.AreEqual(string.Empty, result);
		}

		[Test]
		public void Test_GetImageUrl_WhenListingIsNull_ReturnsEmpty()
		{
			//Arrange

			//Act
			var result = ListingFeedHelper.GetImageUrl(null);

			//Assert
			Assert.AreEqual(string.Empty, result);
		}

		[Test]
		public void Test_HasImage_WhenOnlyWhitespacePhotos_ReturnsFalse()
		{
			//Arrange
			var listing = BuildListing("   ", string.Empty);

			//Act
			var result = ListingFeedHelper.HasImage(listing);

			//Assert
			Assert.IsFalse(result);
		}

		[Test]
		public void Test_HasImage_WhenAtLeastOnePhotoHasAValue_ReturnsTrue()
		{
			//Arrange
			var listing = BuildListing(string.Empty, "https://images/second.jpg");

			//Act
			var result = ListingFeedHelper.HasImage(listing);

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public void Test_GetFeedListingIds_WhenDuplicatesAndBlanks_ReturnsDistinctNonEmptyIds()
		{
			//Arrange
			var listings = new[]
			{
				new ListingES { IdListing = "L1" },
				new ListingES { IdListing = "l1" },
				new ListingES { IdListing = "  " },
				new ListingES { IdListing = null },
				new ListingES { IdListing = "L2" }
			};

			//Act
			var result = ListingFeedHelper.GetFeedListingIds(listings);

			//Assert
			Assert.AreEqual(2, result.Count);
			CollectionAssert.Contains(result, "L1");
			CollectionAssert.Contains(result, "L2");
		}

		[Test]
		public void Test_GetFeedListingIds_WhenNull_ReturnsEmptyList()
		{
			//Arrange

			//Act
			var result = ListingFeedHelper.GetFeedListingIds(null);

			//Assert
			Assert.IsEmpty(result);
		}

		[Test]
		public void Test_ToFeedIndex_WhenDuplicateIds_KeepsTheFirstAndIgnoresCase()
		{
			//Arrange
			var first = new ListingES { IdListing = "L1", Address = "first" };
			var duplicate = new ListingES { IdListing = "l1", Address = "duplicate" };

			//Act
			var result = ListingFeedHelper.ToFeedIndex(new[] { first, duplicate });

			//Assert
			Assert.AreEqual(1, result.Count);
			Assert.AreEqual("first", result["L1"].Address);
			Assert.IsTrue(result.ContainsKey("l1"));
		}

		private static ListingES BuildListing(params string[] photoUrls)
			=> new ListingES
			{
				IdListing = "L1",
				Photos = photoUrls
					.Select((url, index) => new KeyValuePair<int, string>(index, url))
					.ToList()
			};
	}
}
