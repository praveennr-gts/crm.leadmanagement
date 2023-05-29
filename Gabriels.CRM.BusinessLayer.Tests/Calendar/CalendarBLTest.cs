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
using System;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;

namespace Gabriels.CRM.BusinessLayer.Tests.Calendar
{
	using Gabriels.CRM.Common.Entities.Enums;

	[TestFixture]
	public class CalendarBLTest
	{
		public CalendarBL calendarBL;
		public Mock<ICalendarDAL> calendarDAL;
		public Mock<IApplicationUserProvider> applicationUserProvider;
		public Mock<ApplicationUser> appUser;
		public Mock<Context> context;
		public Mock<ITimeZoneBL> timeZoneBL;
		public Mock<IListingsBL> listingsBL;
		public Mock<IConfigurationBL> configurationBL;

		[SetUp]
		public void Setup()
		{
			calendarDAL = new Mock<ICalendarDAL>();
			applicationUserProvider = new Mock<IApplicationUserProvider>();
			appUser = new Mock<ApplicationUser>();
			context = new Mock<Context>();
			timeZoneBL = new Mock<ITimeZoneBL>();
			listingsBL = new Mock<IListingsBL>();
			configurationBL = new Mock<IConfigurationBL>();

			applicationUserProvider.Setup(provider => provider.GetApplicationUser()).Returns(appUser.Object);
			appUser.SetupGet(user => user.CurrentContext).Returns(() => context.Object);
			calendarBL = new CalendarBL(calendarDAL.Object, applicationUserProvider.Object, timeZoneBL.Object, configurationBL.Object, listingsBL.Object);
		}

		[Test]
		public async Task Test_DeleteEventAsync()
		{
			//Arrange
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
			calendarDAL.Setup(dal => dal.GetCalendarEventsAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IEnumerable<StringValueInfo>>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<bool>()))
				.Returns(Task.FromResult<IEnumerable<CalendarEventInfo>>(new List<CalendarEventInfo>()));

			var calendarBL = new CalendarBL(calendarDAL.Object, applicationUserProvider.Object, timeZoneBL.Object, configurationBL.Object, listingsBL.Object);

			//Act
			var result = await calendarBL.GetCalendarEventsAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetRecurringEventByIdAsync()
		{
			//Arrange
			calendarDAL.Setup(dal => dal.GetRecurringEventByIdAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult<RecurringEventInfo>(new RecurringEventInfo()));

			var calendarBL = new CalendarBL(calendarDAL.Object, applicationUserProvider.Object, timeZoneBL.Object, configurationBL.Object, listingsBL.Object);

			//Act
			var result = await calendarBL.GetRecurringEventByIdAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
			Assert.AreEqual('Y', result.AllowUpdate);
			timeZoneBL.Verify(tz => tz.ConvertToLocalDateTime(It.IsAny<object>(), It.IsAny<int>()), Times.Exactly(5));
			timeZoneBL.Verify(tz => tz.ConvertDateTimeToString(It.IsAny<DateTime?>(), It.IsAny<string>()), Times.Exactly(5));
		}

		[Test]
		public async Task Test_CreateCalendarRecurringEventAsync()
		{
			//Arrange
			calendarDAL.Setup(dal => dal.CreateCalendarRecurringEventAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<char>(), It.IsAny<char>(), It.IsAny<char>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult<int>(1));

			//Act
			var result = await calendarBL.CreateCalendarRecurringEventAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<char>(), It.IsAny<char>(), It.IsAny<char>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
			timeZoneBL.Verify(tz => tz.ConvertToServerTimeZone(It.IsAny<DateTime?>(), It.IsAny<int>()), Times.Exactly(2));
			timeZoneBL.Verify(tz => tz.ConvertStringToDateTime(It.IsAny<string>()), Times.Exactly(2));
		}

		[Test]
		public async Task Test_UpdateRecurringEventAsync()
		{
			//Arrange
			calendarDAL.Setup(dal => dal.UpdateRecurringEventAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<char>(), It.IsAny<char>(), It.IsAny<char>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<char>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult<int>(1));

			//Act
			var result = await calendarBL.UpdateRecurringEventAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<char>(), It.IsAny<char>(), It.IsAny<char>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<char>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
			Assert.AreEqual(true, result);
			timeZoneBL.Verify(tz => tz.ConvertToServerTimeZone(It.IsAny<DateTime?>(), It.IsAny<int>()), Times.Exactly(2));
			timeZoneBL.Verify(tz => tz.ConvertStringToDateTime(It.IsAny<string>()), Times.Exactly(2));
		}

		[Test]
		public async Task Test_DeleteRecurringEventAsync()
		{
			//Arrange
			calendarDAL.Setup(dal => dal.DeleteRecurringEventAsync(It.IsAny<int>(), It.IsAny<char>(), It.IsAny<int>()))
				.Returns(Task.FromResult<int>(1));

			//Act
			var result = await calendarBL.DeleteRecurringEventAsync(It.IsAny<int>(), It.IsAny<char>());

			//Assert
			Assert.IsNotNull(result);
			Assert.AreEqual(true, result);
		}

		[Test]
		public async Task Test_GetRsvpEventsAsync()
		{
			//Arrange
			calendarDAL.Setup(dal => dal.GetRsvpEventsAsync(It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult<IEnumerable<RsvpEventInfo>>(new List<RsvpEventInfo>()));

			//Act
			var result = await calendarBL.GetRsvpEventsAsync();

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_GetRsvpEventRecipientsByIdAsync()
		{
			//Arrange
			calendarDAL.Setup(dal => dal.GetRsvpEventRecipientsByIdAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<IEnumerable<string>>(new List<string>()));

			//Act
			var result = await calendarBL.GetRsvpEventRecipientsByIdAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_AddRsvpEventAsync()
		{
			//Arrange
			calendarDAL.Setup(dal => dal.AddRsvpEventAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<char>(), It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<int>(1));

			//Act
			var result = await calendarBL.AddRsvpEventAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<char>(), It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

		[Test]
		public async Task Test_DeleteRsvpEventAsync()
		{
			//Arrange
			calendarDAL.Setup(dal => dal.DeleteRsvpEventAsync(It.IsAny<int>()))
				.Returns(Task.FromResult<int>(1));

			//Act
			var result = await calendarBL.DeleteRsvpEventAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
			Assert.AreEqual(true, result);
		}

		[Test]
		public async Task Test_UpdateRsvpEventAsync()
		{
			//Arrange
			calendarDAL.Setup(dal => dal.UpdateRsvpEventAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>()))
				.Returns(Task.FromResult<int>(1));

			//Act
			var result = await calendarBL.UpdateRsvpEventAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), string.Empty, It.IsAny<int>(), It.IsAny<string>());

			//Assert
			Assert.IsNotNull(result);
			Assert.AreEqual(true, result);
		}

		[Test]
		public async Task Test_AcknowledgeRsvpEventAsync()
		{
			//Arrange
			calendarDAL.Setup(dal => dal.AcknowledgeRsvpEventAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<int>(1));

			//Act
			var result = await calendarBL.AcknowledgeRsvpEventAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
			Assert.AreEqual(true, result);
		}

		[Test]
		public async Task Test_GetRsvpEventByIdAsync()
		{
			//Arrange
			calendarDAL.Setup(dal => dal.GetRsvpEventByIdAsync(It.IsAny<int>(), It.IsAny<int>()))
				.Returns(Task.FromResult<RsvpEventInfo>(new RsvpEventInfo()));

			//Act
			var result = await calendarBL.GetRsvpEventByIdAsync(It.IsAny<int>());

			//Assert
			Assert.IsNotNull(result);
		}

	}
}

