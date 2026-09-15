using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.Services.MediaCarouselSync.BL;
using Gabriels.CRM.Services.MediaCarouselSync.DAL;
using Gabriels.CRM.Services.MediaCarouselSync.DAL.Entities;
using Moq;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.Tests.BL
{
	/// <summary>
	/// Mapping of the stored procedure row into the shape the run works with.
	/// </summary>
	[TestFixture]
	public class ActiveUsersBLTest
	{
		public Mock<IActiveUsersDAL> activeUsersDAL;
		public ActiveUsersBL activeUsersBL;

		[SetUp]
		public void Setup()
		{
			activeUsersDAL = new Mock<IActiveUsersDAL>();
			activeUsersBL = new ActiveUsersBL(activeUsersDAL.Object);
		}

		[Test]
		public async Task Test_GetActiveAgentsAndBrokersAsync_Always_CarriesEveryFieldThrough()
		{
			//Arrange
			GivenRows(new ActiveAppUserInfo
			{
				IdAppUser = 7,
				IdWebsite = 99,
				IsAgent = true,
				AutoActivateEnabled = true,
				UseMediaInRandomOrder = true,
				ListingSource = ListingSource.AgentListings,
				ActiveSlidesCount = 5,
				ListingSlidesCount = 4,
				IdAccountGroup = 3,
				IdAgent = "AG-1",
				IdAppUserContext = 12,
				ListingsQueryAccountFilterType = ListingsQueryType.UseAccountHierarchy,
				PrivateListingsQueryAccountFilterType = ListingsQueryType.UseAccountHierarchy,
				ClientIdWebsite = 88,
				CorpWebsiteAccountHierarchy = "corp",
				WebsiteUrl = "https://agent.test",
				WebsiteAccountHierarchy = "hierarchy"
			});

			//Act
			var result = (await activeUsersBL.GetActiveAgentsAndBrokersAsync()).Single();

			//Assert
			Assert.AreEqual(7, result.IdAppUser);
			Assert.AreEqual(99, result.IdWebsite);
			Assert.IsTrue(result.IsAgent);
			Assert.IsTrue(result.AutoActivateEnabled);
			Assert.IsTrue(result.UseMediaInRandomOrder);
			Assert.AreEqual(5, result.ActiveSlidesCount);
			Assert.AreEqual(4, result.ListingSlidesCount);
			Assert.AreEqual("AG-1", result.IdAgent);
			Assert.AreEqual(12, result.IdAppUserContext);
			Assert.AreEqual(88, result.ClientIdWebsite);
			Assert.AreEqual("https://agent.test", result.WebsiteUrl);
			Assert.AreEqual(ListingsQueryType.UseAccountHierarchy, result.ListingsQueryAccountFilterType);
			Assert.AreEqual(ListingsQueryType.UseAccountHierarchy, result.PrivateListingsQueryAccountFilterType);
		}

		[Test]
		public async Task Test_GetActiveAgentsAndBrokersAsync_WhenContextAccountsIsCsv_SplitsAndTrimsIt()
		{
			//Arrange
			GivenRows(new ActiveAppUserInfo { IdAppUser = 1, ContextAccounts = " a1 , a2,a3 " });

			//Act
			var result = (await activeUsersBL.GetActiveAgentsAndBrokersAsync()).Single();

			//Assert
			CollectionAssert.AreEqual(new[] { "a1", "a2", "a3" }, result.ContextAccountHierarchies.ToArray());
		}

		[Test]
		public async Task Test_GetActiveAgentsAndBrokersAsync_WhenContextAccountsHasBlanks_DropsThem()
		{
			//Arrange
			GivenRows(new ActiveAppUserInfo { IdAppUser = 1, ContextAccounts = "a1,,  ,a2," });

			//Act
			var result = (await activeUsersBL.GetActiveAgentsAndBrokersAsync()).Single();

			//Assert
			CollectionAssert.AreEqual(new[] { "a1", "a2" }, result.ContextAccountHierarchies.ToArray());
		}

		[Test]
		public async Task Test_GetActiveAgentsAndBrokersAsync_WhenContextAccountsIsNull_ReturnsAnEmptyList()
		{
			//Arrange
			// The listings query would otherwise be handed a null and fall over per user.
			GivenRows(new ActiveAppUserInfo { IdAppUser = 1, ContextAccounts = null });

			//Act
			var result = (await activeUsersBL.GetActiveAgentsAndBrokersAsync()).Single();

			//Assert
			Assert.IsNotNull(result.ContextAccountHierarchies);
			Assert.IsEmpty(result.ContextAccountHierarchies);
		}

		[Test]
		public async Task Test_GetActiveAgentsAndBrokersAsync_WhenListingSourceIsBrokerListings_KeepsIt()
		{
			//Arrange
			GivenRows(new ActiveAppUserInfo { IdAppUser = 1, ListingSource = "brokerlistings" });

			//Act
			var result = (await activeUsersBL.GetActiveAgentsAndBrokersAsync()).Single();

			//Assert
			Assert.AreEqual(ListingSource.BrokerListings, result.ListingSource);
		}

		[Test]
		public async Task Test_GetActiveAgentsAndBrokersAsync_WhenListingSourceIsUnknown_FallsBackToAgentListings()
		{
			//Arrange
			// Anything unrecognised must not silently drive a carousel from the wrong feed. Agent
			// listings is the safe reading: an agent with none simply gets nothing activated.
			GivenRows(
				new ActiveAppUserInfo { IdAppUser = 1, ListingSource = null },
				new ActiveAppUserInfo { IdAppUser = 2, ListingSource = string.Empty },
				new ActiveAppUserInfo { IdAppUser = 3, ListingSource = "something-else" });

			//Act
			var result = await activeUsersBL.GetActiveAgentsAndBrokersAsync();

			//Assert
			Assert.IsTrue(result.All(user => user.ListingSource == ListingSource.AgentListings));
		}

		[Test]
		public async Task Test_GetActiveAgentsAndBrokersAsync_WhenNoRows_ReturnsEmpty()
		{
			//Arrange
			GivenRows();

			//Act
			var result = await activeUsersBL.GetActiveAgentsAndBrokersAsync();

			//Assert
			Assert.IsEmpty(result);
		}

		private void GivenRows(params ActiveAppUserInfo[] rows)
			=> activeUsersDAL
				.Setup(dal => dal.GetActiveAgentsAndBrokersAsync())
				.ReturnsAsync(rows.ToList());
	}
}
