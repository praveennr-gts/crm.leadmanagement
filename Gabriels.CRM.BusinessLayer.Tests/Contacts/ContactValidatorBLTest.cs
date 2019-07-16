using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Serialization;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Contacts
{
	[TestFixture]
	public class ContactValidatorBLTest
	{
		[Test]
		public async Task Test_ValidateContactAsync()
		{
			//Arrange
			var configurationBL = new Mock<IConfigurationBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var jsSerializer = new Mock<IJSSerializer>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website { IdWebsite = 0} });

			configurationBL.Setup(config => config.GetValidatorConfigurationAsync(It.IsAny<int>())).Returns(Task.FromResult(new ValidatorConfiguration() { ContactValidator = "" }));

			var contactValidatorBL = new ContactValidatorBL(configurationBL.Object, applicationUserProvider.Object, jsSerializer.Object);

			//Act
			var result = await contactValidatorBL.ValidateContactAsync(It.IsAny<Contact>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}
