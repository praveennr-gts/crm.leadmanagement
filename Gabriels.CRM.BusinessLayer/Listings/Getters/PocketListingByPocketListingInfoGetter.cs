using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Newtonsoft.Json;

namespace Gabriels.CRM.BusinessLayer.Listings.Getters
{
    public class PocketListingByPocketListingInfoGetter : BaseBL, IPocketListingByPocketListingInfoGetter
    {
        private const int NoOfPhotos = 6;

        private readonly IApplicationUserProvider _applicationUserProvider;

        public PocketListingByPocketListingInfoGetter(IApplicationUserProvider applicationUserProvider)
        {
           _applicationUserProvider = applicationUserProvider;
        }

        public PocketListing GetPocketListing(PocketListingInfo pocketListingInfo)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            Website website = user.Website;

            pocketListingInfo.SourceListingInfo = new Dictionary<string, string>();
            

            try
            {
                pocketListingInfo.SourceListingInfo =
                    JsonConvert.DeserializeObject<Dictionary<string, string>>(pocketListingInfo.ListingInfo);

                var pocketListing = Mapper.Map<PocketListing>(pocketListingInfo);
                if (!string.IsNullOrEmpty(pocketListing.IdActiveListing) && !string.IsNullOrEmpty(website.WebsiteUrl))
                {
                    pocketListing.SeoURL = string.Format("http://{0}/id/{1}", website.WebsiteUrl, pocketListing.IdActiveListing);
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
                ExceptionLogger.LogException(new CRMException(string.Format("Could not deserialize listing info into dictionary. JSON is: {0}", pocketListingInfo.ListingInfo), ex));
            }

            return new PocketListing();
        }
       
    }
}
