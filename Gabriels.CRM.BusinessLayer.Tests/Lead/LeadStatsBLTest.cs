using System;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Lead;
using Gabriels.CRM.BusinessLayer.Lead;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.Lead;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;
using Gabriels.CRM.DataAccessLayerContracts.Lead;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Lead
{
	[TestFixture]
	public class LeadStatsBLTest
	{
		[Test]
		public async Task Test_GetContactStatusCountAsync()
		{
			var leadStatsDAL = new Mock<ILeadStatsDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser
			{
				CurrentContext = new Context { IdAppUser = 1 }
			});
			leadStatsDAL.Setup(dal => dal.GetContactStatusCountAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<LeadStatsCountInfo>()));

			var leadStatsBL = new LeadStatsBL(applicationUser.Object, leadStatsDAL.Object);
			var result = await leadStatsBL.GetContactStatusCountAsync();

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetLatestLeadCountAsync()
		{
			var leadStatsDAL = new Mock<ILeadStatsDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser
			{
				CurrentContext = new Context { IdAppUser = 1 }
			});
			leadStatsDAL.Setup(dal => dal.GetLatestLeadCountAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult(Enumerable.Empty<LatestLeadCountInfo>()));

			var leadStatsBL = new LeadStatsBL(applicationUser.Object, leadStatsDAL.Object);
			var result = await leadStatsBL.GetLatestLeadCountAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>());

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetLeadTypeAsync()
		{
			var configDAL = new Mock<IConfigurationDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			configDAL.Setup(dal => dal.GetLeadTypesAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<LeadTypeInfo>()));

			var leadStatsBL = new LeadStatsBL(configDAL.Object);
			var result = await leadStatsBL.GetLeadTypeAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>());

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetAgentActivitySummaryAsync()
		{
			var leadStatsDAL = new Mock<ILeadStatsDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			leadStatsDAL.Setup(dal => dal.GetAgentActivitySummaryAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(),
					It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<ActivitySummaryInfo>()));

			var leadStatsBL = new LeadStatsBL(applicationUser.Object, leadStatsDAL.Object);
			var result = await leadStatsBL.GetAgentActivitySummaryAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>());

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetCustomerAllStatusAsync()
		{
			var leadStatsDAL = new Mock<ILeadStatsDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			leadStatsDAL.Setup(dal => dal.GetCustomerAllStatusAsync())
				.Returns(Task.FromResult(Enumerable.Empty<DataAccessLayer.Entities.Lead.LaunchStatusInfo>()));

			var leadStatsBL = new LeadStatsBL(applicationUser.Object, leadStatsDAL.Object);
			var result = await leadStatsBL.GetCustomerAllStatusAsync();

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetCustomerStatusByIdAsync()
		{
			var leadStatsDAL = new Mock<ILeadStatsDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var timeZone = new Mock<TimeZoneBL>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			leadStatsDAL.Setup(dal => dal.GetCustomerStatusByIdAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<GTSCustomerLaunchStatusInfo>()));

			var customerStatusByIdBL = new CustomerStatusBL(leadStatsDAL.Object, timeZone.Object, applicationUser.Object);
			var result = await customerStatusByIdBL.GetCustomerStatusByIdAsync(It.IsAny<int>());

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UpdateLaunchStatusAsync()
		{
			var leadStatsDAL = new Mock<ILeadStatsDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();
			var timeZone = new Mock<TimeZoneBL>();
			var appUser = new Mock<ApplicationUser>();
			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);

			leadStatsDAL.Setup(dal => dal.UpdateLaunchStatusAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>()))
				.Returns(Task.FromResult(1));

			var customerStatusByIdBL = new CustomerStatusBL(leadStatsDAL.Object, timeZone.Object, applicationUser.Object);
			var result = await customerStatusByIdBL.UpdateLaunchStatusAsync(It.IsAny<int>(), It.IsAny<int>(), "1/1/2000");

			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetLatestLeadMessageAsync()
		{
			var leadStatsDAL = new Mock<ILeadStatsDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();
			var timeZone = new Mock<TimeZoneBL>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser
			{
				CurrentContext = new Context { IdAppUser = 1 }
			});
			leadStatsDAL.Setup(dal => dal.GetLatestLeadMessageAsync(It.IsAny<int>(), 10))
				.Returns(Task.FromResult(Enumerable.Empty<LatestLeadMessageInfo>()));

			var customerStatusByIdBL = new CustomerStatusBL(leadStatsDAL.Object, timeZone.Object, applicationUser.Object);
			var result = await customerStatusByIdBL.GetLatestLeadMessageAsync();

			Assert.IsNotNull(result);
		}
	}
}
