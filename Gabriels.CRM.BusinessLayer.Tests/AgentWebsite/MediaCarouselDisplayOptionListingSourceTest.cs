using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Moq;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.AgentWebsite
{
	/// <summary>
	/// Saving the display-option form must not change the carousel's listing source.
	/// </summary>
	/// <remarks>
	/// The defect this pins down (23 Sep): DisplayOption's constructor defaults ListingSource to
	/// AgentListings, the form never sends it, and the procedure keeps the stored value only when
	/// it receives NULL - so every save switched the carousel to AgentListings. For an agent on
	/// Broker Listings that meant the picker refused brokerage activations and the next nightly
	/// sync deleted every brokerage slide; for a default-agent template it meant picks were stamped
	/// AgentSelected. The form does not own the source; setListingSource does.
	/// </remarks>
	[TestFixture]
	public class MediaCarouselDisplayOptionListingSourceTest : MediaCarouselSyncTestBase
	{
		private DisplayOptionInfo _savedByAgentStudio;
		private DisplayOptionInfo _savedByBrokerStudio;

		[SetUp]
		public void Setup()
		{
			SetupMediaCarouselBL();
			_savedByAgentStudio = null;
			_savedByBrokerStudio = null;

			agentWebsiteDAL
				.Setup(dal => dal.SetDisplayOptionAsync(It.IsAny<int>(), It.IsAny<DisplayOptionInfo>()))
				.Callback<int, DisplayOptionInfo>((idAppUser, info) => _savedByAgentStudio = info)
				.ReturnsAsync(1);
			brokerWebsiteDAL
				.Setup(dal => dal.SetDisplayOptionAsync(It.IsAny<int>(), It.IsAny<DisplayOptionInfo>()))
				.Callback<int, DisplayOptionInfo>((idAppUser, info) => _savedByBrokerStudio = info)
				.ReturnsAsync(1);
		}

		/// <summary>What the handler builds from the form: every field except ListingSource.</summary>
		private static DisplayOption FormSubmission()
			=> new DisplayOption
			{
				ActiveMedia = "all",
				Listing = "all",
				Neighborhood = "all",
				Custom = "all",
				AutoActivate = false,
				AutoUpdateListings = true,
				UseMediaInRandomOrder = true
			};

		// ---- agent website studio, agent ----

		[Test]
		public async Task Agent_OnBrokerListings_SavingTheForm_StaysOnBrokerListings()
		{
			//Arrange
			displayOption.ListingSource = ListingSource.BrokerListings;

			//Act
			var result = await mediaCarouselBL.SetAgentWebsiteDisplayOptionAsync(BuildUser(), FormSubmission());

			//Assert
			Assert.That(result, Is.True);
			Assert.That(_savedByAgentStudio.ListingSource, Is.EqualTo(ListingSource.BrokerListings));
		}

		[Test]
		public async Task Agent_OnAgentListings_SavingTheForm_StaysOnAgentListings()
		{
			//Arrange
			displayOption.ListingSource = ListingSource.AgentListings;

			//Act
			await mediaCarouselBL.SetAgentWebsiteDisplayOptionAsync(BuildUser(), FormSubmission());

			//Assert
			Assert.That(_savedByAgentStudio.ListingSource, Is.EqualTo(ListingSource.AgentListings));
		}

		[Test]
		public async Task Agent_SavingTheForm_SavesTheFormFieldsAsSent()
		{
			//Arrange
			// Carrying the stored source over must not carry anything else over with it.
			displayOption.ListingSource = ListingSource.BrokerListings;
			displayOption.UseMediaInRandomOrder = false;
			displayOption.AutoActivate = true;

			//Act
			await mediaCarouselBL.SetAgentWebsiteDisplayOptionAsync(BuildUser(), FormSubmission());

			//Assert
			Assert.That(_savedByAgentStudio.UseMediaInRandomOrder, Is.True);
			Assert.That(_savedByAgentStudio.AutoActivate, Is.False);
		}

		// ---- agent website studio, broker = the default-agent template ----

		[Test]
		public async Task DefaultAgent_SavingTheForm_IsSavedAsBrokerListings()
		{
			//Arrange
			displayOption.ListingSource = ListingSource.BrokerListings;

			//Act
			var result = await mediaCarouselBL.SetAgentWebsiteDisplayOptionAsync(BuildUser(isBroker: true), FormSubmission());

			//Assert
			Assert.That(result, Is.True);
			Assert.That(_savedByAgentStudio.ListingSource, Is.EqualTo(ListingSource.BrokerListings));
		}

		[Test]
		public async Task DefaultAgent_StoredAsAgentListings_CorrectsItselfOnTheNextSave()
		{
			//Arrange
			// A template row written by the issue before Sep 23rd.
			displayOption.ListingSource = ListingSource.AgentListings;

			//Act
			await mediaCarouselBL.SetAgentWebsiteDisplayOptionAsync(BuildUser(isBroker: true), FormSubmission());

			//Assert
			Assert.That(_savedByAgentStudio.ListingSource, Is.EqualTo(ListingSource.BrokerListings),
				"a template is brokerage-sourced by definition");
		}

		[Test]
		public async Task DefaultAgent_WithNoStoredSource_IsSavedAsBrokerListings()
		{
			//Arrange
			displayOption.ListingSource = null;

			//Act
			await mediaCarouselBL.SetAgentWebsiteDisplayOptionAsync(BuildUser(isBroker: true), FormSubmission());

			//Assert
			Assert.That(_savedByAgentStudio.ListingSource, Is.EqualTo(ListingSource.BrokerListings));
		}

		// ---- broker website studio ----

		[Test]
		public async Task BrokerWebsite_SavingTheForm_KeepsTheStoredSource()
		{
			//Arrange
			displayOption.ListingSource = ListingSource.BrokerListings;

			//Act
			var result = await mediaCarouselBL.SetBrokerWebsiteDisplayOptionAsync(BuildUser(isBroker: true), FormSubmission());

			//Assert
			Assert.That(result, Is.True);
			Assert.That(_savedByBrokerStudio.ListingSource, Is.EqualTo(ListingSource.BrokerListings));
			Assert.That(_savedByAgentStudio, Is.Null, "the brokerage website form never touches the agent studio");
		}

		// ---- regression: the one path that does change the source ----

		[Test]
		public async Task SetListingSource_StillChangesTheSource()
		{
			//Arrange
			displayOption.ListingSource = ListingSource.AgentListings;

			//Act
			var result = await mediaCarouselBL.SetListingSourceAsync(IdAppUser, ListingSource.BrokerListings, WebsiteStudio.AgentWebsite);

			//Assert
			Assert.That(result, Is.True);
			Assert.That(_savedByAgentStudio.ListingSource, Is.EqualTo(ListingSource.BrokerListings));
		}
	}
}
