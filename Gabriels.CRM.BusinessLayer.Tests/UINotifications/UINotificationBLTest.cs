using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.UINotifications;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.UINotifications;
using Gabriels.CRM.DataAccessLayerContracts.UINotifications;
using Moq;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.UINotifications
{
	[TestFixture]
	class UINotificationBLTest
	{
		public UINotificationBL uiNotificationBL;
		public Mock<Context> context;
		public Mock<ApplicationUser> appUser;
		public Mock<IUINotificationDAL> uiNotificationDAL;
		public Mock<IApplicationUserProvider> applicationUserProvider;

		[SetUp]
		public void Setup()
		{
			uiNotificationDAL = new Mock<IUINotificationDAL>();
			context = new Mock<Context>();
			appUser = new Mock<ApplicationUser>();
			applicationUserProvider = new Mock<IApplicationUserProvider>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			uiNotificationBL = new UINotificationBL(uiNotificationDAL.Object, applicationUserProvider.Object);
		}

		[Test]
		public async Task Test_GetUINotificationsAsync()
		{

			//Arrange
			uiNotificationDAL.Setup(dal => dal.GetUINotificationsAsync(It.IsAny<int>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(Enumerable.Empty<UINotificationInfo>()));

			//Act
			var result = await uiNotificationBL.GetUINotificationsAsync(It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UpdateUINotificationStatusAsync()
		{
			//Arrange
			uiNotificationDAL.Setup(dal => dal.UpdateUINotificationStatusAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<int>(1));

			//Act
			var result = await uiNotificationBL.UpdateUINotificationStatusAsync(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
			Assert.AreEqual(true, result);
		}
	}
}
