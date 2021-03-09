using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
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
	public class LeadUpdateRequestBLTest
	{
		[Test]
		public async Task Test_RequestLeadUpdateAsync()
		{
			var leadUpdateRequestDAL = new Mock<ILeadUpdateRequestDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			leadUpdateRequestDAL.Setup(dal => dal.RequestLeadUpdateAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));

			var leadUpdateRequestBL = new LeadUpdateRequestBL(leadUpdateRequestDAL.Object, applicationUser.Object);
			var result = await leadUpdateRequestBL.RequestLeadUpdateAsync(It.IsAny<int>(), It.IsAny<string>());

			Assert.IsTrue(result);
		}
		[Test]
		public async Task Test_ReplyToLeadUpdateRequestAsync()
		{
			var leadUpdateRequestDAL = new Mock<ILeadUpdateRequestDAL>();
			var applicationUser = new Mock<IApplicationUserProvider>();

			leadUpdateRequestDAL.Setup(dal => dal.ReplyToLeadUpdateRequestAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));

			var leadUpdateRequestBL = new LeadUpdateRequestBL(leadUpdateRequestDAL.Object, applicationUser.Object);
			var result = await leadUpdateRequestBL.ReplyToLeadUpdateRequestAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>());

			Assert.IsTrue(result);
		}
	}
}