using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Sharing;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.BusinessLayer.Workflows;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Entities.Enums;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Sharing;
using Gabriels.CRM.DataAccessLayer.Entities.Workflows;
using Gabriels.CRM.DataAccessLayerContracts.Sharing;
using Gabriels.CRM.DataAccessLayerContracts.Workflows;
using Moq;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.Workflows
{
	[TestFixture]
	public class WorkflowsBLTest
	{
		
		[Test]
		public async Task Test_GetWorkflowShareOptionAsync()
		{
			//Arrange
			var shareWorkflowDAL = new Mock<IWorkflowDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var sharingDAL = new Mock<ISharingDAL>();

			var testValue = new ShareOptionInfo
			{
				Type = ShareType.Private,
				Users = new List<ShareUserInfo> { new ShareUserInfo { IdAppUser = 1, Name = "test name" } }
			};
			shareWorkflowDAL.Setup(dal => dal.GetWorkflowShareOptionAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(testValue));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			var workflowBL = new WorkflowBL(shareWorkflowDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await workflowBL.GetWorkflowShareOptionAsync(It.IsAny<int>());

			//Assert
			Assert.AreEqual(result.Type, ShareType.Private);
			Assert.AreEqual(result.Users[0].IdAppUser, 1);
			Assert.AreEqual(result.Users[0].Name, "test name");
		}

		[Test]
		public async Task Test_GetWorkflowSharingRulesAsync()
		{
			//Arrange
			var shareWorkflowDAL = new Mock<IWorkflowDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			shareWorkflowDAL.Setup(dal => dal.GetWorkflowSharingRulesAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult((IEnumerable<SharingRuleInfo>)new List<SharingRuleInfo>()));

			var workflowBL = new WorkflowBL(shareWorkflowDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await workflowBL.GetWorkflowSharingRulesAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_SaveWorkflowShareOptionAsync()
		{
			//Arrange
			var shareWorkflowDAL = new Mock<IWorkflowDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			shareWorkflowDAL.Setup(dal => dal.SaveWorkflowShareOptionAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<IEnumerable<IntValueInfo>>(), It.IsAny<IEnumerable<SharingRuleInfo>>())).Returns(Task.FromResult(1));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			var workflowBL = new WorkflowBL(shareWorkflowDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await workflowBL.SaveWorkflowShareOptionAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<IEnumerable<IntValue>>(), It.IsAny<IEnumerable<SharingRule>>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_GetWorkflowByIdAsync()
		{
			//Arrange
			var workflowDAL = new Mock<IWorkflowDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			workflowDAL.Setup(dal => dal.GetWorkflowByIdAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult(new WorkflowInfo()));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});

			var workflowBL = new WorkflowBL(workflowDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await workflowBL.GetWorkflowByIdAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetWorkflowByIdAsync_WhenWorkflowIsNullShouldReturnNull()
		{
			//Arrange
			var workflowDAL = new Mock<IWorkflowDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			workflowDAL.Setup(dal => dal.GetWorkflowByIdAsync(It.IsAny<int>(), It.IsAny<int>())).Returns(Task.FromResult((WorkflowInfo)null));
			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
				.Returns(new ApplicationUser
				{
					CurrentContext = new Context()
				});

			var workflowBL = new WorkflowBL(workflowDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await workflowBL.GetWorkflowByIdAsync(It.IsAny<int>());

			//Assert
			Assert.IsNull(result);
		}

		[Test]
		public async Task Test_GetWorkflowsAsync()
		{
			//Arrange
			var workflowDAL = new Mock<IWorkflowDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			workflowDAL.Setup(dal => dal.GetWorkflowsAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<WorkflowInfo>()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var workflowBL = new WorkflowBL(workflowDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await workflowBL.GetWorkflowsAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_CreateWorkflowAsync()		{
			
			//Arrange
			var workflowDAL = new Mock<IWorkflowDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			workflowDAL.Setup(dal => dal.CreateWorkflowAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var workflowBL = new WorkflowBL(workflowDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await workflowBL.CreateWorkflowAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<WorkflowStatus>(), It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_UpdateWorkflowAsync()
		{
			//Arrange
			var workflowDAL = new Mock<IWorkflowDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			workflowDAL.Setup(dal => dal.UpdateWorkflowAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult(true));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var workflowBL = new WorkflowBL(workflowDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await workflowBL.UpdateWorkflowAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<WorkflowStatus>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_RemoveWorkflowAsync()
		{
			//Arrange
			var workflowDAL = new Mock<IWorkflowDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			workflowDAL.Setup(dal => dal.RemoveWorkflowAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(true));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var workflowBL = new WorkflowBL(workflowDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await workflowBL.RemoveWorkflowAsync(It.IsAny<int>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetWorkflowTasksAsync()
		{
			//Arrange
			var workflowDAL = new Mock<IWorkflowDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			workflowDAL.Setup(dal => dal.GetWorkflowTasksAsync(It.IsAny<int>()))
				.Returns(Task.FromResult(Enumerable.Empty<WorkflowTaskInfo>()));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var workflowBL = new WorkflowBL(workflowDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await workflowBL.GetWorkflowTasksAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_CreateWorkflowTaskAsync()
		{

			//Arrange
			var workflowDAL = new Mock<IWorkflowDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			workflowDAL.Setup(dal => dal.CreateWorkflowTaskAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(1));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var workflowBL = new WorkflowBL(workflowDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await workflowBL.CreateWorkflowTaskAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result > 0);
		}

		[Test]
		public async Task Test_UpdateWorkflowTaskAsync()
		{
			//Arrange
			var workflowDAL = new Mock<IWorkflowDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			workflowDAL.Setup(dal => dal.UpdateWorkflowTaskAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
				.Returns(Task.FromResult(true));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var workflowBL = new WorkflowBL(workflowDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await workflowBL.UpdateWorkflowTaskAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_RemoveWorkflowTaskAsync()
		{
			//Arrange
			var workflowDAL = new Mock<IWorkflowDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();

			workflowDAL.Setup(dal => dal.RemoveWorkflowTaskAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult(true));

			applicationUserProvider.Setup(provider => provider.GetApplicationUser())
			  .Returns(new ApplicationUser
			  {
				  CurrentContext = new Context { IdAppUserContext = 1 }
			  });

			var workflowBL = new WorkflowBL(workflowDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await workflowBL.RemoveWorkflowTaskAsync(It.IsAny<int>(), It.IsAny<int>());

			//Assert
			Assert.IsTrue(result);
		}


	}
}