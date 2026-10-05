using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Moq;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// The slide-settings form edits slides; it never puts a listing on the carousel. A listing
	/// slide is a row only while it is on the carousel, so saving one that is not is refused without
	/// a database call - in both studios - while custom and neighborhood slides are still created
	/// with IdSlide 0.
	/// </summary>
	[TestFixture]
	public class MediaCarouselSlideSettingsTest : MediaCarouselSyncTestBase
	{
		private const int IdSlideSaved = 9001;

		// A feed listing that is not on the carousel carries a stand-in IdSlide derived from its
		// listing id - QA's 815-l-815-198_rls20117791 came back as 820117791.
		private const string FeedIdListing = "815-l-815-198_rls20117791";
		private const int FeedStandInIdSlide = 820117791;

		[SetUp]
		public void Setup()
		{
			SetupMediaCarouselBL();

			agentWebsiteDAL
				.Setup(dal => dal.SetSlideSettingsAsync(It.IsAny<int>(), It.IsAny<SlideInfo>()))
				.ReturnsAsync(new[] { IdSlideSaved });
			brokerWebsiteDAL
				.Setup(dal => dal.SetSlideSettingsAsync(It.IsAny<int>(), It.IsAny<SlideInfo>()))
				.ReturnsAsync(new[] { IdSlideSaved });
		}

		[Test]
		public async Task AgentStudio_ListingNotOnCarousel_IsRefused_WithoutASave()
		{
			//Arrange
			GivenListingSlide("L-ON-CAROUSEL");
			var slide = BuildListingSlide(0, "L-NOT-ON-CAROUSEL");

			//Act
			var idSlide = await mediaCarouselBL.SetAgentWebsiteSlideSettingsAsync(BuildUser(), slide);

			//Assert
			Assert.That(idSlide, Is.EqualTo(0));
			agentWebsiteDAL.Verify(dal => dal.SetSlideSettingsAsync(It.IsAny<int>(), It.IsAny<SlideInfo>()), Times.Never());
		}

		[Test]
		public async Task AgentStudio_FeedListingStandInId_IsRefused_WithoutASave()
		{
			//Arrange
			GivenListingSlide("L-ON-CAROUSEL");
			var slide = BuildListingSlide(FeedStandInIdSlide, FeedIdListing);

			//Act - a broker on the agent studio is the default agent, as in QA's report
			var idSlide = await mediaCarouselBL.SetAgentWebsiteSlideSettingsAsync(BuildUser(isBroker: true), slide);

			//Assert
			Assert.That(idSlide, Is.EqualTo(0));
			agentWebsiteDAL.Verify(dal => dal.SetSlideSettingsAsync(It.IsAny<int>(), It.IsAny<SlideInfo>()), Times.Never());
		}

		[Test]
		public async Task AgentStudio_ListingOnCarousel_IsSaved()
		{
			//Arrange
			var idSlideOnCarousel = GivenListingSlide("L-ON-CAROUSEL");
			var slide = BuildListingSlide(idSlideOnCarousel, "L-ON-CAROUSEL");

			//Act
			var idSlide = await mediaCarouselBL.SetAgentWebsiteSlideSettingsAsync(BuildUser(), slide);

			//Assert
			Assert.That(idSlide, Is.EqualTo(IdSlideSaved));
			agentWebsiteDAL.Verify(dal => dal.SetSlideSettingsAsync(IdAppUser,
				It.Is<SlideInfo>(slideInfo => slideInfo.IdSlide == idSlideOnCarousel)), Times.Once());
		}

		[Test]
		public async Task AgentStudio_CustomSlideWithIdSlideZero_IsStillCreated()
		{
			//Arrange
			var slide = new Slide
			{
				IdSlide = 0,
				Title = "New custom slide",
				Type = CustomType,
				Active = SlideActiveFlag.Inactive
			};

			//Act
			var idSlide = await mediaCarouselBL.SetAgentWebsiteSlideSettingsAsync(BuildUser(), slide);

			//Assert
			Assert.That(idSlide, Is.EqualTo(IdSlideSaved));
			agentWebsiteDAL.Verify(dal => dal.SetSlideSettingsAsync(It.IsAny<int>(), It.IsAny<SlideInfo>()), Times.Once());
		}

		[Test]
		public async Task BrokerStudio_ListingNotOnCarousel_IsRefused_WithoutASave()
		{
			//Arrange
			var slide = BuildListingSlide(FeedStandInIdSlide, FeedIdListing);

			//Act
			var idSlide = await mediaCarouselBL.SetBrokerWebsiteSlideSettingsAsync(BuildUser(isBroker: true), slide);

			//Assert
			Assert.That(idSlide, Is.EqualTo(0));
			brokerWebsiteDAL.Verify(dal => dal.SetSlideSettingsAsync(It.IsAny<int>(), It.IsAny<SlideInfo>()), Times.Never());
		}

		[Test]
		public async Task BrokerStudio_ListingOnCarousel_IsSaved()
		{
			//Arrange
			var idSlideOnCarousel = GivenListingSlide("L-ON-CAROUSEL");
			var slide = BuildListingSlide(idSlideOnCarousel, "L-ON-CAROUSEL");

			//Act
			var idSlide = await mediaCarouselBL.SetBrokerWebsiteSlideSettingsAsync(BuildUser(isBroker: true), slide);

			//Assert
			Assert.That(idSlide, Is.EqualTo(IdSlideSaved));
			brokerWebsiteDAL.Verify(dal => dal.SetSlideSettingsAsync(IdAppUser,
				It.Is<SlideInfo>(slideInfo => slideInfo.IdSlide == idSlideOnCarousel)), Times.Once());
		}

		// ---- helpers ------------------------------------------------------------------------

		/// <summary>
		/// A listing slide as the settings form sends it.
		/// </summary>
		/// <param name="idSlide">The IdSlide the form sends: a row's id, 0, or a feed listing's stand-in id.</param>
		/// <param name="idListing">The listing the slide is for.</param>
		/// <returns>The slide to save.</returns>
		private static Slide BuildListingSlide(int idSlide, string idListing)
			=> new Slide
			{
				IdSlide = idSlide,
				IdListing = idListing,
				Title = idListing,
				Type = ListingType,
				Active = SlideActiveFlag.Active,
				VideoUrl = "https://vimeo.com/1"
			};
	}
}
