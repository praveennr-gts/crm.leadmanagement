using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HomePageTemplateInfo = Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite.HomePage.TemplateInfo;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// Agent Website Preview: only a non-agent previews, always as the logged-in user, and the
	/// IdAgent from the front end reaches the procedures untouched - they decide which agent is
	/// shown and whether it belongs to the caller's brokerage.
	/// </summary>
	[TestFixture]
	public class AgentWebsitePreviewBLTest
	{
		private const int IdAppUserLoggedIn = 2001;
		private const string IdAgent = "815-a-12345";

		private Mock<IAgentWebsitePreviewDAL> previewDAL;

		[SetUp]
		public void Setup()
		{
			previewDAL = new Mock<IAgentWebsitePreviewDAL>();
		}

		[Test]
		public async Task Agent_IsRefused_WithoutCallingTheDatabase()
		{
			//Arrange
			var previewBL = BuildPreviewBL(RecordType.Agent);

			//Act
			var template = await previewBL.GetHomePageActiveTemplateAsync(IdAgent);
			var navigation = await previewBL.GetNavigationAsync(IdAgent);
			var slides = await previewBL.GetActiveSlidesAsync(IdAgent);

			//Assert
			Assert.That(template, Is.Null);
			Assert.That(navigation, Is.Null);
			Assert.That(slides, Is.Empty);
			previewDAL.Verify(dal => dal.GetHomePageActiveTemplateAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never());
			previewDAL.Verify(dal => dal.GetNavigationAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never());
			previewDAL.Verify(dal => dal.GetActiveSlidesAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never());
		}

		[Test]
		public async Task Broker_Template_IsReadAsTheLoggedInUser_ForTheRequestedAgent()
		{
			//Arrange
			previewDAL
				.Setup(dal => dal.GetHomePageActiveTemplateAsync(It.IsAny<int>(), It.IsAny<string>()))
				.ReturnsAsync((HomePageTemplateInfo)null);
			var previewBL = BuildPreviewBL(RecordType.Broker);

			//Act
			var template = await previewBL.GetHomePageActiveTemplateAsync(IdAgent);

			//Assert
			Assert.That(template, Is.Null, "no template row - nothing to map");
			previewDAL.Verify(dal => dal.GetHomePageActiveTemplateAsync(IdAppUserLoggedIn, IdAgent), Times.Once());
		}

		[Test]
		public async Task Broker_Navigation_IsTheProcedureResult()
		{
			//Arrange
			const string currentPages = "[{\"name\":\"My Listings\"}]";
			previewDAL
				.Setup(dal => dal.GetNavigationAsync(IdAppUserLoggedIn, IdAgent))
				.ReturnsAsync(currentPages);
			var previewBL = BuildPreviewBL(RecordType.Broker);

			//Act
			var navigation = await previewBL.GetNavigationAsync(IdAgent);

			//Assert
			Assert.That(navigation, Is.EqualTo(currentPages));
		}

		[Test]
		public async Task Broker_WithoutIdAgent_PassesItOn_SoTheProcedurePreviewsTheDefaultAgent()
		{
			//Arrange
			previewDAL
				.Setup(dal => dal.GetNavigationAsync(It.IsAny<int>(), It.IsAny<string>()))
				.ReturnsAsync((string)null);
			var previewBL = BuildPreviewBL(RecordType.Broker);

			//Act
			await previewBL.GetNavigationAsync(null);

			//Assert
			previewDAL.Verify(dal => dal.GetNavigationAsync(IdAppUserLoggedIn, null), Times.Once(),
				"not refused and not replaced - the procedure turns no IdAgent into the default agent");
		}

		[Test]
		public async Task Broker_Slides_AreMapped_InTheOrderTheProcedureReturnedThem()
		{
			//Arrange
			previewDAL
				.Setup(dal => dal.GetActiveSlidesAsync(IdAppUserLoggedIn, IdAgent))
				.ReturnsAsync(new List<SlideInfo>
				{
					new SlideInfo { IdSlide = 11, IdListing = "L-1", Type = "listing", Active = "Y", OrderNo = 1 },
					new SlideInfo { IdSlide = 12, Type = "custom", Active = "Y", OrderNo = 2 }
				});
			var previewBL = BuildPreviewBL(RecordType.Broker);

			//Act
			var slides = (await previewBL.GetActiveSlidesAsync(IdAgent)).ToList();

			//Assert
			Assert.That(slides.Select(slide => slide.IdSlide), Is.EqualTo(new[] { 11, 12 }));
		}

		[Test]
		public async Task Broker_NoSlides_IsAnEmptyCarousel()
		{
			//Arrange
			previewDAL
				.Setup(dal => dal.GetActiveSlidesAsync(It.IsAny<int>(), It.IsAny<string>()))
				.ReturnsAsync(new List<SlideInfo>());
			var previewBL = BuildPreviewBL(RecordType.Broker);

			//Act
			var slides = await previewBL.GetActiveSlidesAsync(IdAgent);

			//Assert
			Assert.That(slides, Is.Empty);
		}

		// ---- helpers ------------------------------------------------------------------------

		/// <summary>
		/// The business layer as the given kind of logged-in user sees it.
		/// </summary>
		/// <param name="recordType">The logged-in user's record type.</param>
		/// <returns>The preview business layer over the mocked DAL.</returns>
		private AgentWebsitePreviewBL BuildPreviewBL(RecordType recordType)
		{
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			applicationUserProvider
				.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { IdAppUser = IdAppUserLoggedIn, RecordType = recordType });

			return new AgentWebsitePreviewBL(previewDAL.Object, applicationUserProvider.Object);
		}
	}
}
