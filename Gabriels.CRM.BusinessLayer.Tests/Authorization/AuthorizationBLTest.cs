using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.Common.Authorization;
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

		[Test]
		public async Task Test_GetViewsAsync()
		{
			//Arrange
			var authDAL = new Mock<IAuthorizationDAL>();

			authDAL.Setup(dal => dal.GetViewsAsync()).Returns(Task.FromResult(Enumerable.Repeat(new ViewInfo(), 5)));

			var authBL = new AuthorizationBL(authDAL.Object);

			//Act
			var result = await authBL.GetViewsAsync();

			//Assert
			Assert.IsNotEmpty(result);
		}

		[Test]
		public async Task Test_GetViewsDictionaryAsync()
		{
			//Arrange
			var authDAL = new Mock<IAuthorizationDAL>();

			authDAL.Setup(dal => dal.GetViewsAsync()).Returns(Task.FromResult(Enumerable.Repeat(new ViewInfo() { Name = String.Empty }, 1)));

			var authBL = new AuthorizationBL(authDAL.Object);

			//Act
			var result = await authBL.GetViewsDictionaryAsync();

			//Assert
			Assert.IsNotEmpty(result);
		}

		[Test]
		public async Task Test_GetPermissionsFromContexts_WhenNullContexts_Returns_EmptySet()
		{
			//Arrange
			var authDAL = new Mock<IAuthorizationDAL>();

			var authBL = new AuthorizationBL(authDAL.Object);

			//Act
			var result = authBL.GetPermissionsFromContexts(null);

			//Assert
			Assert.IsEmpty(result);
		}

		[Test]
		public async Task Test_GetPermissionsFromContexts_WhenNotNullContexts_Returns_PopulatedSet()
		{
			//Arrange
			var authDAL = new Mock<IAuthorizationDAL>();

			var authBL = new AuthorizationBL(authDAL.Object);

			//Act
			var result = authBL.GetPermissionsFromContexts(Enumerable.Repeat(new Context { Permissions = new HashSet<string> { PermissionKey.ViewCalendar, PermissionKey.ViewCalendar } }, 5));

			//Assert
			Assert.IsNotEmpty(result);
		}
	}
}
