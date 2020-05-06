using System;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Sales.Elements.Abstract
{
	public abstract class SalesDateBase
	{
		[JsonProperty("added")]
		public DateTime? Added { get; set; }

		[JsonProperty("lastUpdated")]
		public DateTime? LastUpdated { get; set; }
	}
}