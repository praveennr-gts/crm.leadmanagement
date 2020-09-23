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

		public override object ReadJson(JsonReader reader, Type objectType, object existingValue,
			JsonSerializer serializer)
		{
			if (reader.TokenType == JsonToken.String)
			{
				return new[] {reader.Value.ToString()};
			}
			else if (reader.TokenType == JsonToken.StartArray)
			{
				return serializer.Deserialize(reader, objectType);
			}
			else
			{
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
