using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Listings.Getters
{
	public class PocketListingByPocketListingInfoGetter : BaseBL, IPocketListingByPocketListingInfoGetter
	{
		private const int NoOfPhotos = 6;

		public PocketListing GetPocketListing(PocketListingInfo pocketListingInfo)
		{
			pocketListingInfo.SourceListingInfo = new Dictionary<string, string>();

			try
			{
				pocketListingInfo.SourceListingInfo =
					JsonConvert.DeserializeObject<Dictionary<string, string>>(pocketListingInfo.ListingInfo);

				var pocketListing = Mapper.Map<PocketListing>(pocketListingInfo);
				if (!string.IsNullOrWhiteSpace(pocketListing.IdActiveListing))
				{
					pocketListing.SeoURL = $"/ListingDetail/{pocketListing.IdActiveListing}";
				}

				if (pocketListing.Photos.Count >= NoOfPhotos)
				{
					pocketListing.Photos = pocketListing.Photos.Take(NoOfPhotos).ToList();
					pocketListing.PhotosUrlEncoded = pocketListing.PhotosUrlEncoded.Take(NoOfPhotos).ToList();
				}

				return pocketListing;

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"Could not deserialize listing info into dictionary. JSON is: {pocketListingInfo.ListingInfo}",
					ex));
			}

			return new PocketListing();
		}
	}
}