using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Authorization;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Authorization
{
	[TestFixture]
	public class AuthorizationBLTest
	{
		[Test]
		public async Task Test_GetApplicationUserContextsAsync()
		{
			//Arrange
			var authDAL = new Mock<IAuthorizationDAL>();

			authDAL.Setup(dal => dal.GetApplicationUserContextsAsync(It.IsAny<int>())).Returns(Task.FromResult(Enumerable.Repeat(new ContextInfo
			{
				Roles = new List<RoleInfo>
				{
					new RoleInfo
					{
						Permissions = new List<PermissionInfo>()
					}
				}
			}, 5)));

			var authBL = new AuthorizationBL(authDAL.Object);

			//Act
			var result = await authBL.GetApplicationUserContextsAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotEmpty(result);
		}
	}
}
