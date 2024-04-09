using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.EnterListings;
using Gabriels.CRM.BusinessLayer.Entities.Users;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.BusinessLayer.Users;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.EnterListings;
using Gabriels.CRM.DataAccessLayer.Entities.SSOUrlProvider;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.EWS;
using Gabriels.CRM.DataAccessLayerContracts.WebsiteSettings;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Account
{
	[TestFixture]
	public class AccountBLTest
	{
		[SetUp]
		public void Setup()
		{
		}

		[Test]
		public async Task Test_GetApplicationUserInfoByIdAppUserAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();			

			accountDAL.Setup(dal => dal.GetApplicationUserInfoByIdAppUserAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			accountDAL.Setup(dal => dal.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new WebsiteInfo()));

			accountDAL.Setup(dal => dal.GetAgentByIdAppUserContextAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(new AgentInfo()));

			accountDAL.Setup(dal => dal.UpdateApplicationUserInfoContextAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(false));

			authBL.Setup(bl => bl.GetApplicationUserContextsAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Repeat(new Context { IsDefault = true }, 10)));
			
			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});			

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetApplicationUserInfoByIdAppUserAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetApplicationUserInfoByEmailAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();			

			accountDAL.Setup(dal => dal.GetApplicationUserInfoByEmailAsync(It.IsAny<string>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			accountDAL.Setup(dal => dal.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new WebsiteInfo()));

			accountDAL.Setup(dal => dal.GetAgentByIdAppUserContextAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(new AgentInfo()));

			accountDAL.Setup(dal => dal.UpdateApplicationUserInfoContextAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(false));

			authBL.Setup(bl => bl.GetApplicationUserContextsAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Repeat(new Context { IsDefault = true }, 10)));

			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetApplicationUserInfoByEmailAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetApplicationUserInfoByUsernameAndPasswordAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			accountDAL.Setup(dal => dal.GetApplicationUserInfoByUsernameAndPasswordAsync(It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			accountDAL.Setup(dal => dal.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new WebsiteInfo()));

			accountDAL.Setup(dal => dal.GetAgentByIdAppUserContextAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(new AgentInfo()));

			accountDAL.Setup(dal => dal.UpdateApplicationUserInfoContextAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(false));

			authBL.Setup(bl => bl.GetApplicationUserContextsAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Repeat(new Context { IsDefault = true }, 10)));

			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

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
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			accountDAL.Setup(dal => dal.GetApplicationUserInfoByTokenAsync(It.IsAny<string>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			accountDAL.Setup(dal => dal.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new WebsiteInfo()));

			accountDAL.Setup(dal => dal.GetAgentByIdAppUserContextAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(new AgentInfo()));

			accountDAL.Setup(dal => dal.UpdateApplicationUserInfoContextAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(false));

			authBL.Setup(bl => bl.GetApplicationUserContextsAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Repeat(new Context { IsDefault = true }, 10)));

			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetApplicationUserInfoByTokenAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetAgentByIdAppUserContextAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			accountDAL.Setup(dal => dal.GetAgentByIdAppUserContextAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(new AgentInfo()));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetAgentByIdAppUserContextAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetAgentInfoByIdListingAndIdAppUserAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			accountDAL.Setup(dal => dal.GetAgentInfoByIdListingAndIdAppUserAsync(It.IsAny<string>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new AgentInfo()));

			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});


			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetAgentInfoByIdListingAndIdAppUserAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetApplicationUserInfoByUsernameAndPasswordAsync_ShouldReturnNull_WhenWebsiteInfo_IsMissing()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			accountDAL.Setup(dal => dal.GetApplicationUserInfoByUsernameAndPasswordAsync(It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			accountDAL.Setup(dal => dal.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(It.IsAny<WebsiteInfo>()));

			accountDAL.Setup(dal => dal.GetAgentByIdAppUserContextAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(new AgentInfo()));

			accountDAL.Setup(dal => dal.UpdateApplicationUserInfoContextAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(false));

			authBL.Setup(bl => bl.GetApplicationUserContextsAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Repeat(new Context { IsDefault = true }, 10)));

			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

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
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			accountDAL.Setup(dal => dal.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new WebsiteInfo()));

			authBL.Setup(bl => bl.GetApplicationUserContextsAsync(It.IsAny<int>())).Returns(Task.FromResult(It.IsAny<IEnumerable<Context>>()));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetAccountWebsiteInfoAsync(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_IsAccountDataMatchedByCurrentUser_ReturnsFalse_When_UserIsMissing()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => null);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = accountBL.IsAccountDataMatchedByCurrentContext(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsFalse(result);
		}

		[Test]
		public void Test_IsAccountDataMatchedByCurrentUser_ReturnsFalse_When_ContextIsMissing()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => appUser.Object);
			appUser.SetupGet(user => user.Contexts).Returns(() => new List<Context>());

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = accountBL.IsAccountDataMatchedByCurrentContext(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsFalse(result);
		}

		[Test]
		public void Test_IsAccountDataMatchedByCurrentUser_ReturnsFalse_When_IdAccountGroupDoesNotMatch()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var contextAccount = new Mock<ContextAccount>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			appUser.SetupGet(user => user.Contexts).Returns(() => new List<Context> { context.Object });
			context.SetupGet(ctx => ctx.ContextAccounts).Returns(() => new List<ContextAccount> { contextAccount.Object });
			contextAccount.SetupGet(ctxAcc => ctxAcc.IdAccountGroup).Returns(() => 1);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = accountBL.IsAccountDataMatchedByCurrentContext(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsFalse(result);
		}

		[Test]
		public void Test_IsAccountDataMatchedByCurrentUser_ReturnsFalse_When_IdAccountDoesNotMatch()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var contextAccount = new Mock<ContextAccount>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			appUser.SetupGet(user => user.Contexts).Returns(() => new List<Context> { context.Object });
			context.SetupGet(ctx => ctx.ContextAccounts).Returns(() => new List<ContextAccount> { contextAccount.Object });
			contextAccount.SetupGet(ctxAcc => ctxAcc.IdAccount).Returns(() => 1);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = accountBL.IsAccountDataMatchedByCurrentContext(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsFalse(result);
		}

		[Test]
		public void Test_IsAccountDataMatchedByCurrentUser_ReturnsFalse_When_IdAgentDoesNotMatch()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			appUser.SetupGet(user => user.Contexts).Returns(() => new List<Context> { context.Object });
			context.SetupGet(ctx => ctx.IdAgent).Returns(() => null);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = accountBL.IsAccountDataMatchedByCurrentContext(It.IsAny<int>(), It.IsAny<int>(), "test");

			//Assert
			Assert.IsFalse(result);
		}

		[Test]
		public void Test_IsAccountDataMatchedByCurrentUser_ReturnsTrue_When_AccountDataMatches_WithNullAgent()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var contextAccount = new Mock<ContextAccount>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			appUser.SetupGet(user => user.Contexts).Returns(() => new List<Context> { context.Object });
			context.SetupGet(ctx => ctx.ContextAccounts).Returns(() => new List<ContextAccount> { contextAccount.Object });

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = accountBL.IsAccountDataMatchedByCurrentContext(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public void Test_IsAccountDataMatchedByCurrentUser_ReturnsTrue_When_AllAccountDataMatches()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var contextAccount = new Mock<ContextAccount>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			appUser.SetupGet(user => user.Contexts).Returns(() => new List<Context> { context.Object });
			context.Setup(ctx => ctx.IdAgent).Returns(() => "test");
			context.SetupGet(ctx => ctx.ContextAccounts).Returns(() => new List<ContextAccount> { contextAccount.Object });

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = accountBL.IsAccountDataMatchedByCurrentContext(It.IsAny<int>(), It.IsAny<int>(), "test");

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public void Test_UpdateApplicationUserInfoContextAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); 
			var userBL = new Mock<IUserBL>();

			accountDAL.Setup(dal => dal.UpdateApplicationUserInfoContextAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(false));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await accountBL.UpdateApplicationUserInfoContextAsync(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

		[Test]
		public async Task Test_CanLoginAsAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser());
			accountDAL.Setup(dal => dal.CanLoginAsAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(true));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.CanLoginAsAsync(It.IsAny<int>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_UpdateApplicationUserAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();
			var encryptor = new Encryptor();
			var decryptor = new Decryptor();
			var ewsDAL = new Mock<IEWSDAL>();
			var authorizationManager = new Mock<IAuthorizationManager>();
			var websiteSettingsDAL = new Mock<IWebsiteSettingsDAL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser());
			accountDAL.Setup(dal => dal.UpdateApplicationUserAsync(It.IsAny<string>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
					It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(),
					It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(),
					It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<decimal?>(), It.IsAny<decimal?>(), It.IsAny<double?>(),
					It.IsAny<double?>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(),
					It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<bool?>(),
					It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<List<ProfileVideoInfo>>(), It.IsAny<List<ServiceAreaInfo>>(), It.IsAny<List<TestimonialInfo>>(),
					It.IsAny<List<PressInfo>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<bool>(),
					It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object,
				md5Hasher.Object, encryptor, decryptor, ewsDAL.Object, authorizationManager.Object, userBL.Object, websiteSettingsDAL.Object);

			//Act
			var result = await accountBL.UpdateApplicationUserAsync(It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

        [Test]
        public async Task Test_UpdateExchangeSyncInfoAsync()
        {
            //Arrange
            var accountDAL = new Mock<IAccountDAL>();
            var authBL = new Mock<IAuthorizationBL>();
            var appUserProvider = new Mock<IApplicationUserProvider>();
            var timezoneBL = new Mock<ITimeZoneBL>();
            var md5Hasher = new Mock<IMD5Hasher>(); 
			var userBL = new Mock<IUserBL>();
			var appUser = new Mock<ApplicationUser>();
			var oAuthSyncResponse = new Mock<OAuthSyncResponse>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser());
            accountDAL.Setup(dal => dal.UpdateApplicationUserAsync(It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<decimal?>(), It.IsAny<decimal?>(), It.IsAny<double?>(),
                    It.IsAny<double?>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(),
                    It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<bool?>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<List<ProfileVideoInfo>>(), It.IsAny<List<ServiceAreaInfo>>(), It.IsAny<List<TestimonialInfo>>(),
                    It.IsAny<List<PressInfo>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<bool>(),
					It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.FromResult(1));

            var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

            //Act
            var result = await accountBL.UpdateExchangeSyncInfoAsync(appUser.Object, oAuthSyncResponse.Object, It.IsAny<bool>());

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
        public async Task Test_UpdateGoogleSyncInfoAsync()
        {
            //Arrange
            var accountDAL = new Mock<IAccountDAL>();
            var authBL = new Mock<IAuthorizationBL>();
            var appUserProvider = new Mock<IApplicationUserProvider>();
            var timezoneBL = new Mock<ITimeZoneBL>();
            var md5Hasher = new Mock<IMD5Hasher>(); 
			var userBL = new Mock<IUserBL>();
			var appUser = new Mock<ApplicationUser>();
			var oAuthSyncResponse = new Mock<OAuthSyncResponse>();


			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser());
            accountDAL.Setup(dal => dal.UpdateApplicationUserAsync(It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<bool?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool?>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<decimal?>(), It.IsAny<decimal?>(), It.IsAny<double?>(),
                    It.IsAny<double?>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(), It.IsAny<bool>(),
                    It.IsAny<bool>(), It.IsAny<string>(), It.IsAny<bool?>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                    It.IsAny<string>(), It.IsAny<List<ProfileVideoInfo>>(), It.IsAny<List<ServiceAreaInfo>>(), It.IsAny<List<TestimonialInfo>>(),
                    It.IsAny<List<PressInfo>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<bool>(),
					It.IsAny<string>(), It.IsAny<string>()))
                .Returns(Task.FromResult(1));

            var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

            //Act
            var result = await accountBL.UpdateGoogleSyncInfoAsync(appUser.Object, oAuthSyncResponse.Object);

            //Assert
            Assert.IsTrue(result);
        }

        [Test]
		public async Task Test_SetHelpVisibility()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser());

			accountDAL.Setup(dal => dal.SetHelpVisibility(It.IsAny<int>(), It.IsAny<bool>()))
				.Returns(Task.CompletedTask);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.SetHelpVisibility(It.IsAny<bool>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetSalesPipelineInfoAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context() });
			accountDAL.Setup(dal => dal.GetSalesPipelineInfoAsync(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(Task.FromResult(new SalesPipelineInfo()));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetSalesPipelineInfoAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetRentalsPipelineInfoAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context() });
			accountDAL.Setup(dal => dal.GetRentalsPipelineInfoAsync(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(Task.FromResult(new RentalsPipelineInfo()));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetRentalsPipelineInfoAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetApplicationUsersByIdsAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context() });
			accountDAL.Setup(dal => dal.GetApplicationUsersByIdsAsync(It.IsAny<IEnumerable<IntValueInfo>>())).Returns(Task.FromResult((IEnumerable<ApplicationUserInfo>)new List<ApplicationUserInfo>()));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetApplicationUsersByIdsAsync(It.IsAny<IEnumerable<int>>());

			//Assert
			Assert.IsNotNull(result);
		}



		[Test]
		public async Task Test_GetAgentsByTeamAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context { IdAppUserContext = 1 } });
			accountDAL.Setup(dal => dal.GetAgentsByTeamAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>())).Returns(Task.FromResult(new Tuple<IEnumerable<AgentInfo>, int>(new List<AgentInfo>(), 0)));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetAgentsByTeamAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetAgentsByTeamLeaderAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() =>
					new ApplicationUser { CurrentContext = new Context { IdAppUserContext = 1 } });
			accountDAL.Setup(dal => dal.GetAgentsByTeamLeaderAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()))
				.Returns(Task.FromResult((IEnumerable<AgentInfo>)new List<AgentInfo>()));

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetAgentsByTeamLeaderAsync(It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetAgentsByAccountDataAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context { IdAppUserContext = 1 } });
			accountDAL.Setup(dal => dal.GetAgentsByAccountDataAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int?>())).Returns(Task.FromResult(new Tuple<IEnumerable<AgentInfo>, int>(new List<AgentInfo>(), 0)));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetAgentsByAccountDataAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int?>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetAgentsWithOrWithoutUserAccountsByAccountDataAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context { IdAppUserContext = 1 } });
			accountDAL.Setup(dal => dal.GetAgentsWithOrWithoutUserAccountsByAccountDataAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(Task.FromResult(new Tuple<IEnumerable<AgentInfo>, int>(new List<AgentInfo>(), 0)));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetAgentsWithOrWithoutUserAccountsByAccountDataAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetBrokerAgentsWithOrWithoutUserAccountsByAccountDataAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context { IdAppUserContext = 1 } });
			accountDAL.Setup(dal => dal.GetBrokerAgentsWithOrWithoutUserAccountsByAccountDataAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(Task.FromResult(new Tuple<IEnumerable<AgentInfo>, int>(new List<AgentInfo>(), 0)));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetBrokerAgentsWithOrWithoutUserAccountsByAccountDataAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetAgentsBySearchTermAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context { IdAppUserContext = 1 } });
			accountDAL.Setup(dal => dal.GetAgentsBySearchTermAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(Task.FromResult((IEnumerable<EnterListingsAgentInfo>)new List<EnterListingsAgentInfo>()));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetAgentsBySearchTermAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetCompanyAgentsBySearchTerm()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context { IdAppUserContext = 1 } });
			accountDAL.Setup(dal => dal.GetCompanyAgentsBySearchTermAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(Task.FromResult((IEnumerable<AgentInfo>)new List<AgentInfo>()));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetCompanyAgentsBySearchTermAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetAgentsByIdRegionAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context { IdAppUserContext = 1 } });
			accountDAL.Setup(dal => dal.GetAgentsByIdRegionAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(Task.FromResult((IEnumerable<AgentInfo>)new List<AgentInfo>()));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetAgentsByIdRegionAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetAgentsByIdRoleAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context { IdAppUserContext = 1 } });
			accountDAL.Setup(dal => dal.GetAgentsByIdRoleAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(Task.FromResult((IEnumerable<AgentInfo>)new List<AgentInfo>()));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetAgentsByIdRoleAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetAgentsDetailsByIdsAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { Website = new Website { IdWebsite = 1 } });

			accountDAL.Setup(dal => dal.GetAgentsDetailsByIdsAsync(It.IsAny<int>(), It.IsAny<IEnumerable<StringValueInfo>>())).Returns(Task.FromResult((IEnumerable<AgentInfo>)new List<AgentInfo>()));

			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetAgentsDetailsByIdsAsync(It.IsAny<IEnumerable<StringValue>>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetAgentsForReportFilterAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context { IdAppUserContext = 1 } });
			accountDAL.Setup(dal => dal.GetAgentsForReportFilterAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(Task.FromResult((IEnumerable<AgentInfo>)new List<AgentInfo>()));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetAgentsForReportFilterAsync(It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetTeamMembersByIdAppUserForListingsAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});
			accountDAL.Setup(dal => dal.GetTeamMembersByIdAppUserForListingsAsync(It.IsAny<int>())).Returns(Task.FromResult((IEnumerable<AgentInfo>)new List<AgentInfo>()));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetTeamMembersByIdAppUserForListingsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetDEClearingCenterUsersAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context { IdAppUserContext = 1 } });
			accountDAL.Setup(dal => dal.GetDEClearingCenterUsersAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int?>())).Returns(Task.FromResult(new Tuple<IEnumerable<AgentInfo>, int>(new List<AgentInfo>(), 0)));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetDEClearingCenterUsersAsync(It.IsAny<string>(), It.IsAny<int?>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetDECityRealtyUsersAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context { IdAppUserContext = 1 } });
			accountDAL.Setup(dal => dal.GetDECityRealtyUsersAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int?>())).Returns(Task.FromResult(new Tuple<IEnumerable<AgentInfo>, int>(new List<AgentInfo>(), 0)));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetDECityRealtyUsersAsync(It.IsAny<string>(), It.IsAny<int?>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetDECityRealtyAndClearingCenterUsersAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context { IdAppUserContext = 1 } });
			accountDAL.Setup(dal => dal.GetDECityRealtyAndClearingCenterUsersAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int?>())).Returns(Task.FromResult(new Tuple<IEnumerable<AgentInfo>, int>(new List<AgentInfo>(), 0)));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetDECityRealtyAndClearingCenterUsersAsync(It.IsAny<string>(), It.IsAny<int?>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_IsValidExchangeServerAccount()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();
			var exchangeServerDAL = new Mock<IEWSDAL>();
			var authorizationManager = new Mock<IAuthorizationManager>();

			exchangeServerDAL.Setup(dal => dal.ExistsInboxFolder(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, null, null, exchangeServerDAL.Object, authorizationManager.Object, userBL.Object);

			//Act
			var result = accountBL.IsValidExchangeServerAccount(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

			//AssertS
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetRegionsAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { Website = new Website { IdWebsite = 0 }, CurrentContext = new Context { IdAppUserContext = 1 } });
			accountDAL.Setup(dal => dal.GetRegionsAsync(It.IsAny<int>())).Returns(Task.FromResult((IEnumerable<RegionInfo>)new List<RegionInfo>()));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetRegionsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetUserRolesAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { Website = new Website { IdWebsite = 0 }, CurrentContext = new Context { IdAppUserContext = 1 } });
			accountDAL.Setup(dal => dal.GetUserRolesAsync(It.IsAny<int>())).Returns(Task.FromResult((IEnumerable<RoleInfo>)new List<RoleInfo>()));
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetUserRolesAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetUsersAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			accountDAL.Setup(dal => dal.GetUsersAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool?>()))
				.Returns(Task.FromResult(new Tuple<IEnumerable<UserInfo>, int>(new List<UserInfo>(), It.IsAny<int>())));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context() });

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetUsersAsync(It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool?>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UpdateBulkUserStatusAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context() });

			accountDAL.Setup(dal => dal.UpdateBulkUserStatusAsync(It.IsAny<int>(), It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(1));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.UpdateBulkUserStatusAsync(It.IsAny<IEnumerable<IntValue>>(), It.IsAny<bool>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetOfficesForReassignAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			accountDAL.Setup(dal => dal.GetUsersAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<bool?>()))
				.Returns(Task.FromResult(new Tuple<IEnumerable<UserInfo>, int>(new List<UserInfo>(), It.IsAny<int>())));

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { CurrentContext = new Context() });

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetOfficesForReassignAsync(It.IsAny<int?>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetLoginFromEmailUrl()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();
			var encryptor = new Encryptor();
			var decryptor = new Decryptor();
			var ewsDAL = new Mock<IEWSDAL>();
			var authorizationManager = new Mock<IAuthorizationManager>();

			accountDAL.Setup(dal => dal.GetApplicationUserInfoByEmailAsync(It.IsAny<string>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, encryptor, decryptor, ewsDAL.Object, authorizationManager.Object, userBL.Object);

			//Act
			var result = accountBL.GetLoginFromEmailUrl(new ApplicationUser { Website = new Website() });

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_GetAuthenticationTokenFromLoginFromEmailToken()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();
			var encryptor = new Encryptor();
			var decryptor = new Decryptor();
			var ewsDAL = new Mock<IEWSDAL>();
			var authorizationManager = new Mock<IAuthorizationManager>();

			accountDAL.Setup(dal => dal.GetApplicationUserInfoByEmailAsync(It.IsAny<string>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, encryptor, decryptor, ewsDAL.Object, authorizationManager.Object, userBL.Object);

			//Act
			var result = accountBL.GetAuthenticationTokenFromEncryptedToken("aD6n5wNAKYyy15H60fnYTo9mjvkkFPMpre5uS4oSJcY1");

			//Assert
			Assert.IsEmpty(result);
		}

		[Test]
		public void Test_IsValidLoginFromEmailToken()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();
			var encryptor = new Encryptor();
			var decryptor = new Decryptor();
			var ewsDAL = new Mock<IEWSDAL>();
			var authorizationManager = new Mock<IAuthorizationManager>();

			accountDAL.Setup(dal => dal.GetApplicationUserInfoByEmailAsync(It.IsAny<string>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new ApplicationUserInfo()));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object,
				md5Hasher.Object, encryptor, decryptor, ewsDAL.Object, authorizationManager.Object, userBL.Object);

			var url = accountBL.GetLoginFromEmailUrl(new ApplicationUser { Website = new Website() });
			//Act
			var result = accountBL.IsValidLoginFromEmailToken(url.Split(new[] { "login_with_email/" }, StringSplitOptions.RemoveEmptyEntries)[1]);

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetRegionsBySearchTermAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { Website = new Website { IdWebsite = 0 }, CurrentContext = new Context { IdAppUserContext = 1 } });
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);
			accountDAL.Setup(dal => dal.GetRegionsBySearchTermAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()))
				.Returns(Task.FromResult((IEnumerable<RegionInfo>)new List<RegionInfo>()));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetRegionsBySearchTermAsync(It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetOfficesBySearchTermAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { Website = new Website { IdWebsite = 0 }, CurrentContext = new Context { IdAppUserContext = 1 } });
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);
			accountDAL.Setup(dal => dal.GetOfficesBySearchTermAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>()))
				.Returns(Task.FromResult((IEnumerable<OfficeInfo>)new List<OfficeInfo>()));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetOfficesBySearchTermAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<int?>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetRolesBySearchTermAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { Website = new Website { IdWebsite = 0 }, CurrentContext = new Context { IdAppUserContext = 1 } });
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);
			accountDAL.Setup(dal => dal.GetRolesBySearchTermAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()))
				.Returns(Task.FromResult((IEnumerable<RoleInfo>)new List<RoleInfo>()));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetRolesBySearchTermAsync(It.IsAny<string>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetTempAuthenticationTokenAsync()
		{
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();
			var encryptor = new Encryptor();
			var decryptor = new Decryptor();
			var ewsDAL = new Mock<IEWSDAL>();
			var authorizationManager = new Mock<IAuthorizationManager>();

			accountDAL.Setup(dal => dal.GetTempAuthenticationTokenAsync(It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult(string.Empty));
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });
			authorizationManager.Setup(manager => manager.IsUserAuthorized(It.IsAny<string>(), It.IsAny<int?>())).Returns(true);

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object,
				md5Hasher.Object, encryptor, decryptor, ewsDAL.Object, authorizationManager.Object, userBL.Object);

			var result = await accountBL.GetTempAuthenticationTokenAsync(It.IsAny<int>());

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetRenderContextAsync()
		{
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var accountDAL = new Mock<IAccountDAL>();
			var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });
			accountDAL.Setup(dal => dal.GetRenderContextAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IDictionary<string, object>>(new Dictionary<string, object>()));

			var accountBL = new AccountBL(accountDAL.Object, appUserProvider.Object, userBL.Object);
			var result = await accountBL.GetRenderContextAsync();

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetSSOLoginCredentialsAsync()
		{
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var accountDAL = new Mock<IAccountDAL>();
			var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });
			accountDAL.Setup(dal => dal.GetSSOLoginCredentialsAsync(It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult(new SSOCredentialsInfo()));

			var accountBL = new AccountBL(accountDAL.Object, appUserProvider.Object, userBL.Object);
			var result = await accountBL.GetSSOLoginCredentialsAsync(It.IsAny<SSOProvider>());

			Assert.IsNotNull(result);
		}
		
		[Test]
		public async Task Test_GetAgentByIdMLSOrEmailAsync()
		{
			//Arrange
			var accountDAL = new Mock<IAccountDAL>();
			var authBL = new Mock<IAuthorizationBL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var timezoneBL = new Mock<ITimeZoneBL>();
			var md5Hasher = new Mock<IMD5Hasher>(); var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(() => new ApplicationUser { Website = new Website { IdWebsite = 0 }, CurrentContext = new Context { IdAppUserContext = 1 } });
			timezoneBL.Setup(bl => bl.ConvertToServerTimeZone(It.IsAny<DateTime>(), It.IsAny<int>())).Returns(DateTime.Now);

			accountDAL.Setup(dal => dal.GetAgentByIdMLSOrEmailAsync(It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(new AgentInfo()));

			var accountBL = new AccountBL(accountDAL.Object, authBL.Object, appUserProvider.Object, timezoneBL.Object, md5Hasher.Object, userBL.Object);

			//Act
			var result = await accountBL.GetAgentByIdMLSOrEmailAsync(It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_IsDataLinkCompletedAsync()
		{
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var accountDAL = new Mock<IAccountDAL>();
			var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });
			accountDAL.Setup(dal => dal.IsDataLinkCompletedAsync(It.IsAny<int>())).Returns(Task.FromResult(true));

			var accountBL = new AccountBL(accountDAL.Object, appUserProvider.Object, userBL.Object);
			var result = await accountBL.IsDataLinkCompletedAsync();

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_CheckIfUserEmailIsAvailableAsync()
		{
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var accountDAL = new Mock<IAccountDAL>();
			var userBL = new Mock<IUserBL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });
			accountDAL.Setup(dal => dal.CheckIfUserEmailIsAvailableAsync(It.IsAny<string>())).Returns(Task.FromResult(true));

			var accountBL = new AccountBL(accountDAL.Object, appUserProvider.Object, userBL.Object);
			var result = await accountBL.CheckIfUserEmailIsAvailableAsync(It.IsAny<string>());

			Assert.IsNotNull(result);
		}

        [Test]
        public async Task Test_GTSUserLoginAsync()
        {
            var appUserProvider = new Mock<IApplicationUserProvider>();
            var accountDAL = new Mock<IAccountDAL>();
            var userBL = new Mock<IUserBL>();

            appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });
            accountDAL.Setup(dal => dal.GTSUserLoginAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult<IEnumerable<string>>(new List<string>()));

            var accountBL = new AccountBL(accountDAL.Object, appUserProvider.Object, userBL.Object);
            var result = await accountBL.GTSUserLoginAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

            Assert.IsNotNull(result);
        }


        [Test]
        public async Task Test_GTSUserForgotPasswordAsync()
        {
            var appUserProvider = new Mock<IApplicationUserProvider>();
            var accountDAL = new Mock<IAccountDAL>();
            var userBL = new Mock<IUserBL>();

            appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });
            accountDAL.Setup(dal => dal.GTSUserForgotPasswordAsync(It.IsAny<string>(), It.IsAny<string>())).Returns(Task.FromResult<IEnumerable<string>>(new List<string>()));

            var accountBL = new AccountBL(accountDAL.Object, appUserProvider.Object, userBL.Object);
            var result = await accountBL.GTSUserForgotPasswordAsync(It.IsAny<string>(), It.IsAny<string>());

            Assert.IsNotNull(result);
        }
    }
}
