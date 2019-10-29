//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web.Http;
//using Gabriels.CRM.Common.Enums;
//using Gabriels.CRM.ApplicationService.Models;
//using System.Threading.Tasks;
//using Gabriels.CRM.BusinessLayer.Listings;

//namespace Gabriels.CRM.ApplicationService.Controllers.Listings
//{
//	public class ListingController : ApiController
//	{
//		private IListingsBL _listingsBL;

//		public ListingController(IListingsBL listingsBL)
//		{
//			_listingsBL = listingsBL;
//		}

//		public async Task<ProcessResult> Get(int idAccountGroup, int idWebsite, int searchType = 1, string idListings = null, string idMLS = null, string zip = null, string recordAttributes = null)
//		{
//			ElasticSearchType type;
//			if (Enum.IsDefined(typeof(ElasticSearchType), searchType))
//				type = (ElasticSearchType)searchType;
//			else
//				return new ProcessResult
//				{
//					Data = null,
//					Message = "Invalid value for searchType parameter.",
//					Success = false
//				};

//			if (idAccountGroup == 0 || idWebsite == 0 || searchType == (int)ElasticSearchType.Contacts)
//				return new ProcessResult
//				{
//					Data = null,
//					Message = "Invalid parameters.",
//					Success = false
//				};

//			var defaultRecordAttributes = new string[]
//												 {
//													 "meta.idWeb",
//													 "agents",
//													 "size.lot.imperial",
//													 "price",
//													 "account",
//													 "meta.website",
//													 "media.photos",
//													 "media.virtualTour",
//													 "media.videoTour"
//												 };
//			var fields = !string.IsNullOrEmpty(recordAttributes)
//								? recordAttributes.Split(',').Union(defaultRecordAttributes).ToArray()
//								: null;

//			Dictionary<string, object> filters = new Dictionary<string, object>();
//			if (!string.IsNullOrEmpty(idListings))
//				filters.Add("idlistings", idListings);

//			if (!string.IsNullOrEmpty(idMLS))
//				filters.Add("idmls", idMLS);

//			if (!string.IsNullOrEmpty(zip))
//				filters.Add("zip", zip);

//			var listings = new Gabriels.CRM.ApplicationService.Models.Listings();
//			return await listings.GetListings(idAccountGroup, idWebsite, filters, fields, type);
//		}		
//	}
//}
