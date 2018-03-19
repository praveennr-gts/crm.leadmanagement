using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Account
{
	[TestFixture]
	public class AccountBLTest
	{
		[Test]
		public async Task Test_GetApplicationUserInfo()
		{
			//Arrange
			var accountDal = new Mock<IAccountDAL>();

			accountDal.Setup(dal => dal.GetApplicationUserInfoAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			accountDal.Setup(dal => dal.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new WebsiteInfo()));

			accountDal.Setup(dal => dal.GetAgentInfoByAuthenticationTokenAsync(It.IsAny<string>()))
				.Returns(Task.FromResult(new AgentInfo()));


			var accountBL = new AccountBL(accountDal.Object);
			
			//Act
			var result = await accountBL.GetApplicationUserInfoAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetApplicationUserInfo_ShouldReturnNull_WhenWebsiteInfo_IsMissing()
		{
			//Arrange
			var accountDal = new Mock<IAccountDAL>();

			accountDal.Setup(dal => dal.GetApplicationUserInfoAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			accountDal.Setup(dal => dal.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(It.IsAny<WebsiteInfo>()));

			var accountBL = new AccountBL(accountDal.Object);

			//Act
			var result = await accountBL.GetApplicationUserInfoAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsNull(result);
		}

		[Test]
		public async Task Test_GetAccountWebsiteInfo()
		{
			//Arrange
			var accountDal = new Mock<IAccountDAL>();

			accountDal.Setup(dal => dal.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new WebsiteInfo()));

			var accountBL = new AccountBL(accountDal.Object);

			//Act
			var result = await accountBL.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
