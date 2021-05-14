using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Users;
using Gabriels.CRM.BusinessLayer.Users;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Users;
using Gabriels.CRM.DataAccessLayerContracts.Users;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Users
{
	[TestFixture]
	public class UsersBLTests
	{
		[Test]
		public async Task Test_GetTempAuthenticationTokenAsync()
		{
			var userDAL = new Mock<IUserDAL>();
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var authorizationManager = new Mock<IAuthorizationManager>();
			
			userDAL.Setup(dal => dal.GetTempAuthenticationTokenAsync(It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult(string.Empty));
			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });
			authorizationManager.Setup(manager => manager.IsUserAuthorized(It.IsAny<string>(), It.IsAny<int?>())).Returns(true);

			var userBL = new UserBL(authorizationManager.Object, userDAL.Object, appUserProvider.Object);

			var result = await userBL.GetTempAuthenticationTokenAsync(It.IsAny<int>());

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetRenderContextAsync()
		{
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var userDAL = new Mock<IUserDAL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });
			userDAL.Setup(dal => dal.GetRenderContextAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(It.IsAny<IDictionary<string, object>>()));

			var userBL = new UserBL(userDAL.Object, appUserProvider.Object);
			var result = await userBL.GetRenderContextAsync();

			Assert.IsNull(result);
		}

		[Test]
		public async Task Test_GetSsoLoginCredentialsAsync()
		{
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var userDAL = new Mock<IUserDAL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });
			userDAL.Setup(dal => dal.GetSsoLoginCredentialsAsync(It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult(new SsoCredentialsInfo()));

			var userBL = new UserBL(userDAL.Object, appUserProvider.Object);
			var result = await userBL.GetSsoLoginCredentialsAsync(It.IsAny<SsoProvider>());

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetAgentCmsWebsiteUrlAsync()
		{
			var appUserProvider = new Mock<IApplicationUserProvider>();
			var userDAL = new Mock<IUserDAL>();

			appUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website(), CurrentContext = new Context() });
			userDAL.Setup(dal => dal.GetAgentCmsWebsiteUrlAsync(It.IsAny<string>()))
				.Returns(Task.FromResult(string.Empty));

			var userBL = new UserBL(userDAL.Object, appUserProvider.Object);
			var result = await userBL.GetAgentCmsWebsiteUrlAsync();

			Assert.IsNotNull(result);
		}
	}
}