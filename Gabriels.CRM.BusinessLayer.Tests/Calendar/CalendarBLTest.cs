using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Calendar;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Calendar;
using Gabriels.CRM.DataAccessLayerContracts.Calendar;
using Moq;
using NUnit.Framework;
using Gabriels.CRM.Common.Enums;
using System;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;

namespace Gabriels.CRM.BusinessLayer.Tests.Calendar
{
	[TestFixture]
	public class CalendarBLTest
	{
		[Test]
		public async Task Test_DeleteEventAsync()
		{
			//Arrange
			var calendarDAL = new Mock<ICalendarDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var listingsBL = new Mock<IListingsBL>();
			var configurationBL = new Mock<IConfigurationBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			calendarDAL.Setup(dal => dal.UpdateEventStatusAsync(It.IsAny<int>(), EventStatus.Deleted, It.IsAny<int>(), It.IsAny<IEnumerable<StringValueInfo>>()))
				.Returns(Task.FromResult<int>(1));

			var calendarBL = new CalendarBL(calendarDAL.Object, applicationUserProvider.Object, timeZoneBL.Object, configurationBL.Object, listingsBL.Object);

			//Act
			var result = await calendarBL.DeleteEventAsync(It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_MarkAsCompletedAsync()
		{
			//Arrange
			var calendarDAL = new Mock<ICalendarDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var listingsBL = new Mock<IListingsBL>();
			var configurationBL = new Mock<IConfigurationBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			calendarDAL.Setup(dal => dal.UpdateEventStatusAsync(It.IsAny<int>(), EventStatus.Completed, It.IsAny<int>(), It.IsAny<IEnumerable<StringValueInfo>>()))
				.Returns(Task.FromResult<int>(1));

			var calendarBL = new CalendarBL(calendarDAL.Object, applicationUserProvider.Object, timeZoneBL.Object, configurationBL.Object, listingsBL.Object);

			//Act
			var result = await calendarBL.MarkAsCompletedAsync(It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsTrue(result);
		}


		[Test]
		public async Task Test_UpdateCalendarEventAsync()
		{
			//Arrange
			var calendarDAL = new Mock<ICalendarDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var listingsBL = new Mock<IListingsBL>();
			var configurationBL = new Mock<IConfigurationBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			calendarDAL.Setup(dal => dal.UpdateCalendarEventAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<IEnumerable<StringValueInfo>>()))
				.Returns(Task.FromResult<int>(1));

			var calendarBL = new CalendarBL(calendarDAL.Object, applicationUserProvider.Object, timeZoneBL.Object, configurationBL.Object, listingsBL.Object);

			//Act
			var result = await calendarBL.UpdateCalendarEventAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<int?>());

			//Assert
			Assert.IsTrue(result);
		}

		[Test]
		public async Task Test_AddCalendarEventAsync()
		{
			//Arrange
			var calendarDAL = new Mock<ICalendarDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var listingsBL = new Mock<IListingsBL>();
			var configurationBL = new Mock<IConfigurationBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			calendarDAL.Setup(dal => dal.AddCalendarEventAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<char>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<char>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult<int>(1));

			var calendarBL = new CalendarBL(calendarDAL.Object, applicationUserProvider.Object, timeZoneBL.Object, configurationBL.Object, listingsBL.Object);

			//Act
			var result = await calendarBL.AddCalendarEventAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<char>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<char>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetCalendarEventsAsync()
		{
			//Arrange
			var calendarDAL = new Mock<ICalendarDAL>();
			var applicationUserProvider = new Mock<IApplicationUserProvider>();
			var appUser = new Mock<ApplicationUser>();
			var context = new Mock<Context>();
			var timeZoneBL = new Mock<ITimeZoneBL>();
			var listingsBL = new Mock<IListingsBL>();
			var configurationBL = new Mock<IConfigurationBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);

			calendarDAL.Setup(dal => dal.GetCalendarEventsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IEnumerable<StringValueInfo>>()))
				.Returns(Task.FromResult<IEnumerable<CalendarEventInfo>>(new List<CalendarEventInfo>()));

			var calendarBL = new CalendarBL(calendarDAL.Object, applicationUserProvider.Object, timeZoneBL.Object, configurationBL.Object, listingsBL.Object);

			//Act
			var result = await calendarBL.GetCalendarEventsAsync(It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
		}

	}
}

