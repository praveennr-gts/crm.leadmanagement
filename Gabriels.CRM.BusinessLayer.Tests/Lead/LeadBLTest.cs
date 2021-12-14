using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Lead;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Lead;
using Gabriels.CRM.DataAccessLayerContracts.Lead;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Lead
{
	[TestFixture]
	public class LeadBLTest
	{
		[Test]
		public async Task Test_GetCustomerInfoAsync()
		{
			var leadDAL = new Mock<ILeadDAL>();
			var timeZone = new Mock<ITimeZoneBL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			leadDAL.Setup(dal => dal.GetCustomerInfoAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<CustomerInfo>()));

			var leadBL = new LeadBL(leadDAL.Object, timeZone.Object, applicationUser.Object);
			var result = await leadBL.GetCustomerInfoAsync(It.IsAny<int>());

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UpdateCustomerInfoAsync()
		{
			var leadDAL = new Mock<ILeadDAL>();

			leadDAL.Setup(dal => dal.UpdateCustomerInfoAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<int>(),
				It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
				It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>())).Returns(Task.FromResult(1));

			var leadBL = new LeadBL(leadDAL.Object);
			var result = await leadBL.UpdateCustomerInfoAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<int>(),
				It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
				It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>());

			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetLeadFlagAsync()
		{
			var leadDAL = new Mock<ILeadDAL>();
			leadDAL.Setup(dal => dal.GetLeadFlagAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<LeadFlagInfo>()));

			var leadBL = new LeadBL(leadDAL.Object);
			var result = await leadBL.GetLeadFlagAsync(It.IsAny<int>(), It.IsAny<int>());

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_SaveCustomerAccountHealthSurveyAsync()
		{
			var leadDAL = new Mock<ILeadDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			leadDAL.Setup(dal => dal.SaveCustomerAccountHealthSurveyAsync(It.IsAny<int>(), It.IsAny<string>(),
				It.IsAny<int>(), It.IsAny<string>(),
				It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(),
				It.IsAny<string>())).Returns(Task.FromResult(1));

			var leadBL = new LeadBL(leadDAL.Object, applicationUser.Object);
			var result = await leadBL.SaveCustomerAccountHealthSurveyAsync(It.IsAny<int>(), It.IsAny<int>(),
				It.IsAny<string>(),
				It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(),
				It.IsAny<string>());

			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_SaveLeadAsync()
		{
			var leadDAL = new Mock<ILeadDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			leadDAL.Setup(dal => dal.SaveLeadAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), 
				It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), 
				It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<decimal?>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(),
				It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));

			var leadBL = new LeadBL(leadDAL.Object, applicationUser.Object);
			var result = await leadBL.SaveLeadAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<decimal?>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(),
				It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>());

			Assert.AreEqual(result, 1);
		}

		[Test]
		public async Task Test_LogFailedRequestAsync()
		{
			//Arrange
			var leadDAL = new Mock<ILeadDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			leadDAL.Setup(dal => dal.LogFailedRequestAsync(It.IsAny<int>(), It.IsAny<string>())).Returns(Task.FromResult(1));
			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { Website = new Website() });

			var leadBL = new LeadBL(leadDAL.Object, applicationUser.Object);

			//Act
			var result = await leadBL.LogFailedRequestAsync(It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.AreEqual(result, 1);
		}
	}
}
