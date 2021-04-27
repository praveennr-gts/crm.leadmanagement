using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Lead;
using Gabriels.CRM.BusinessLayer.Lead;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Lead;
using Gabriels.CRM.DataAccessLayerContracts.Lead;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Lead
{
	[TestFixture]
	public class LeadRoutingBLTest
	{
		[Test]
		public async Task Test_StartLeadRoutingAsync_SuccessResponse()
		{
			var leadRoutingDal = new Mock<ILeadRoutingDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			leadRoutingDal.Setup(dal => dal.StartLeadRoutingAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			var leadRoutingBL = new LeadRoutingBL(leadRoutingDal.Object, applicationUser.Object);
			var result = await leadRoutingBL.StartLeadRoutingAsync(It.IsAny<int>());

			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_StartLeadRoutingAsync_FalseResponse()
		{
			var leadRoutingDal = new Mock<ILeadRoutingDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			leadRoutingDal.Setup(dal => dal.StartLeadRoutingAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(0));

			var leadRoutingBL = new LeadRoutingBL(leadRoutingDal.Object, applicationUser.Object);
			var result = await leadRoutingBL.StartLeadRoutingAsync(It.IsAny<int>());

			Assert.IsFalse(result);
		}

		[Test]
		public async Task Test_ForwardLeadAsync_SuccessResponse()
		{
			var leadRoutingDal = new Mock<ILeadRoutingDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			leadRoutingDal.Setup(dal => dal.ForwardLeadAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()))
				.Returns(Task.FromResult(1));

			var leadRoutingBL = new LeadRoutingBL(leadRoutingDal.Object, applicationUser.Object);
			var result = await leadRoutingBL.ForwardLeadAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>());

			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_ForwardLeadAsync_FalseResponse()
		{
			var leadRoutingDal = new Mock<ILeadRoutingDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			leadRoutingDal.Setup(dal => dal.ForwardLeadAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()))
				.Returns(Task.FromResult(0));

			var leadRoutingBL = new LeadRoutingBL(leadRoutingDal.Object, applicationUser.Object);
			var result = await leadRoutingBL.ForwardLeadAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>());

			Assert.IsFalse(result);
		}

		[Test]
		public async Task Test_GetLeadRoutingAsync()
		{
			var leadRoutingDal = new Mock<ILeadRoutingDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });
			leadRoutingDal.Setup(dal => dal.GetLeadRoutingAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(new LeadRoutingInfo()));

			var leadRoutingBL = new LeadRoutingBL(leadRoutingDal.Object, applicationUser.Object);
			var result = await leadRoutingBL.GetLeadRoutingAsync();

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetLeadRoutingTypeAsync()
		{
			var leadRoutingDal = new Mock<ILeadRoutingDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });
			leadRoutingDal.Setup(dal => dal.GetLeadRoutingTypeAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<LeadRoutingTypeInfo>()));

			var leadRoutingBL = new LeadRoutingBL(leadRoutingDal.Object, applicationUser.Object);
			var result = await leadRoutingBL.GetLeadRoutingTypeAsync();

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_UpdateLeadRoutingConfigurationAsync()
		{
			var leadRoutingDal = new Mock<ILeadRoutingDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();
			var timeZone = new Mock<TimeZoneBL>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });
			leadRoutingDal.Setup(dal => dal.UpdateLeadRoutingConfigurationAsync(It.IsAny<bool>(),
					It.IsAny<IEnumerable<StringValueInfo>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(),
					It.IsAny<DateTime>()))
				.Returns(Task.FromResult(1));

			var leadRoutingUpdateConfigBL =
				new LeadRoutingUpdateConfigBL(leadRoutingDal.Object, applicationUser.Object, timeZone.Object);
			var result =
				await leadRoutingUpdateConfigBL.UpdateLeadRoutingConfigurationAsync(new LeadRouting(),
					It.IsAny<DateTime>());

			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetFloorDutyScheduleAsync()
		{
			var leadRoutingDal = new Mock<ILeadRoutingDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();
			var timeZone = new Mock<TimeZoneBL>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });
			leadRoutingDal.Setup(dal =>
					dal.GetFloorDutyScheduleAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>(),
						It.IsAny<DateTime>()))
				.Returns(Task.FromResult(Enumerable.Empty<FloorDutyInfo>()));

			var leadRoutingUpdateConfigBL =
				new LeadRoutingUpdateConfigBL(leadRoutingDal.Object, applicationUser.Object, timeZone.Object);
			var result = await leadRoutingUpdateConfigBL.GetFloorDutyScheduleAsync();

			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetAgentsRankedAsync()
		{
			var leadRoutingDal = new Mock<ILeadRoutingDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			applicationUser.Setup(provider => provider.GetApplicationUser()).Returns(new ApplicationUser { CurrentContext = new Context() });

			leadRoutingDal.Setup(dal => dal.GetAgentsRankedAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(),
					It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(Enumerable.Empty<AgentRankInfo>()));

			var leadRouting = new LeadRoutingBL(leadRoutingDal.Object, applicationUser.Object);
			var results = await leadRouting.GetAgentsRankedAsync(It.IsAny<string>(),
				It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());
			Assert.IsNotNull(results);
		}
	}
}
