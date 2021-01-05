using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.EWS;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Account
{
	[TestFixture]
	public class AccountUrlBLTest
	{
		[SetUp]
		public void Setup()
		{
		}

		[Test]
		public async Task Test_GetLoginPingUrl()
		{
			//Arrange
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Token = String.Empty,
					Website = new Website { VelocityWebsiteUrl = String.Empty }
				});

			var accountUrlBL = new AccountUrlBL(appUserProvider.Object);

			//Act
			var result = accountUrlBL.GetLoginPingUrl();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetLoginAuthenticateUrl()
		{
			//Arrange
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Token = String.Empty,
					Website = new Website { VelocityWebsiteUrl = String.Empty }
				});

			var accountUrlBL = new AccountUrlBL(appUserProvider.Object);

			//Act
			var result = accountUrlBL.GetLoginAuthenticateUrl();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetLogoutUrl()
		{
			//Arrange
			var appUserProvider = new Mock<IApplicationUserProvider>();

			appUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					Token = String.Empty,
					Website = new Website { VelocityWebsiteUrl = String.Empty }
				});

			var accountUrlBL = new AccountUrlBL(appUserProvider.Object);

			//Act
			var result = accountUrlBL.GetLogoutUrl();

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
