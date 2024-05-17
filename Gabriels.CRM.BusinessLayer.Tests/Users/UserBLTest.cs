using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.BusinessLayer.Users;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Users;
using Gabriels.CRM.DataAccessLayerContracts.Users;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Users
{
	[TestFixture]
	public class UserBLTest
	{
		private UserBL _userBL;
		private Mock<IUserDAL> _userDAL;
		private Mock<IApplicationUserProvider> _appUserProvider;
		private Mock<IMD5Hasher> _md5Hasher;

		[SetUp]
		public void Setup()
		{
			_userDAL = new Mock<IUserDAL>();
			_appUserProvider = new Mock<IApplicationUserProvider>();
			_md5Hasher = new Mock<IMD5Hasher>();

			_appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser());

			_userBL = new UserBL(_userDAL.Object, _appUserProvider.Object, _md5Hasher.Object);
		}

		[Test]
		public async Task Test_GetAppUserRecurringPaymentsAsync()
		{
			_userDAL.Setup(dal => dal.GetAppUserRecurringPaymentsAsync(It.IsAny<int>()))
				.Returns(Task.FromResult((IEnumerable<PaymentInfo>) new List<PaymentInfo>()));

			//Act
			var result = await _userBL.GetAppUserRecurringPaymentsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetMyActiveSubscriptionsAsync()
		{
			_userDAL.Setup(dal => dal.GetMyActiveSubscriptionsAsync(It.IsAny<int>()))
				.Returns(Task.FromResult((IEnumerable<PaymentInfo>) new List<PaymentInfo>()));

			//Act
			var result = await _userBL.GetMyActiveSubscriptionsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_RegisterCityHomesUserAsync()
		{
			_userDAL.Setup(dal => dal.RegisterCityHomesUserAsync(It.IsAny<string>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<string>(), It.IsAny<List<ServiceAreaInfo>>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			//Act
			var result = await _userBL.RegisterCityHomesUserAsync(It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<string>(), It.IsAny<List<ServiceArea>>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_SetCityHomesUserActiveAsync()
		{
			_userDAL.Setup(dal => dal.SetCityHomesUserActiveAsync(It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));

			//Act
			var result = await _userBL.SetCityHomesUserActiveAsync(It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_CheckAppUserIsActive()
		{
			_userDAL.Setup(dal => dal.CheckAppUserIsActive(It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			//Act
			var result = await _userBL.CheckAppUserIsActive(It.IsAny<int>());

			//Assert
			Assert.IsTrue(result);
		}

        [Test]
        public async Task Test_IsDisplayFeedbackModelByProductAsync()
        {
            _userDAL.Setup(dal => dal.IsDisplayFeedbackModelByProductAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.FromResult(true));

            //Act
            var result = await _userBL.IsDisplayFeedbackModelByProductAsync(It.IsAny<int>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_SaveFeedbackAsync()
        {
            _userDAL.Setup(dal => dal.SaveFeedbackAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.FromResult(1));

            //Act
            var result = await _userBL.SaveFeedbackAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>());

            //Assert
            Assert.IsTrue(result);
        }
    }
}
