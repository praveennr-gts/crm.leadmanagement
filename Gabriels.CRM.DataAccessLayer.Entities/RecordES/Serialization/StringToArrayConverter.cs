using System;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Serialization
{
	class StringToArrayConverter : JsonConverter
	{
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			throw new NotImplementedException();
		}

		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			switch (reader.TokenType)
			{
				case JsonToken.String:
					return new[] { reader.Value.ToString() };
				case JsonToken.StartArray:
					return serializer.Deserialize(reader, objectType);
				default:
					return new string[0];
			}
		}

		public override bool CanWrite => false;

		public override bool CanConvert(Type objectType)
		{
			return false;
		}
	}
}
