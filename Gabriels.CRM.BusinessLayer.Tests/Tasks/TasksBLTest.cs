using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Tasks;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Tasks;
using Gabriels.CRM.DataAccessLayerContracts.Tasks;
using Moq;
using NUnit.Framework;
using System;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;

namespace Gabriels.CRM.BusinessLayer.Tests.Tasks
{
	using Gabriels.CRM.Common.Entities.Enums;

	[TestFixture]
	public class TaskBLTest
	{
		public TaskBL TaskBL;
		public Mock<ITaskDAL> TaskDAL;
		public Mock<IApplicationUserProvider> applicationUserProvider;
		public Mock<ApplicationUser> appUser;
		public Mock<Context> context;
		public Mock<ITimeZoneBL> timeZoneBL;

		[SetUp]
		public void Setup()
		{
			TaskDAL = new Mock<ITaskDAL>();
			applicationUserProvider = new Mock<IApplicationUserProvider>();
			appUser = new Mock<ApplicationUser>();
			context = new Mock<Context>();
			timeZoneBL = new Mock<ITimeZoneBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			TaskBL = new TaskBL(TaskDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);
		}

		[Test]
		public async Task Test_SaveTaskAsync()
		{
			//Arrange
			TaskDAL.Setup(dal => dal.SaveTaskAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<DateTime?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>()))
				.Returns(Task.FromResult<int>(1));

			var TaskBL = new TaskBL(TaskDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await TaskBL.SaveTaskAsync(It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_GetAllTasksAsync()
		{
			//Arrange
			TaskDAL.Setup(dal => dal.GetAllTasksAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<TaskInfo>>(new List<TaskInfo>()));

			var TaskBL = new TaskBL(TaskDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await TaskBL.GetAllTasksAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetTaskByIdAsync()
		{
			//Arrange
			TaskDAL.Setup(dal => dal.GetTaskByIdAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<TaskInfo>(new TaskInfo()));

			var TaskBL = new TaskBL(TaskDAL.Object, applicationUserProvider.Object, timeZoneBL.Object);

			//Act
			var result = await TaskBL.GetTaskByIdAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}
	}
}

