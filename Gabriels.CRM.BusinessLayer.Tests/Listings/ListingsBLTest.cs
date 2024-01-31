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
using Gabriels.CRM.BusinessLayer.Listings.Getters;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.BusinessLayer.Entities.Listings;

namespace Gabriels.CRM.BusinessLayer.Tests.Listings
{
	using Gabriels.CRM.Common.Entities.Enums;

	[TestFixture]
	public class ListingsBLTest
	{

		public ListingsBL listingsBL;
		public Mock<IListingsDAL> listingsDAL;
		public Mock<IListingEnhancementDAL> listingEnhancementDAL;
		public Mock<IApplicationUserProvider> applicationUserProvider;
		public Mock<IListingESByListingESInfoGetter> listingESByListingESInfoGetter;
		public Mock<ITimeZoneBL> timeZoneBL;		
		public Mock<IConfigurationBL> configurationBL;

		[SetUp]
		public void Setup()
		{
			listingsDAL = new Mock<IListingsDAL>();
			listingEnhancementDAL = new Mock<IListingEnhancementDAL>();
			applicationUserProvider = new Mock<IApplicationUserProvider>();
			timeZoneBL = new Mock<ITimeZoneBL>();
			listingESByListingESInfoGetter = new Mock<IListingESByListingESInfoGetter>();
			configurationBL = new Mock<IConfigurationBL>();

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);
		}

		[Test]
		public void Test_DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync()
		{
			//Arrange
			listingsDAL.Setup(dal => dal.DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(It.IsAny<string>(), It.IsAny<int>())).Returns(Task.FromResult(false));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await listingsBL.DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_GetListingsSummaryAsync()
		{
			//Arrange			
			listingsDAL.Setup(dal => dal.GetListingsSummaryAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(new AccountSummaryInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.GetAccountSummaryAsync(It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetMarketPulseData_When_Data_Exists_Return_Not_Null()
		{
			//Arrange
			listingsDAL.Setup(dal => dal.GetMarketPulseDataAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(new MarketPulseDataInfo()));
			
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context(),
					Website = new Website()
				});

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.GetMarketPulseDataAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetMarketPulseData_When_Data_Is_Missing_Return_Null()
		{
			//Arrange
			listingsDAL.Setup(dal => dal.GetMarketPulseDataAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult<MarketPulseDataInfo>(null));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context(),
					Website = new Website()
				});


			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.GetMarketPulseDataAsync(It.IsAny<string>());

			//Assert
			Assert.IsNull(result);
		}

		[Test]
		public async Task Test_CreatePocketListingAsync()
		{
			//Arrange
			listingsDAL.Setup(dal => dal.CreatePocketListingAsync(It.IsAny<int>(), It.IsAny<PocketListingInfo>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context { IdAppUserContext = 1 },
					Website = new Website { IdWebsite = 1 }
				});

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.CreatePocketListingAsync(It.IsAny<PocketListing>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_UpdatePocketListingAsync()
		{
			//Arrange
			listingsDAL.Setup(dal => dal.UpdatePocketListingAsync(It.IsAny<int>(), It.IsAny<PocketListingInfo>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context { IdAppUserContext = 1 },
					Website = new Website { IdWebsite = 1 }

				});

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.UpdatePocketListingAsync(It.IsAny<PocketListing>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_DeletePocketListingAsync()
		{
			//Arrange
			listingsDAL.Setup(dal => dal.DeletePocketListingAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context { IdAppUserContext = 1 }

				});

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.DeletePocketListingAsync(It.IsAny<int>());

			//Assert
			Assert.IsTrue(result);
		}		

		[Test]
		public async Task Test_GetDailyQuickLookListingsAsync()
		{
			//Arrange
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();

			listingsDAL.Setup(dal => dal.GetDailyQuickLookListingsByRegionAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(Enumerable.Empty<string>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.GetDailyQuickLookListingsByRegionAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetListingsForDailyQuickLookAsync()
		{
			//Arrange
			listingsDAL.Setup(dal => dal.GetListingsDailyQuickLookConfigAsync(It.IsAny<int>(), It.IsAny<IEnumerable<StringValueInfo>>())).Returns(Task.FromResult<IEnumerable<ListingDailyQuickLookConfigInfo>>(new List<ListingDailyQuickLookConfigInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.GetListingsDailyQuickLookConfigAsync(It.IsAny<IEnumerable<string>>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_AddRemoveListingForDailyQuickLookAsync()
		{
			//Arrange
			listingsDAL.Setup(dal => dal.AddRemoveListingForDailyQuickLookAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.AddRemoveListingForDailyQuickLookAsync(It.IsAny<string>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_AddRemoveListingForCrossMarketingAsync()
		{
			//Arrange
			listingsDAL.Setup(dal => dal.AddRemoveListingForCrossMarketingAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<string>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.AddRemoveListingForCrossMarketingAsync(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<IEnumerable<IntValue>>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_GetListingForCrossMarketingAsync()
		{
			//Arrange
			var testValue = new CrossMarketingListingShareOptionInfo
			{
				IsSharedGlobally = 0,
				Users = new List<CrossMarketingListingShareUserInfo> { new CrossMarketingListingShareUserInfo { IdAppUser = 1, Name = "test name" } }
			};
			listingsDAL.Setup(dal => dal.GetListingForCrossMarketingAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(Enumerable.Repeat(testValue, 5)));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.GetListingForCrossMarketingAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_CheckIfCrossMarketingIsAvailableForListingAsync()
		{
			//Arrange
			listingsDAL.Setup(dal => dal.CheckIfCrossMarketingIsAvailableForListingAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(true));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.CheckIfCrossMarketingIsAvailableForListingAsync(It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_CheckIfCrossMarketingListingIsSharedAsync()
		{
			//Arrange
			listingsDAL.Setup(dal => dal.CheckIfCrossMarketingListingIsSharedAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(true));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.CheckIfCrossMarketingListingIsSharedAsync(It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetCrossMarketingListingsAsync()
		{
			//Arrange
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website { IdWebsite = 1 },
					CurrentContext = new Context
					{
						IdAppUserContext = 1,
						ContextAccounts = new List<ContextAccount> { new ContextAccount { AccountHierarchy = string.Empty} }
					}
				});
			listingsDAL.Setup(dal => dal.GetCrossMarketingListingsAsync(It.IsAny<int>())).Returns(Task.FromResult(new List<CrossMarketingListingInfo>().AsEnumerable()));
			listingsDAL.Setup(
				dal =>
					dal.GetFilteredListingsAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<int>>(), It.IsAny<ListingsQueryType>(), It.IsAny<Dictionary<string, object>>(), null, ElasticSearchType.Listings, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<ListingESInfo>, int>(new List<ListingESInfo>(), It.IsAny<int>())));

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.GetCrossMarketingListingsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UpdateCrossMarketingEBlastDateAsync()
		{
			//Arrange
			listingsDAL.Setup(dal => dal.UpdateCrossMarketingEBlastDateAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			   .Returns(new ApplicationUser
			   {
				   CurrentContext = new Context { IdAppUserContext = 1 }
			   });

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.UpdateCrossMarketingEBlastDateAsync(It.IsAny<string>(), It.IsAny<DateTime>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_GetlistingImpressionsReportDataAsync()
		{
			//Arrange
			listingsDAL.Setup(dal => dal.GetListingImpressionsReportDataAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(Task.FromResult(new Tuple<IEnumerable<ListingImpressionsInfo>, IEnumerable<ListingLeadInfo>>(new List<ListingImpressionsInfo>(), new List<ListingLeadInfo>())));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website { IdWebsite = 1 },
					CurrentContext = new Context { IdAppUserContext = 1 }
				});

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.GetListingImpressionsReportDataAsync("123-l-123123", It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetFilteredListingsAsync()
		{
			//Arrange
			listingsDAL.Setup(
				dal =>
					dal.GetFilteredListingsAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<int>>(), It.IsAny<ListingsQueryType>(), It.IsAny<Dictionary<string, object>>(), null, ElasticSearchType.Listings, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
				.Returns(
					Task.FromResult(new Tuple<IEnumerable<ListingESInfo>, int>(new List<ListingESInfo>(), It.IsAny<int>())));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website { IdWebsite = 1 },
					CurrentContext = new Context { IdAppUserContext = 1 }
				});

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.GetFilteredListingsAsync(new Dictionary<string, object>(), ListingFilterType.All, ElasticSearchType.Listings);

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetListingByIdMLSAsync()
		{
			//Arrange
			timeZoneBL.Setup(bl => bl.ConvertDateTimeToString(It.IsAny<DateTime?>(), It.IsAny<string>())).Returns(It.IsAny<string>());
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website { IdWebsite = 1 }
				});
			listingsDAL.Setup(
				dal =>
					dal.GetListingByIdMLSAsync(It.IsAny<string>(), It.IsAny<IEnumerable<int>>(), It.IsAny<ListingsQueryType>(), It.IsAny<string>(), ElasticSearchType.Listings, It.IsAny<int>(), It.IsAny<int>()))
				.Returns(
                    Task.FromResult(new Tuple<IEnumerable<ListingESInfo>, int>(new List<ListingESInfo>(), It.IsAny<int>())));
            listingESByListingESInfoGetter
				.Setup(dal => dal.GetListingES(It.IsAny<ListingESInfo>(), It.IsAny<bool>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new ListingES()));

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.GetListingByIdMLSAsync(It.IsAny<string>(), ElasticSearchType.Listings);

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetPocketListingsAsync()
		{
			//Arrange
			listingsDAL
				.Setup(dal => dal.GetPocketListingsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()))
				.Returns(Task.FromResult((Tuple<IEnumerable<PocketListingInfo>, int>) (new
					Tuple<IEnumerable<PocketListingInfo>, int>(new List<PocketListingInfo>(), 0))));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 },
				  Website = new Website { IdWebsite = 1 }
			  });

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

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
            applicationUserProvider.Setup(provider => provider.GetApplicationUser())
              .Returns(new ApplicationUser
              {
                  CurrentContext = new Context { IdAppUserContext = 1 },
				  Website = new Website { IdWebsite = 1 }
			  });


            listingsDAL.Setup(dal => dal.GetPocketListingByIdAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(new PocketListingInfo()));

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.GetPocketListingByIdAsync(It.IsAny<int>(), It.IsAny<int>());

            //Assert
            Assert.IsNotNull(result);
        }

		[Test]
		public async Task Test_GetPocketListingByIdAsync_IfIdAppUserContextIsNotPassed()
		{
			//Arrange
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 },
				  Website = new Website { IdWebsite = 1 }
			  });


			listingsDAL.Setup(dal => dal.GetPocketListingByIdAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(new PocketListingInfo()));

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.GetPocketListingByIdAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetRegionalCorporateAddressAsync()
		{
			//Arrange
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });


			listingsDAL.Setup(dal => dal.GetRegionalCorporateAddressAsync(It.IsAny<int>())).Returns(Task.FromResult(string.Empty));

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.GetRegionalCorporateAddressAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_EnhanceListingAsync()
		{
			//Arrange
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context { IdAppUserContext = 1 }
				});
			listingEnhancementDAL.Setup(dal => dal.EnhanceListingAsync(It.IsAny<string>(), It.IsAny<string>(),
					It.IsAny<IEnumerable<TypeMultimediaInfo>>(), It.IsAny<string>(), It.IsAny<int>(),
					It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			//Act
			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);
			var result = await listingsBL.EnhanceListingAsync("123-l-123123", It.IsAny<string>(),
				It.IsAny<IEnumerable<TypeMultimedia>>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_CheckIfMLSIdIsAvailableinESAsync()
		{
			//Arrange
			timeZoneBL.Setup(bl => bl.ConvertDateTimeToString(It.IsAny<DateTime?>(), It.IsAny<string>())).Returns(It.IsAny<string>());
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website { IdWebsite = 1 }
				});
			listingsDAL.Setup(
				dal =>
					dal.GetListingByIdMLSAsync(It.IsAny<string>(), It.IsAny<IEnumerable<int>>(), It.IsAny<ListingsQueryType>(), It.IsAny<string>(), ElasticSearchType.Listings, It.IsAny<int>(), It.IsAny<int>()))
				.Returns(
                    Task.FromResult(new Tuple<IEnumerable<ListingESInfo>, int>(new List<ListingESInfo>(), It.IsAny<int>())));
            listingESByListingESInfoGetter
				.Setup(dal => dal.GetListingES(It.IsAny<ListingESInfo>(), It.IsAny<bool>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new ListingES()));

			listingsBL = new ListingsBL(listingsDAL.Object, timeZoneBL.Object, applicationUserProvider.Object, configurationBL.Object, listingESByListingESInfoGetter.Object, listingEnhancementDAL.Object);

			//Act
			var result = await listingsBL.CheckIfMLSIdIsAvailableinESAsync(It.IsAny<string>(), ElasticSearchType.Listings);

			//Assert
			Assert.IsTrue(result);
		}

	}
}
