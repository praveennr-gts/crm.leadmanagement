using System.Collections.Generic;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
	public class PocketListingInfo : IEntity
	{
		
		public int IdPocketListing { get; set; }
		public string IdActiveListing { get; set; }
		public string Title { get; set; }

		public bool AllowUpdate { get; set; }
		
		public string IdAgent { get; set; }
		public int IdAccount { get; set; }
		public int IdAccountGroup { get; set; }

		public string AccountHierarchy { get; set; }		

		public bool Active { get; set; } 		

		public string AddrCity { get; set; } 

		public string AddrCountry { get; set; } 

		public string AddrCounty { get; set; } 

		public string AddrDisplay { get; set; }  

		public string AddrState { get; set; } 

		public string AddrStateAbbr { get; set; } 

		public string AddrZip { get; set; } 

		public string Address { get; set; } 
	
		public string AddrNeighborhood { get; set; } 
		public string AddrNeighborhoodPrimary { get; set; }  

		public string BathsFull { get; set; } 

		public string BathsPartial { get; set; }

		public string Bedroom { get; set; }

		public string Category { get; set; }

		public string Channel { get; set; }

		public string CommentsLong { get; set; }
		public string CommentsAlternative { get; set; }

		public string AdvertiserName { get; set; }
		public string LotSize { get; set; }

		public string OpenHouseDate { get; set; }
		public string OpenHouseDate2 { get; set; }

		public string UnitAptId { get; set; }

		public string ContactEmail { get; set; } 

		public string ContactName { get; set; }

		public string ContactPhone { get; set; } 

		public string LifeStyle { get; set; } 

		public string DataSourceType { get; set; } 

		public string PropertyType { get; set; } 

		public string ExpirationDate { get; set; } 

		public bool Expired { get; set; } 

		public string IdWeb { get; set; } 
		
		public string Price { get; set; }
		
		public string PricePer { get; set; } 

		public string PropertyThumbnail { get; set; } 

		public string SqFeetInterior { get; set; }

		public string BuiltYear { get; set; }

		public string VideoTour { get; set; }

		public string VirtualTour { get; set; }
	}
}


