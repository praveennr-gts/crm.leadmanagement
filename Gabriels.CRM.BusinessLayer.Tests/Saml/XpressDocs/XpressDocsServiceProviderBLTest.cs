using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Saml.XpressDocs;
using Gabriels.CRM.BusinessLayer.Http;
using Gabriels.CRM.BusinessLayer.Saml.XpressDocs;
using Gabriels.CRM.Common.SAML;
using Gabriels.CRM.DataAccessLayer.Entities.Saml.XpressDocs;
using Gabriels.CRM.DataAccessLayerContracts.Saml.XpressDocs;
using Microsoft.IdentityModel.Tokens;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Saml.XpressDocs
{
	[TestFixture]
	public class XpressDocsServiceProviderBLTest
	{
		[Test]
		public async Task Test_GetServiceProviderByIssuerIdAsync()
		{
			//Arrange
			var xpressDocsServiceProviderDAL = new Mock<IXpressDocsServiceProviderDAL>();
			var httpRequestor = new Mock<IHttpRequestor>();

			xpressDocsServiceProviderDAL.Setup(dal => dal.GetServiceProviderInfoByIssuerIdAsync(It.IsAny<string>()))
				.Returns(Task.FromResult(new XpressDocsServiceProviderInfo()));

			var xpressDocsServiceProviderBL = new XpressDocsServiceProviderBL(xpressDocsServiceProviderDAL.Object, httpRequestor.Object);

			//Act
			var result = await xpressDocsServiceProviderBL.GetServiceProviderByIssuerIdAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		public async Task Test_GetServiceProviderByIdWebsiteAsync()
		{
			//Arrange
			var xpressDocsServiceProviderDAL = new Mock<IXpressDocsServiceProviderDAL>();
			var httpRequestor = new Mock<IHttpRequestor>();

			xpressDocsServiceProviderDAL.Setup(dal => dal.GetServiceProviderInfoByIdWebsiteAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(new XpressDocsServiceProviderInfo()));

			var xpressDocsServiceProviderBL = new XpressDocsServiceProviderBL(xpressDocsServiceProviderDAL.Object, httpRequestor.Object);

			//Act
			var result = await xpressDocsServiceProviderBL.GetServiceProviderByIdWebsiteAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetSessionIdForAuthenticationRequestAsync()
		{
			//Arrange
			var xpressDocsServiceProviderDAL = new Mock<IXpressDocsServiceProviderDAL>();
			var httpRequestor = new Mock<IHttpRequestor>();

			xpressDocsServiceProviderDAL.Setup(dal => dal.GetServiceProviderUserInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new XpressDocsServiceProviderUserInfo { UserId = String.Empty }));

			httpRequestor.Setup(requestor => requestor.GetPostResponseContentsAsync(It.IsAny<string>(), It.IsAny<string>()))
				.Returns(() => Task.FromResult("<xd name=\"rl_xd_session\" value=\"sessionid\""));

			var xpressDocsServiceProviderBL = new XpressDocsServiceProviderBL(xpressDocsServiceProviderDAL.Object, httpRequestor.Object);

			//Act
			var result = await xpressDocsServiceProviderBL.GetSessionIdForAuthenticationRequestAsync(new XpressDocsServiceProvider(), new ApplicationUser { CurrentContext = new Context() }, new AuthnRequestType { Issuer = new NameIDType { Value = String.Empty }, AssertionConsumerServiceURL = String.Empty }, It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetSessionIdForAuthenticationRequestAsync_Throws_When_NoSession_Is_Matched()
		{
			//Arrange
			var xpressDocsServiceProviderDAL = new Mock<IXpressDocsServiceProviderDAL>();
			var httpRequestor = new Mock<IHttpRequestor>();

			xpressDocsServiceProviderDAL.Setup(dal => dal.GetServiceProviderUserInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new XpressDocsServiceProviderUserInfo { UserId = String.Empty }));

			httpRequestor.Setup(requestor => requestor.GetPostResponseContentsAsync(It.IsAny<string>(), It.IsAny<string>()))
				.Returns(() => Task.FromResult(string.Empty));

			var xpressDocsServiceProviderBL = new XpressDocsServiceProviderBL(xpressDocsServiceProviderDAL.Object, httpRequestor.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await xpressDocsServiceProviderBL.GetSessionIdForAuthenticationRequestAsync(new XpressDocsServiceProvider(), new ApplicationUser{ CurrentContext = new Context() }, new AuthnRequestType { Issuer = new NameIDType { Value = String.Empty }, AssertionConsumerServiceURL = String.Empty }, It.IsAny<string>());

			//Assert
			Assert.ThrowsAsync<SecurityTokenValidationException>(testDelegate);
		}
	}
}
