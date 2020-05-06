using System;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Sales.Elements.Abstract;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing.Elements
{
	public class ListingDate : SalesDateBase
	{
		[JsonProperty("soldOrRented")]
		public DateTime? SoldOrRented { get; set; }
	}
}