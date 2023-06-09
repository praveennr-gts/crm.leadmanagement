using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.BusinessLayer.Dashboard;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Dashboard;
using Gabriels.CRM.DataAccessLayerContracts.Dashboard;
using Moq;
using NUnit.Framework;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using System.Collections.Generic;
using System;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;

namespace Gabriels.CRM.BusinessLayer.Tests.Dashboard
{
	[TestFixture]
	public class DashboardBLTest
	{
		private DashboardBL _dashboardBL;
		private Mock<IDashboardDAL> _dashboardDAL;
		private Mock<IApplicationUserProvider> _appUserProvider;
		public Mock<ApplicationUser> appUser;
		public Mock<Context> context;
		private Mock<IMD5Hasher> _md5Hasher;
		private Mock<IListingsBL> _listingsBL;

		[SetUp]
		public void Setup()
		{
			_dashboardDAL = new Mock<IDashboardDAL>();
			_appUserProvider = new Mock<IApplicationUserProvider>();
			appUser = new Mock<ApplicationUser>();
			context = new Mock<Context>();
			_md5Hasher = new Mock<IMD5Hasher>();
			_listingsBL = new Mock<IListingsBL>();

			_appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			_dashboardBL = new DashboardBL(_dashboardDAL.Object, _appUserProvider.Object, _md5Hasher.Object, _listingsBL.Object);
		}

		[Test]
		public async Task Test_GetActivityTickerCountsAsync()
		{
			_dashboardDAL.Setup(dal => dal.GetActivityTickerCountsAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<ActivityTickerInfo>(new ActivityTickerInfo()));

			_listingsBL.Setup(lbl => lbl.GetFilteredListingsAsync(It.IsAny<Dictionary<string, object>>(), It.IsAny<ListingFilterType>(), ElasticSearchType.Listings, null, It.IsAny<bool>()))
				.Returns(Task.FromResult(new Tuple<IEnumerable<ListingES>, int>(new List<ListingES>(), It.IsAny<int>())));

			//Act
			var result = await _dashboardBL.GetActivityTickerCountsAsync();

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
