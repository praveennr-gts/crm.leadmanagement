using Gabriels.CRM.BusinessLayer.Deals;
using Gabriels.CRM.BusinessLayer.Deals.Processors;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Deals;
using Gabriels.CRM.DataAccessLayerContracts.Deals;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;

namespace Gabriels.CRM.BusinessLayer.Tests.Deals
{
	[TestFixture]
	public class DealsBLTest
	{
		[Test]
		public async Task Test_GetDealStatusesAsync()
		{
			//Arrange
			var dealsDAL = new Mock<IDealsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			dealsDAL.Setup(dal => dal.GetDealTypesStatusesAsync(It.IsAny<int>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(Enumerable.Empty<DealTypeInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Website = new Website {IdWebsite = 0}
				});

			var dealsBL = new DealsBL(dealsDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await dealsBL.GetDealTypesStatusesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetDealSidesSync()
		{
			//Arrange
			var dealsDal = new Mock<IDealsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			dealsDal.Setup(dal => dal.GetDealSidesAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<DealSideInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser
			{
				Website = new Website {IdWebsite = 0}
			});

			var dealsBL = new DealsBL(dealsDal.Object, applicationUserProvider.Object);

			//Act
			var result = await dealsBL.GetDealSidesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_ExceptionThrownWhileGettingDealSides()
		{
			//Arrange
			var dealsDal = new Mock<IDealsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			dealsDal.Setup(dal => dal.GetDealSidesAsync(It.IsAny<int>())).Throws<Exception>();
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser
			{
				Website = new Website { IdWebsite = 0 }
			});

			var dealsBL = new DealsBL(dealsDal.Object, applicationUserProvider.Object);

			//Act
			AsyncTestDelegate result = async () => await dealsBL.GetDealSidesAsync();

			//Assert
			Assert.ThrowsAsync<Exception>(result);
		}

		[Test]
		public async Task Test_GetDealByIdDealAsync()
		{
			//Arrange
			var dealsDAL = new Mock<IDealsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var dealCollectionProcessor = new Mock<IDealCollectionProcessor>();

			dealsDAL.Setup(dal => dal.GetDealByIdDealAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new DealInfo()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
					CurrentContext = new Context()
				});

			var dealsBL = new DealsBL(dealsDAL.Object, applicationUserProvider.Object, timeZoneBL.Object,
				dealCollectionProcessor.Object);

			//Act
			var result = await dealsBL.GetDealByIdDealAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetDealsAsync()
		{
			//Arrange
			var dealsDAL = new Mock<IDealsDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var dealCollectionProcessor = new Mock<IDealCollectionProcessor>();

			dealsDAL.Setup(dal => dal.GetDealsAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>(),
					It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<int?>(), It.IsAny<int?>(),
					It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<IEnumerable<ContactTypeInfo>>()))
				.Returns(Task.FromResult(new Tuple<IEnumerable<DealInfo>, int>(new List<DealInfo>(), It.IsAny<int>())));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
					CurrentContext = new Context()
				});

			var dealsBL = new DealsBL(dealsDAL.Object, applicationUserProvider.Object, timeZoneBL.Object,
				dealCollectionProcessor.Object);

			//Act
			var result = await dealsBL.GetDealsAsync(It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<DateTime?>(),
				It.IsAny<DateTime?>(), It.IsAny<IEnumerable<ContactType>>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}