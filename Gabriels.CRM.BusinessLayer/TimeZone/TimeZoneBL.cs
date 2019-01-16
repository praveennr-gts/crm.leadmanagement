using System;
using Gabriels.CRM.BusinessLayer.Base;

namespace Gabriels.CRM.BusinessLayer.TimeZone
{
	public class TimeZoneBL : BaseBL, ITimeZoneBL
	{
		// server time zone - EST
		public readonly TimeZoneInfo ServerTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");


		// converts datetime from server time zone (est) to local datetime based on the passed offset minutes from UTC
		public DateTime? ConvertToLocalDateTime(Object dateTimeObj, Int32 utcOffsetMinutes)
		{
			// if object is null, return null
			if (dateTimeObj == null) return null;

			// convert object to DateTime
			DateTime dateTime;
			try
			{
				dateTime = Convert.ToDateTime(dateTimeObj);
			}
			catch (Exception)
			{
				return null;
			}

			// if no offset minutes, return datetime
			if (utcOffsetMinutes == 0) return dateTime;

			// convert dateTime to UTC datetime
			var dateTimeUTC = dateTime.Kind.Equals(DateTimeKind.Unspecified) 
						? TimeZoneInfo.ConvertTime(dateTime, ServerTimeZone, TimeZoneInfo.Utc)
						: dateTime.ToUniversalTime();

			// return datetime with the offset minutes from UTC
			return dateTimeUTC.AddMinutes(utcOffsetMinutes);
		}


		// converts from local datetime to server time zone datetime
		public DateTime? ConvertToServerTimeZone(DateTime? dateTime, Int32 utcOffsetMinutes)
		{
			// if no value, return null
			if (!dateTime.HasValue) return null;

			// if no offset minutes, return datetime 
			if (utcOffsetMinutes == 0) return dateTime;

			// convert local datetime to UTC datetime by adding/substracting the passed offset minutes
			dateTime = dateTime.Value.AddMinutes(utcOffsetMinutes * -1);

			// return server time zone (EST) datetime by converting it from UTC datetime
			return TimeZoneInfo.ConvertTime(dateTime.Value, ((DateTime)dateTime).Kind.Equals(DateTimeKind.Local) ? TimeZoneInfo.Local : TimeZoneInfo.Utc, ServerTimeZone);
		}

		// converts from datetime to string with a specific format; if datetime has no value, return null
		public String ConvertDateTimeToString(DateTime? dateTime, String format = "yyyy-MM-dd HH:mm:ss")
		{
			return dateTime.HasValue ? dateTime.Value.ToString(format) : null;
		}

		// converts from string to datetime; if string can't be parsed, return null
		public DateTime? ConvertStringToDateTime(String dateTimeString)
		{
			DateTime dateTime;
			if (!DateTime.TryParse(dateTimeString, out dateTime))
				return null;

			return dateTime;
		}

		public double? ConvertToUnixFormat(DateTime? dateTime)
		{
			if (!dateTime.HasValue) return null;

			return dateTime.Value.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
		}
	}
}
