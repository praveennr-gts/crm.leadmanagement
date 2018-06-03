using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Leads;
using Gabriels.CRM.BusinessLayer.Leads;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Leads;
using Gabriels.CRM.DataAccessLayerContracts.Leads;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Leads
{
	[TestFixture]
	public class LeadsBLTest
	{
		[Test]
		public async Task Test_GetGetLeadAsync()
		{
			//Arrange
			var leadsDAL = new Mock<ILeadsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var contactsBL = new Mock<IContactsBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			leadsDAL.Setup(dal => dal.GetLeadAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(new LeadInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var leadsBL = new LeadsBL(leadsDAL.Object, timeZoneBL.Object, contactsBL.Object, applicationUserProvider.Object);

			//Act
			var result = await leadsBL.GetLeadAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_CreateLeadAsync()
		{
			//Arrange
			var leadsDAL = new Mock<ILeadsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var contactsBL = new Mock<IContactsBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			leadsDAL.Setup(dal => dal.CreateLeadAsync(It.IsAny<LeadInfo>(), It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(new LeadResultInfo()));
			contactsBL.Setup(bl => bl.CreateContactAsync(It.IsAny<Contact>())).Returns(Task.FromResult(new ContactResult()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var leadsBL = new LeadsBL(leadsDAL.Object, timeZoneBL.Object, contactsBL.Object, applicationUserProvider.Object);

			//Act
			var result = await leadsBL.CreateLeadAsync(It.IsAny<Lead>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public void Test_UpdateLeadAsync()
		{
			//Arrange
			var leadsDAL = new Mock<ILeadsDAL>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var contactsBL = new Mock<IContactsBL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser());

			var leadsBL = new LeadsBL(leadsDAL.Object, timeZoneBL.Object, contactsBL.Object, applicationUserProvider.Object);

			//Act
			AsyncTestDelegate testDelegate = async () => await leadsBL.UpdateLeadAsync(new Lead());

			//Assert
			Assert.DoesNotThrowAsync(testDelegate);
		}
	}
}
