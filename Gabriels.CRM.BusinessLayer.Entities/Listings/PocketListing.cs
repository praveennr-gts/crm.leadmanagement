using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
	public class PocketListing
	{		
		public string IdListing { get; set; }    
		public string IdActiveListing { get; set; }

		public string Title { get; set; }

		public bool AllowUpdate { get; set; }
		public bool Expired { get; set; }

		public string IdAgents { get; set; }
		public int IdAccount { get; set; }
		public int IdAccountGroup { get; set; }

		public string Account { get; set; }

		public string ZipCode { get; set; } 

		public bool Active { get; set; } 		

		public string AddrCity { get; set; }

		public string AddrCountry { get; set; }

		public string AddrCounty { get; set; } 

		public string AddrDisplay { get; set; } 

		public string AddrState { get; set; }

		public string AddrStateAbbr { get; set; }

		public string AddrZip { get; set; }

		public string Address { get; set; }

		public string AddressDisplay { get; set; }
		public string AddressFormatted { get; set; }
		
		public string Neighborhood { get; set; }

		public string AddrNeighborhood { get; set; }

		public string AddrNeighborhoodPrimary { get; set; }

		public string BathsCombined { get; set; }

		public string BathsFull { get; set; }

		public string BathsPartial { get; set; }

		public string Bedroom { get; set; }

		public string Category { get; set; }

		public string Channel { get; set; }

		public string CommentsLong { get; set; }

		public string CommentsShort { get; set; }		

		public string ContactEmail { get; set; }

		public string ContactName { get; set; }

		public string ContactPhone { get; set; }

		public string DecodeLifeStyle { get; set; }
		public string DecodeDataSourceType { get; set; }
		public string DecodePropertyType { get; set; }
		public string DataSourceType { get; set; }

		public string ExpirationDate { get; set; }

		public string IdWeb { get; set; }

		public string Price { get; set; }
		public double PriceUnformatted { get; set; }
		public string PricePer { get; set; }

		public string PropertyThumbnail { get; set; }

		public string PropertyThumbnailEncoded { get; set; }

		public string PropertyWebsiteURL { get; set; } // not sure where it is used

		public string RecordType { get; set; }

		public string SeoURL { get; set; }

		public string SqFeetInteriorDisplay { get; set; }

		public string VideoTour { get; set; }

		public string VirtualTour { get; set; }


		// fields to support current template tokens used by other listing types

		public string AdvertiserName { get; set; }

		public string IdMLS { get; set; }

		public string LotSizeDisplay { get; set; }

		public string OpenHouseDate { get; set;  }

		public string OpenHouseDate2 { get; set; }

		public string CommentsAlternative { get; set; }

		public string CommentsAlternativeShort { get; set; }

		public string BuiltYear { get; set; }

		public string UnitAptId { get; set; }

	}
}

