using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using System;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Listings.Getters;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;

namespace Gabriels.CRM.BusinessLayer.Tests.Listings
{
	using Gabriels.CRM.Common.Entities.Enums;

	[TestFixture]
	public class ListingsBLTest
	{
		[Test]
		public void Test_DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();

			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();

            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());
			
			listingDAL.Setup(dal => dal.DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(It.IsAny<string>(), It.IsAny<int>())).Returns(Task.FromResult(false));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await listingsBL.DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_GetListingsSummaryAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();
			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());

			listingDAL.Setup(dal => dal.GetListingsSummaryAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(new AccountSummaryInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.GetAccountSummaryAsync(It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetMarketPulseData_When_Data_Exists_Return_Not_Null()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();
			
			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());

			listingDAL.Setup(dal => dal.GetMarketPulseDataAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(new MarketPulseDataInfo()));
			
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context(),
					Website = new Website()
				});

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.GetMarketPulseDataAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetMarketPulseData_When_Data_Is_Missing_Return_Null()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();

			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());
			
			listingDAL.Setup(dal => dal.GetMarketPulseDataAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult<MarketPulseDataInfo>(null));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context(),
					Website = new Website()
				});


			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.GetMarketPulseDataAsync(It.IsAny<string>());

			//Assert
			Assert.IsNull(result);
		}

		[Test]
		public async Task Test_CreatePocketListingAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();
			
			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());
			
			listingDAL.Setup(dal => dal.CreatePocketListingAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.CreatePocketListingAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_UpdatePocketListingAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();

			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());
			
			listingDAL.Setup(dal => dal.UpdatePocketListingAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.UpdatePocketListingAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetListingExpenseCategoriesByIdWebsiteAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();
			
			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());

			listingDAL.Setup(dal => dal.GetListingExpenseCategoriesByIdWebsiteAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Empty<ListingExpenseCategoryInfo>()));

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.GetListingExpenseCategoriesByIdWebsiteAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetDailyQuickLookListingsAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();

			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());
			
			listingDAL.Setup(dal => dal.GetDailyQuickLookListingsByRegionAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(Enumerable.Empty<string>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.GetDailyQuickLookListingsByRegionAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetListingsForDailyQuickLookAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();

			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());
			
			listingDAL.Setup(dal => dal.GetListingsDailyQuickLookConfigAsync(It.IsAny<int>(), It.IsAny<IEnumerable<StringValueInfo>>())).Returns(Task.FromResult<IEnumerable<ListingDailyQuickLookConfigInfo>>(new List<ListingDailyQuickLookConfigInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);
			
			//Act
			var result = await listingsBL.GetListingsDailyQuickLookConfigAsync(It.IsAny<IEnumerable<string>>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_AddRemoveListingForDailyQuickLookAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();

			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());
			
			listingDAL.Setup(dal => dal.AddRemoveListingForDailyQuickLookAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(1));
			appUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, appUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.AddRemoveListingForDailyQuickLookAsync(It.IsAny<string>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_AddRemoveListingForCrossMarketingAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();
			
			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());

			listingDAL.Setup(dal => dal.AddRemoveListingForCrossMarketingAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<string>())).Returns(Task.FromResult(1));
			appUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, appUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.AddRemoveListingForCrossMarketingAsync(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<IEnumerable<IntValue>>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_GetListingForCrossMarketingAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();

			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());
			
			var testValue = new CrossMarketingListingShareOptionInfo
			{
				IsSharedGlobally = 0,
				Users = new List<CrossMarketingListingShareUserInfo> { new CrossMarketingListingShareUserInfo { IdAppUser = 1, Name = "test name" } }
			};
			listingDAL.Setup(dal => dal.GetListingForCrossMarketingAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(Enumerable.Repeat(testValue, 5)));
			appUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, appUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.GetListingForCrossMarketingAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_CheckIfCrossMarketingIsAvailableForListingAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();

			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());
			
			listingDAL.Setup(dal => dal.CheckIfCrossMarketingIsAvailableForListingAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(true));
			appUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, appUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.CheckIfCrossMarketingIsAvailableForListingAsync(It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_CheckIfCrossMarketingListingIsSharedAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();

			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());
			
			listingDAL.Setup(dal => dal.CheckIfCrossMarketingListingIsSharedAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(true));
			appUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, appUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.CheckIfCrossMarketingListingIsSharedAsync(It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetCrossMarketingListingsAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();

			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());
			
			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website { IdWebsite = 1 },
					CurrentContext = new Context
					{
						IdAppUserContext = 1,
						ContextAccounts = new List<ContextAccount> { new ContextAccount { AccountHierarchy = string.Empty} }
					}
				});
			listingDAL.Setup(dal => dal.GetCrossMarketingListingsAsync(It.IsAny<int>())).Returns(Task.FromResult(new List<CrossMarketingListingInfo>().AsEnumerable()));
			listingDAL.Setup(
				dal =>
					dal.GetFilteredListingsAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<int>>(), It.IsAny<ListingsQueryType>(), It.IsAny<Dictionary<string, object>>(), null, ElasticSearchType.Listings, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<ListingESInfo>, int>(new List<ListingESInfo>(), It.IsAny<int>())));
			
			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, appUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.GetCrossMarketingListingsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UpdateCrossMarketingEBlastDateAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();

			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());
			
			listingDAL.Setup(dal => dal.UpdateCrossMarketingEBlastDateAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(Task.FromResult(1));
			appUserProvider.Setup(provider => provider.GetApplicationUser())
			   .Returns(new ApplicationUser
			   {
				   CurrentContext = new Context { IdAppUserContext = 1 }
			   });

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, appUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.UpdateCrossMarketingEBlastDateAsync(It.IsAny<string>(), It.IsAny<DateTime>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_GetlistingImpressionsReportDataAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();

			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());
			
			listingDAL.Setup(dal => dal.GetlistingImpressionsReportDataAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(Task.FromResult(new Tuple<IEnumerable<ListingImpressionsInfo>, IEnumerable<ListingLeadInfo>>(new List<ListingImpressionsInfo>(), new List<ListingLeadInfo>())));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website { IdWebsite = 1 },
					CurrentContext = new Context { IdAppUserContext = 1 }
				});

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.GetListingImpressionsReportDataAsync("123-l-123123", It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetFilteredListingsAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();
			
			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());

			listingDAL.Setup(
				dal =>
					dal.GetFilteredListingsAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<int>>(), It.IsAny<ListingsQueryType>(), It.IsAny<Dictionary<string, object>>(), null, ElasticSearchType.Listings, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<ListingESInfo>, int>(new List<ListingESInfo>(), It.IsAny<int>())));
			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website { IdWebsite = 1 },
					CurrentContext = new Context { IdAppUserContext = 1 }
				});

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, appUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.GetFilteredListingsAsync(new Dictionary<string, object>(), ListingFilterType.All, ElasticSearchType.Listings);

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetListingByIdMLSAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();
			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());

			timeZoneBL.Setup(bl => bl.ConvertDateTimeToString(It.IsAny<DateTime?>(), It.IsAny<string>())).Returns(It.IsAny<string>());
			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website { IdWebsite = 1 }
				});
			listingDAL.Setup(
				dal =>
					dal.GetListingByIdMLSAsync(It.IsAny<string>(), It.IsAny<IEnumerable<int>>(), It.IsAny<ListingsQueryType>(), It.IsAny<string>(), ElasticSearchType.Listings))
				.Returns(
					Task.FromResult(new ListingESInfo()));			
			listingESByListingESInfoGetter
				.Setup(dal => dal.GetListingES(It.IsAny<ListingESInfo>(), It.IsAny<bool>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new ListingES()));

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, appUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.GetListingByIdMLSAsync(It.IsAny<string>(), ElasticSearchType.Listings);

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetPocketListingsAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();
			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
			pocketListingByPocketListingInfoGetter
				.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>()))
				.Returns(new PocketListing());

			listingDAL.Setup(dal => dal.GetPocketListingsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(),
					It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
					It.IsAny<bool>()))
				.Returns(Task.FromResult((Tuple<IEnumerable<PocketListingInfo>, IEnumerable<int>>) (new
					Tuple<IEnumerable<PocketListingInfo>, IEnumerable<int>>(new List<PocketListingInfo>(),
						new List<int>()))));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser { Website = new Website(), CurrentContext = new Context() });

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object,
				pocketListingByPocketListingInfoGetter.Object, configurationBL.Object,
				listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.GetPocketListingsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
        public async Task Test_GetPocketListingByIdAsync()
        {
            //Arrange
            var listingDAL = new Mock<IListingsDAL>();
            var timeZoneBL = new Mock<ITimeZoneBL>();
            var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();
            var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
            pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());

            applicationUserProvider.Setup(provider => provider.GetApplicationUser())
              .Returns(new ApplicationUser
              {
                  CurrentContext = new Context { IdAppUserContext = 1 }
              });


            listingDAL.Setup(dal => dal.GetPocketListingByIdAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(new PocketListingInfo()));
            
            var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

            //Act
            var result = await listingsBL.GetPocketListingByIdAsync(It.IsAny<int>());

            //Assert
            Assert.IsNotNull(result);
        }

		[Test]
		public async Task Test_GetRegionalCorporateAddressAsync()
		{
			//Arrange
			var listingDAL = new Mock<IListingsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var configurationBL = new Mock<IConfigurationBL>();
			var listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();
			var pocketListingByPocketListingInfoGetter = new Mock<IPocketListingByPocketListingInfoGetter>();
			pocketListingByPocketListingInfoGetter.Setup(getter => getter.GetPocketListing(It.IsAny<PocketListingInfo>())).Returns(new PocketListing());

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });


			listingDAL.Setup(dal => dal.GetRegionalCorporateAddressAsync(It.IsAny<int>())).Returns(Task.FromResult(string.Empty));

			var listingsBL = new ListingsBL(listingDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, pocketListingByPocketListingInfoGetter.Object, configurationBL.Object, listingESByListingESInfoGetter.Object);

			//Act
			var result = await listingsBL.GetRegionalCorporateAddressAsync();

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
