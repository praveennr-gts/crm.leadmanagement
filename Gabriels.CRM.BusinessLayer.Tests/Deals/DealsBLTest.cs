using Gabriels.CRM.BusinessLayer.Deals;
using Gabriels.CRM.BusinessLayer.Deals.Processors;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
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
		public DealsBL dealsBL;
		public Mock<IDealsDAL> dealsDAL;
		public Mock<IApplicationUserProvider> applicationUserProvider;
		public Mock<ApplicationUser> appUser;
		public Mock<Context> context;
		public Mock<ITimeZoneBL> timeZoneBL;
		public Mock<IDealCollectionProcessor> dealCollectionProcessor;

		[SetUp]
		public void Setup()
		{
			dealsDAL = new Mock<IDealsDAL>();
			applicationUserProvider = new Mock<IApplicationUserProvider>();
			appUser = new Mock<ApplicationUser>();
			context = new Mock<Context>();
			timeZoneBL = new Mock<ITimeZoneBL>();
			dealCollectionProcessor = new Mock<IDealCollectionProcessor>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			dealsBL = new DealsBL(dealsDAL.Object, applicationUserProvider.Object, timeZoneBL.Object, dealCollectionProcessor.Object);
		}

		[Test]
		public async Task Test_GetDealStatusesAsync()
		{
			//Arrange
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
			dealsDAL.Setup(dal => dal.GetDealSidesAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<DealSideInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser
			{
				Website = new Website {IdWebsite = 0}
			});

			var dealsBL = new DealsBL(dealsDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await dealsBL.GetDealSidesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_ExceptionThrownWhileGettingDealSides()
		{
			//Arrange
			dealsDAL.Setup(dal => dal.GetDealSidesAsync(It.IsAny<int>())).Throws<Exception>();
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser
			{
				Website = new Website { IdWebsite = 0 }
			});

			var dealsBL = new DealsBL(dealsDAL.Object, applicationUserProvider.Object);

			//Act
			AsyncTestDelegate result = async () => await dealsBL.GetDealSidesAsync();

			//Assert
			Assert.ThrowsAsync<Exception>(result);
		}

		[Test]
		public async Task Test_GetDealByIdDealAsync()
		{
			//Arrange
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

		[Test]
		public async Task Test_AddDealAsync()
		{
			//Arrange
			dealsDAL.Setup(dal => dal.AddDealAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(),
					It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<double>(), It.IsAny<string>(), It.IsAny<double>(), It.IsAny<DateTime?>(),
					It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<IEnumerable<StringValueInfo>>(), It.IsAny<IEnumerable<StringValueInfo>>(), It.IsAny<int?>(),
					It.IsAny<double?>(), It.IsAny<decimal?>(), It.IsAny<double?>(), It.IsAny<double?>(), It.IsAny<DateTime?>()))
				.Returns(Task.FromResult<int>(1));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
					CurrentContext = new Context()
				});

			var dealsBL = new DealsBL(dealsDAL.Object, applicationUserProvider.Object, timeZoneBL.Object,
				dealCollectionProcessor.Object);

			//Act
			var result = await dealsBL.AddDealAsync(It.IsAny<int>(), It.IsAny<int>(),
					It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<double>(), It.IsAny<string>(), It.IsAny<double>(), It.IsAny<DateTime?>(),
					It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<List<StringValue>>(), It.IsAny<List<StringValue>>(), It.IsAny<int?>(),
					It.IsAny<double?>(), It.IsAny<decimal?>(), It.IsAny<double?>(), It.IsAny<double?>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UpdateDealAsync()
		{
			//Arrange
			dealsDAL.Setup(dal => dal.UpdateDealAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<double?>(),
					It.IsAny<double?>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<IEnumerable<StringValueInfo>>(), 
					It.IsAny<IEnumerable<StringValueInfo>>(), It.IsAny<double?>(), It.IsAny<double?>(), It.IsAny<int?>(), It.IsAny<DateTime?>(), 
					It.IsAny<double?>(), It.IsAny<decimal?>()))
				.Returns(Task.FromResult<int>(1));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
					CurrentContext = new Context()
				});

			var dealsBL = new DealsBL(dealsDAL.Object, applicationUserProvider.Object, timeZoneBL.Object,
				dealCollectionProcessor.Object);

			//Act
			var result = await dealsBL.UpdateDealAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<double?>(),
					It.IsAny<double?>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<int>(), It.IsAny<List<StringValue>>(),
					It.IsAny<List<StringValue>>(), It.IsAny<double?>(), It.IsAny<double?>(), It.IsAny<int?>(), It.IsAny<string>(),
					It.IsAny<double?>(), It.IsAny<decimal?>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}