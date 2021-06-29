using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Security;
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
		public UserBL userBL;
		public Mock<IUserDAL> userDAL;
		public Mock<IApplicationUserProvider> appUserProvider;
		public Mock<IMD5Hasher> md5Hasher;

		[SetUp]
		public void Setup()
		{
			userDAL = new Mock<IUserDAL>();
			appUserProvider = new Mock<IApplicationUserProvider>();
			md5Hasher = new Mock<IMD5Hasher>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { });

			userBL = new UserBL(userDAL.Object, appUserProvider.Object, md5Hasher.Object);
		}

		[Test]
		public async Task Test_GetAppUserPaymentsAsync()
		{

			userDAL.Setup(dal => dal.GetAppUserRecurringPaymentsAsync(It.IsAny<int>()))
				.Returns(Task.FromResult((IEnumerable<PaymentInfo>)new List<PaymentInfo>()));

			//Act
			var result = await userBL.GetAppUserRecurringPaymentsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_RegisterCityHomesUserAsync()
		{
			userDAL.Setup(dal => dal.RegisterCityHomesUserAsync(It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			//Act
			var result = await userBL.RegisterCityHomesUserAsync(It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_SetCityHomesUserActiveAsync()
		{
			userDAL.Setup(dal => dal.SetCityHomesUserActiveAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			//Act
			var result = await userBL.SetCityHomesUserActiveAsync(It.IsAny<int>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_CheckAppUserIsActive()
		{
			userDAL.Setup(dal => dal.CheckAppUserIsActive(It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			//Act
			var result = await userBL.CheckAppUserIsActive(It.IsAny<int>());

			//Assert
			Assert.IsTrue(result);
		}
	}
}
