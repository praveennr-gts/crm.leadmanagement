using System;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common.Abstract;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Record.Abstract;
using Nest;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Record
{
	// TODO: DAL. ES. JsonProperty seems to be ignored by ES. Need to find a way to define the json property name without relying on the property name. Renaming a property at the moment will cause elastic query generation to fail (both query and response will use the actual property name).

	// DO NOT CHANGE CURRENT PROPERTY NAMES. THEY ARE ONE-TO-ONE MATCH WITH THE ES JSON!

	// https://confluence.gabriels.net/display/TECH/AWS

	public class RawRecord : IRawRecord
	{
		[JsonProperty("id")]
		public string Id { get; set; }

		[JsonProperty("idClient")]
		public int[] IdClient { get; set; }

		[JsonProperty("account")]
		public string Account { get; set; }

		[Nested]
		[JsonProperty("addresses")]
		public Address[] Addresses { get; set; }

		[Nested]
		[JsonProperty("media")]
		public MediaBase Media { get; set; }

		[Nested]
		[JsonProperty("meta")]
		public MetaBase Meta { get; set; }

		/// <summary>
		/// Coordinates as array: [longitude, latitude]
		/// </summary>
		[JsonProperty("location")]
		public float[] Location { get; set; }

		[JsonProperty("timestamp")]
		public DateTime Timestamp { get; set; }
	}
}