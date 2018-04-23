using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Authorization
{
	[TestFixture]
	public class ViewsPermissionsDictionaryProviderTest
	{
		[Test]
		public async Task Test_GetViewPermissionsDictionaryAsync()
		{
			//Arrange
			var authBL = new Mock<IAuthorizationBL>();
			var provider = new ViewPermissionsDictionaryProvider(authBL.Object);

			authBL.Setup(bl => bl.GetViewsDictionaryAsync()).Returns(() => Task.FromResult((IReadOnlyDictionary<string, View>)new ReadOnlyDictionary<string, View>(new Dictionary<string, View>())));

			//Act
			var result = await provider.GetViewPermissionsDictionaryAsync();

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
