using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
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
		public async Task Test_GetApplicationUserInfoByIdAppUserAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();

			accountDAL.Setup(dal => dal.GetApplicationUserInfoByIdAppUserAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			accountDAL.Setup(dal => dal.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new WebsiteInfo()));

			accountDAL.Setup(dal => dal.GetAgentInfoByAuthenticationTokenAsync(It.IsAny<string>()))
				.Returns(Task.FromResult(new AgentInfo()));

			authBL.Setup(bl => bl.GetApplicationUserContextsAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Repeat(new Context(), 10)));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object);

			//Act
			var result = await accountBL.GetApplicationUserInfoByIdAppUserAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}


		[Test]
		public async Task Test_GetApplicationUserInfoByUsernameAndPasswordAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();

			accountDAL.Setup(dal => dal.GetApplicationUserInfoByUsernameAndPasswordAsync(It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			accountDAL.Setup(dal => dal.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new WebsiteInfo()));

			accountDAL.Setup(dal => dal.GetAgentInfoByAuthenticationTokenAsync(It.IsAny<string>()))
				.Returns(Task.FromResult(new AgentInfo()));

			authBL.Setup(bl => bl.GetApplicationUserContextsAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Repeat(new Context(), 10)));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object);

			//Act
			var result = await accountBL.GetApplicationUserInfoByUsernameAndPasswordAsync(It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetApplicationUserInfoByTokenAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();

			accountDAL.Setup(dal => dal.GetApplicationUserInfoByTokenAsync(It.IsAny<string>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			accountDAL.Setup(dal => dal.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new WebsiteInfo()));

			accountDAL.Setup(dal => dal.GetAgentInfoByAuthenticationTokenAsync(It.IsAny<string>()))
				.Returns(Task.FromResult(new AgentInfo()));

			authBL.Setup(bl => bl.GetApplicationUserContextsAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Repeat(new Context(), 10)));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object);

			//Act
			var result = await accountBL.GetApplicationUserInfoByTokenAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetApplicationUserInfoByUsernameAndPasswordAsync_ShouldReturnNull_WhenWebsiteInfo_IsMissing()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();

			accountDAL.Setup(dal => dal.GetApplicationUserInfoByUsernameAndPasswordAsync(It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			accountDAL.Setup(dal => dal.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(It.IsAny<WebsiteInfo>()));

			authBL.Setup(bl => bl.GetApplicationUserContextsAsync(It.IsAny<int>())).Returns(Task.FromResult(It.IsAny<IEnumerable<Context>>()));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object);

			//Act
			var result = await accountBL.GetApplicationUserInfoByUsernameAndPasswordAsync(It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsNull(result);
		}

		[Test]
		public async Task Test_GetAccountWebsiteInfoAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();

			accountDAL.Setup(dal => dal.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new WebsiteInfo()));

			authBL.Setup(bl => bl.GetApplicationUserContextsAsync(It.IsAny<int>())).Returns(Task.FromResult(It.IsAny<IEnumerable<Context>>()));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object);

			//Act
			var result = await accountBL.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
