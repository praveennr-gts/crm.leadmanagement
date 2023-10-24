using Newtonsoft.Json.Converters;

namespace Gabriels.CRM.BusinessLayer.Entities.Common
{
	public class CustomDateTimeFormatConverter : IsoDateTimeConverter
	{
		public CustomDateTimeFormatConverter()
		{
			DateTimeFormat = "yyyy’-‘MM’-‘dd’T’HH’:’mm’:’ss"; //"yyyy-MM-dd";
		}

		public CustomDateTimeFormatConverter(string format)
		{
			DateTimeFormat = format;
		}
	}
}
