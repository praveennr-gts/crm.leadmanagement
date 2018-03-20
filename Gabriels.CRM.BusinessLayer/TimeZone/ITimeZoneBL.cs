using System;

namespace Gabriels.CRM.BusinessLayer.TimeZone
{
	public interface ITimeZoneBL
	{
		DateTime? ConvertToLocalDateTime(Object dateTimeObj, Int32 utcOffsetMinutes);
		DateTime? ConvertToServerTimeZone(DateTime? dateTime, Int32 utcOffsetMinutes);
		String ConvertDateTimeToString(DateTime? dateTime);
		DateTime? ConvertStringToDateTime(String dateTimeString);
	}
}
