using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Users;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Users;
using Gabriels.CRM.DataAccessLayerContracts.Users;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Users
{
	[TestFixture]
	public class UserBLTest
	{
		[SetUp]
		public void Setup()
		{
		}

		[Test]
		public async Task Test_GetAppUserPaymentsAsync()
		{
			//Arrange
			var userDAL = new Mock<IUserDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser {});

			userDAL.Setup(dal => dal.GetAppUserRecurringPaymentsAsync(It.IsAny<int>()))
				.Returns(Task.FromResult((IEnumerable<PaymentInfo>)new List<PaymentInfo>()));

			var userBL = new UserBL(userDAL.Object, appUserProvider.Object);

			//Act
			var result = await userBL.GetAppUserRecurringPaymentsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_RegisterCityHomesUserAsync()
		{
			//Arrange
			var userDAL = new Mock<IUserDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { });

			userDAL.Setup(dal => dal.RegisterCityHomesUserAsync(It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			var userBL = new UserBL(userDAL.Object, appUserProvider.Object);

			//Act
			var result = await userBL.RegisterCityHomesUserAsync(It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_SetCityHomesUserActiveAsync()
		{
			//Arrange
			var userDAL = new Mock<IUserDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { });

			userDAL.Setup(dal => dal.SetCityHomesUserActiveAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			var userBL = new UserBL(userDAL.Object, appUserProvider.Object);

			//Act
			var result = await userBL.SetCityHomesUserActiveAsync(It.IsAny<int>());

			//Assert
			Assert.IsTrue(result);
		}
	}
}
