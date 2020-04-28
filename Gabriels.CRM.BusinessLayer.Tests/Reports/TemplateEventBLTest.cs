using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Reports;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Deals;
using Gabriels.CRM.DataAccessLayerContracts.Reports;
using Moq;
using NUnit.Framework;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Tests.Deals
{
	[TestFixture]
	public class TemplateEventBLTest
	{
		[Test]
		public async Task Test_LogTemplateEventAsync()
		{
			//Arrange
			var templateEventDAL = new Mock<ITemplateEventDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			templateEventDAL.Setup(dal => dal.LogTemplateEventAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<DealTypeInfo>()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context { IdAppUserContext = 1 }
				});

			var templateEventBL = new TemplateEventBL(applicationUserProvider.Object, templateEventDAL.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await templateEventBL.LogTemplateEventAsync(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}

	}
}