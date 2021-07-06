using Gabriels.CRM.BusinessLayer.CustomWidgets;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.CustomWidgets;
using Gabriels.CRM.DataAccessLayerContracts.CustomWidget;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.CustomWidgets
{
    [TestFixture]
	public class CustomWidgetBLTest
    {
		public CustomWidgetBL customWidgetBL;
		public Mock<ICustomWidgetDAL> customWidgetDAL;
		public Mock<IApplicationUserProvider> applicationUserProvider;
		public Mock<ApplicationUser> appUser;
		public Mock<Context> context;

		[SetUp]
		public void Setup()
		{
			customWidgetDAL = new Mock<ICustomWidgetDAL>();
			applicationUserProvider = new Mock<IApplicationUserProvider>();
			appUser = new Mock<ApplicationUser>();
			context = new Mock<Context>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			customWidgetBL = new CustomWidgetBL(customWidgetDAL.Object, applicationUserProvider.Object);
		}
		[Test]
		public async Task Test_GetCustomWidgetByIdWidgetTemplateAsnyc()
		{
			//Arrange
			customWidgetDAL.Setup(dal => dal.GetCustomWidgetByIdWidgetTemplateAsnyc(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<CustomWidgetInfo>(new CustomWidgetInfo()));

			var customWidgetBL = new CustomWidgetBL(customWidgetDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await customWidgetBL.GetCustomWidgetByIdWidgetTemplateAsnyc(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetCustomWidgetConfigurationsAsnyc()
		{
			//Arrange
			customWidgetDAL.Setup(dal => dal.GetCustomWidgetConfigurationsAsnyc(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<CustomWidgetInfo>>(new List<CustomWidgetInfo>()));

			var customWidgetBL = new CustomWidgetBL(customWidgetDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await customWidgetBL.GetCustomWidgetConfigurationsAsnyc();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UpdateCustomWidgetbyIdAsync()
		{
			//Arrange
			customWidgetDAL.Setup(dal => dal.UpdateCustomWidgetbyIdAsync(It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult<int>(1));

			var customWidgetBL = new CustomWidgetBL(customWidgetDAL.Object, applicationUserProvider.Object);

			//Act
			var result = await customWidgetBL.UpdateCustomWidgetbyIdAsync(It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}
	}
}
