using System;
using Gabriels.CRM.BusinessLayer.TimeZone;
using NUnit.Framework;

namespace Gabriels.CRM.BusinessLayer.Tests.TimeZone
{
	[TestFixture]
	public class TestTimeZoneBLTest
	{
		// tests for ConvertToLocalDateTime method
		[Test]
		public void Test_ConvertToLocalDateTime()
		{
			//Arrange
			var timezoneBL = new TimeZoneBL();

			//Act
			var dateTime = new DateTime(2018, 3, 27, 10, 0, 0);
			var utcOffsetMinutes = 120;
			var result = timezoneBL.ConvertToLocalDateTime(dateTime , utcOffsetMinutes);

			//Assert
			Assert.AreEqual(result, TimeZoneInfo.ConvertTime(dateTime, timezoneBL.ServerTimeZone, TimeZoneInfo.Utc).AddMinutes(utcOffsetMinutes));
		}

		[Test]
		public void Test_ConvertToLocalDateTime_WhenUTCOffsetMinutesIs0_ShouldReturn_ObjectAsDateTime()
		{
			//Arrange
			var timezoneBL = new TimeZoneBL();

			//Act
			var dateTime = new DateTime(2018, 3, 27, 10, 0, 0);
			var result = timezoneBL.ConvertToLocalDateTime(dateTime, 0);

			//Assert
			Assert.AreEqual(result, dateTime);
		}

		[Test]
		public void Test_ConvertToLocalDateTime_WhenObjectNull_ShouldReturn_Null()
		{
			//Arrange
			var timezoneBL = new TimeZoneBL();

			//Act
			var result = timezoneBL.ConvertToLocalDateTime(null, 120);

			//Assert
			Assert.AreEqual(result, null);
		}

		[Test]
		public void Test_ConvertToLocalDateTime_WhenInvalidObject_ShouldReturn_Null()
		{
			//Arrange
			var timezoneBL = new TimeZoneBL();

			//Act
			var result = timezoneBL.ConvertToLocalDateTime("3/27/test", 120);

			//Assert
			Assert.AreEqual(result, null);
		}

		// tests for ConvertToServerTimeZone method
		[Test]
		public void Test_ConvertToServerTimeZone()
		{
			//Arrange
			var timezoneBL = new TimeZoneBL();

			//Act
			var dateTime = new DateTime(2018, 3, 27, 14, 0, 0);
			var utcOffsetMinutes = 120;
			var result = timezoneBL.ConvertToServerTimeZone(dateTime, utcOffsetMinutes);

			//Assert
			Assert.AreEqual(result, TimeZoneInfo.ConvertTime(dateTime.AddMinutes(utcOffsetMinutes * -1), TimeZoneInfo.Utc, timezoneBL.ServerTimeZone));
		}

		[Test]
		public void Test_ConvertToServerTimeZone_WhenUTCOffsetMinutesIs0_ShouldReturn_DateTime()
		{
			//Arrange
			var timezoneBL = new TimeZoneBL();

			//Act
			var dateTime = new DateTime(2018, 3, 27, 10, 0, 0);
			var result = timezoneBL.ConvertToServerTimeZone(dateTime, 0);

			//Assert
			Assert.AreEqual(result, dateTime);
		}

		[Test]
		public void Test_ConvertToServerTimeZone_WhenDateTimeNull_ShouldReturn_Null()
		{
			//Arrange
			var timezoneBL = new TimeZoneBL();

			//Act
			var result = timezoneBL.ConvertToServerTimeZone(null, 120);

			//Assert
			Assert.AreEqual(result, null);
		}

		// test for ConvertDateTimeToString method
		[Test]
		public void Test_ConvertDateTimeToString_WhenDateTimeNull_ShouldReturn_Null()
		{
			//Arrange
			var timezoneBL = new TimeZoneBL();

			//Act
			var result = timezoneBL.ConvertDateTimeToString(null);

			//Assert
			Assert.AreEqual(result, null);
		}

		// tests for ConvertStringToDateTime method
		[Test]
		public void Test_ConvertStringToDateTime_WhenIvalidString_ShouldReturn_Null()
		{
			//Arrange
			var timezoneBL = new TimeZoneBL();

			//Act
			var result = timezoneBL.ConvertStringToDateTime("3/27/test");

			//Assert
			Assert.AreEqual(result, null);
		}

		[Test]
		public void Test_ConvertStringToDateTime_WhenNullString_ShouldReturn_Null()
		{
			//Arrange
			var timezoneBL = new TimeZoneBL();

			//Act
			var result = timezoneBL.ConvertStringToDateTime(null);

			//Assert
			Assert.AreEqual(result, null);
		}

		[Test]
		public void Test_ConvertToUnixFormat_When_Null_Input_Returns_Null()
		{
			//Arrange
			var timezoneBL = new TimeZoneBL();

			//Act
			var result = timezoneBL.ConvertToUnixFormat(null);

			//Assert
			Assert.IsNull(result);
		}

		[Test]
		public void Test_ConvertToUnixFormat()
		{
			//Arrange
			var timezoneBL = new TimeZoneBL();

			//Act
			var result = timezoneBL.ConvertToUnixFormat(new DateTime(1969, 12, 31, 23, 59, 0));

			//Assert
			Assert.AreEqual(result, -60);
		}
	}
}
