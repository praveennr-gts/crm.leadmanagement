using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.EmailTemplates;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.EmailTemplates;
using Gabriels.CRM.DataAccessLayerContracts.EmailTemplates;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.EmailTemplates
{
	[TestFixture]
	public class EmailTemplatesBLTest
	{
		[Test]
		public async Task Test_GetEmailTemplateDraftsAsync()
		{
			//Arrange
			var emailTemplatesDAL = new Mock<IEmailTemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			emailTemplatesDAL.Setup(dal => dal.GetEmailTemplateDraftsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(Task.FromResult<IEnumerable<EmailTemplateDraftInfo>>(new List<EmailTemplateDraftInfo> { new EmailTemplateDraftInfo() }));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var emailTemplatesBL = new EmailTemplatesBL(emailTemplatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await emailTemplatesBL.GetEmailTemplateDraftsAsync(It.IsAny<int>(), It.IsAny<bool>());
			
			//Assert
			Assert.IsNotEmpty(result);
		}

		[Test]
		public async Task Test_SaveEmailTemplateDraftAsync()
		{
			//Arrange
			var emailTemplatesDAL = new Mock<IEmailTemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			emailTemplatesDAL.Setup(dal => dal.SaveEmailTemplateDraftAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var emailTemplatesBL = new EmailTemplatesBL(emailTemplatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await emailTemplatesBL.SaveEmailTemplateDraftAsync(It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_DeleteEmailTemplateDraftsAsync()
		{
			//Arrange
			var emailTemplatesDAL = new Mock<IEmailTemplatesDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			emailTemplatesDAL.Setup(dal => dal.DeleteEmailTemplateDraftsAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var emailTemplatesBL = new EmailTemplatesBL(emailTemplatesDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await emailTemplatesBL.DeleteEmailTemplateDraftsAsync(It.IsAny<int>());

			//Assert
			Assert.IsTrue(result > 0);
		}
	}
}