using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Lead;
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
	public class LeadReferralBLTest
	{

		[Test]
		public async Task Test_GetLeadReferralSourcesAsync()
		{
			var leadReferralDAL = new Mock<ILeadReferralDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			leadReferralDAL.Setup(dal => dal.GetLeadReferralSourcesAsync())
				.Returns(Task.FromResult(Enumerable.Empty<LeadReferralSourcesInfo>()));

			var leadReferralBL = new LeadReferralBL(leadReferralDAL.Object, applicationUser.Object);
			var results = await leadReferralBL.GetLeadReferralSourcesAsync();

			Assert.IsNotNull(results);
		}

		[Test]
		public async Task Test_GetLeadReferralCategoryAsync()
		{
			var leadReferralDAL = new Mock<ILeadReferralDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			leadReferralDAL.Setup(dal => dal.GetLeadReferralCategoryAsync())
				.Returns(Task.FromResult(Enumerable.Empty<LeadReferralCategoryInfo>()));

			var leadReferralBL = new LeadReferralBL(leadReferralDAL.Object, applicationUser.Object);
			var results = await leadReferralBL.GetLeadReferralCategoryAsync();

			Assert.IsNotNull(results);
		}

		[Test]
		public async Task Test_GetContactReferralStatusAsync()
		{
			var leadReferralDAL = new Mock<ILeadReferralDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			leadReferralDAL.Setup(dal => dal.GetContactReferralStatusAsync())
				.Returns(Task.FromResult(Enumerable.Empty<LeadReferralStatusInfo>()));

			var leadReferralBL = new LeadReferralBL(leadReferralDAL.Object, applicationUser.Object);
			var results = await leadReferralBL.GetContactReferralStatusAsync();

			Assert.IsNotNull(results);
		}

		[Test]
		public async Task Test_GetLeadReferralAgentsAsync()
		{
			var leadReferralDAL = new Mock<ILeadReferralDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			leadReferralDAL.Setup(dal => dal.GetLeadReferralAgentsAsync())
				.Returns(Task.FromResult(Enumerable.Empty<LeadReferralAgentsInfo>()));

			var leadReferralBL = new LeadReferralBL(leadReferralDAL.Object, applicationUser.Object);
			var results = await leadReferralBL.GetLeadReferralAgentsAsync();

			Assert.IsNotNull(results);
		}


		[Test]
		public async Task Test_DeleteLeadReferralAsync()
		{
			var leadReferralDAL = new Mock<ILeadReferralDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			leadReferralDAL.Setup(dal => dal.DeleteLeadReferralAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			var leadReferralBL = new LeadReferralBL(leadReferralDAL.Object, applicationUser.Object);
			var results = await leadReferralBL.DeleteLeadReferralAsync(It.IsAny<int>());

			Assert.IsTrue(results);
		}

		[Test]
		public async Task Test_GetLeadReferralsAsync()
		{
			var leadReferralDAL = new Mock<ILeadReferralDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();
			var timeZone = new Mock<TimeZoneBL>();
			var appUser = new Mock<ApplicationUser>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			leadReferralDAL.Setup(dal => dal.GetLeadReferralsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>(),
					It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<bool>()))
				.Returns(Task.FromResult(Enumerable.Empty<LeadReferralInfo>()));

			var leadReferralBL = new LeadReferralBL(leadReferralDAL.Object, applicationUser.Object, timeZone.Object);
			var results = await leadReferralBL.GetLeadReferralsAsync(It.IsAny<int>());

			Assert.IsNotNull(results);
		}

		[Test]
		public async Task Test_GetLeadReferralInfoAsync()
		{
			var leadReferralDAL = new Mock<ILeadReferralDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			leadReferralDAL.Setup(dal => dal.GetLeadReferralInfoAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<LeadReferralInfo>()));

			var leadReferralBL = new LeadReferralBL(leadReferralDAL.Object, applicationUser.Object);
			var results = await leadReferralBL.GetLeadReferralInfoAsync(It.IsAny<int>());

			Assert.IsNotNull(results);
		}

		[Test]
		public async Task Test_AddLeadReferralInfoAsync()
		{
			var leadReferralDAL = new Mock<ILeadReferralDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			leadReferralDAL.Setup(dal => dal.AddLeadReferralInfoAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()
					, It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<decimal>(),
					It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<string>(),
					It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			var leadReferralBL = new LeadReferralBL(leadReferralDAL.Object, applicationUser.Object);
			var results = await leadReferralBL.AddLeadReferralInfoAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()
				, It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<decimal>(),
				It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<string>(),
				It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>());

			Assert.IsTrue(results);
		}
	}
}
