using AutoMapper;
using Gabriels.CRM.BusinessLayer.TimeZone;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;

namespace Gabriels.CRM.BusinessLayer.Listings.Mappers
{
    public class PocketListingInfoToPocketListingMapperProfile : Profile
    {
        public PocketListingInfoToPocketListingMapperProfile()
        {
            CreateMap<PocketListingInfo, PocketListing>()
                .ForMember(dst => dst.RecordType, map => map.ResolveUsing(src => "PocketListing"))
                .ForMember(dst => dst.AddrCity,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("AddrCity") &&
                                src.SourceListingInfo["AddrCity"] != null
                                    ? src.SourceListingInfo["AddrCity"]
                                    : string.Empty))
                .ForMember(dst => dst.AddrCountry,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("AddrCountry") &&
                                src.SourceListingInfo["AddrCountry"] != null
                                    ? src.SourceListingInfo["AddrCountry"]
                                    : string.Empty))
                .ForMember(dst => dst.AddrDisplay,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("AddrDisplay") &&
                                src.SourceListingInfo["AddrDisplay"] != null
                                    ? src.SourceListingInfo["AddrDisplay"]
                                    : string.Empty))
                .ForMember(dst => dst.AddrState,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("AddrState") &&
                                src.SourceListingInfo["AddrState"] != null
                                    ? src.SourceListingInfo["AddrState"]
                                    : string.Empty))
                .ForMember(dst => dst.AddrStateAbbr,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("AddrStateAbbr") &&
                                src.SourceListingInfo["AddrStateAbbr"] != null
                                    ? src.SourceListingInfo["AddrStateAbbr"]
                                    : string.Empty))
                .ForMember(dst => dst.AddrZip,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("AddrZip") &&
                                src.SourceListingInfo["AddrZip"] != null
                                    ? src.SourceListingInfo["AddrZip"]
                                    : string.Empty))
                .ForMember(dst => dst.Address,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("Address") &&
                                src.SourceListingInfo["Address"] != null
                                    ? src.SourceListingInfo["Address"]
                                    : string.Empty))
                .ForMember(dst => dst.AddressDisplay,
                    map => map.ResolveUsing(src =>
                    {
                        var addr = "";
                        if (src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("Address") &&
                            !string.IsNullOrEmpty(src.SourceListingInfo["Address"]))
                        {
                            addr = src.SourceListingInfo["Address"];

                        }
                        else if (src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("AddrDisplay") &&
                                 !string.IsNullOrEmpty(src.SourceListingInfo["AddrDisplay"]))
                        {
                            addr = src.SourceListingInfo["AddrDisplay"];
                        }

                        var addrCity = src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("AddrCity") &&
                                       !String.IsNullOrEmpty(src.SourceListingInfo["AddrCity"])
                            ? src.SourceListingInfo["AddrCity"]
                            : "";

                        var addrState = src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("AddrState") &&
                                        !String.IsNullOrEmpty(src.SourceListingInfo["AddrState"])
                            ? src.SourceListingInfo["AddrState"]
                            : "";

                        var addrZip = src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("AddrZip") &&
                                      !String.IsNullOrEmpty(src.SourceListingInfo["AddrZip"])
                            ? src.SourceListingInfo["AddrZip"]
                            : "";

                        var addrCountry = src.SourceListingInfo != null &&
                                          src.SourceListingInfo.ContainsKey("AddrCountry") &&
                                          !String.IsNullOrEmpty(src.SourceListingInfo["AddrCountry"])
                            ? src.SourceListingInfo["AddrCountry"]
                            : "";

                        var parts = new List<string> {addr, addrCity, addrState, addrZip, addrCountry};

                        return string.Join(", ", parts.Where(p => !string.IsNullOrWhiteSpace(p)).Distinct().ToArray());

                    }))
                .ForMember(dst => dst.AddressFormatted,
                    map => map.ResolveUsing(src =>
                    {
                        var addr = "";
                        if (src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("Address") &&
                            !string.IsNullOrEmpty(src.SourceListingInfo["Address"]))
                        {
                            addr = src.SourceListingInfo["Address"];

                        }
                        else if (src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("AddrDisplay") &&
                                 !string.IsNullOrEmpty(src.SourceListingInfo["AddrDisplay"]))
                        {
                            addr = src.SourceListingInfo["AddrDisplay"];
                        }

                        return addr.Replace("#", "");

                    }))
                .ForMember(dst => dst.AdvertiserName, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.AgentDirectoryEmails, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.AgentDirectoryNames, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.BathsFull,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("BathsFull") &&
                                src.SourceListingInfo["BathsFull"] != null && src.SourceListingInfo["BathsFull"] != "-1"
                                    ? src.SourceListingInfo["BathsFull"]
                                    : string.Empty))
                .ForMember(dst => dst.BathsPartial,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("BathsPartial") &&
                                src.SourceListingInfo["BathsPartial"] != null
                                    ? src.SourceListingInfo["BathsPartial"]
                                    : string.Empty))
                .ForMember(dst => dst.BathsCombined,
                    map => map.ResolveUsing(src =>
                    {
                        string bf = "0";
                        string bp = ".0";

                        if (src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("BathsFull") &&
                            src.SourceListingInfo["BathsFull"] != null && src.SourceListingInfo["BathsFull"] != "-1")
                        {
                            bf = src.SourceListingInfo["BathsFull"];
                        }
                        Int16 value;
                        if (src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("BathsPartial") &&
                            !String.IsNullOrEmpty(src.SourceListingInfo["BathsPartial"]) &&
                            Int16.TryParse(src.SourceListingInfo["BathsPartial"], out value))
                        {
                            if (value > 0) bp = ".5";
                        }
                        return bf + bp;

                    }))
                .ForMember(dst => dst.Bedroom,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("Bedroom") &&
                                src.SourceListingInfo["Bedroom"] != null
                                    ? src.SourceListingInfo["Bedroom"]
                                    : string.Empty))
                .ForMember(dst => dst.BuiltYear, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.Category,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("Category") &&
                                src.SourceListingInfo["Category"] != null
                                    ? src.SourceListingInfo["Category"]
                                    : string.Empty))
                .ForMember(dst => dst.Channel,
                    map => map.ResolveUsing(src =>
                    {
                        string displaychannel = "";
                        string channel = src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("Channel") &&
                                         src.SourceListingInfo["Channel"] != null
                            ? src.SourceListingInfo["Channel"]
                            : string.Empty;
                        string codeListingType = channel.Split('|')[0];
                        if (codeListingType.Length > 0)
                        {
                            codeListingType = codeListingType.Substring(0, 1).ToLower();
                        }
                        switch (codeListingType)
                        {
                            case "a":
                                displaychannel = "Rental Apartments";
                                break;
                            case "c":
                                displaychannel = "Sales Communities";
                                break;
                            case "s":
                                displaychannel = "Sales";
                                break;
                            case "r":
                                displaychannel = "Rentals";
                                break;
                        }
                        return displaychannel;

                    }))
                .ForMember(dst => dst.CodeMarketStatus, map => map.ResolveUsing(src => 0))
                .ForMember(dst => dst.CommentsAlternative, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.CommentsAlternativeShort, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.CommentsShort, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.CommentsLong,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("CommentsLong") &&
                                src.SourceListingInfo["CommentsLong"] != null
                                    ? src.SourceListingInfo["CommentsLong"]
                                    : string.Empty))
                .ForMember(dst => dst.ContactEmail,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("ContactEmail") &&
                                src.SourceListingInfo["ContactEmail"] != null
                                    ? src.SourceListingInfo["ContactEmail"]
                                    : string.Empty))
                .ForMember(dst => dst.ContactName,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("ContactName") &&
                                src.SourceListingInfo["ContactName"] != null
                                    ? src.SourceListingInfo["ContactName"]
                                    : string.Empty))
                .ForMember(dst => dst.ContactPhone,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("ContactPhone") &&
                                src.SourceListingInfo["ContactPhone"] != null
                                    ? src.SourceListingInfo["ContactPhone"]
                                    : string.Empty))
                .ForMember(dst => dst.DaysOnMarket, map => map.ResolveUsing(src => -1))
                .ForMember(dst => dst.ExpirationDate,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("ExpirationDate") &&
                                src.SourceListingInfo["ExpirationDate"] != null
                                    ? src.SourceListingInfo["ExpirationDate"]
                                    : string.Empty))
                .ForMember(dst => dst.DecodeLifeStyle, map => map.ResolveUsing(src =>
                {
                    string decodeLifeStyle = src.SourceListingInfo != null &&
                                                src.SourceListingInfo.ContainsKey("LifeStyle") &&
                                                src.SourceListingInfo["LifeStyle"] != null
                        ? src.SourceListingInfo["LifeStyle"]
                        : string.Empty;
                    return decodeLifeStyle.Split('|').Length > 1 ? decodeLifeStyle.Split('|')[1] : "";

                }))
                .ForMember(dst => dst.DecodeListingDescriptionType, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.DecodeMarketStatus, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.DecodeParking, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.DecodePropertyType, map => map.ResolveUsing(src =>
                {
                    string decodePropertyType = src.SourceListingInfo != null &&
                                                src.SourceListingInfo.ContainsKey("PropertyType") &&
                                                src.SourceListingInfo["PropertyType"] != null
                        ? src.SourceListingInfo["PropertyType"]
                        : string.Empty;
                    return decodePropertyType.Split('|').Length > 1 ? decodePropertyType.Split('|')[1] : "";

                }))
                .ForMember(dst => dst.DecodeListingDescriptionType, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.Expired, map => map.ResolveUsing(src => false))
                .ForMember(dst => dst.DripMarketingCampaigns, map => map.ResolveUsing(src => new string[] {}))
                .ForMember(dst => dst.GeoLatLng, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.GeoLatLng, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.IdAccount, map => map.ResolveUsing(src => src.IdAccount))
                .ForMember(dst => dst.IdAccountGroup, map => map.ResolveUsing(src => src.IdAccountGroup))
                .ForMember(dst => dst.IdActiveListing, map => map.ResolveUsing(src => src.IdActiveListing))
                .ForMember(dst => dst.IdListing, map => map.ResolveUsing(src => src.IdPocketListing))
                .ForMember(dst => dst.AllowUpdate, map => map.ResolveUsing(src => src.AllowUpdate))
                .ForMember(dst => dst.IdAgents, map => map.ResolveUsing(src => src.IdAgent ?? string.Empty))
                .ForMember(dst => dst.IdBroker, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.IdMLS, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.IdWeb,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("IdWeb") &&
                                src.SourceListingInfo["IdWeb"] != null
                                    ? src.SourceListingInfo["IdWeb"]
                                    : string.Empty))
                .ForMember(dst => dst.Inclusions, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.LotSizeDisplay, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.MonthlyCCMaintenance, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.MonthlyCCMaintenanceUnformatted, map => map.ResolveUsing(src => 0))
                .ForMember(dst => dst.NameCountryISO3, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.Neighborhood, map => map.ResolveUsing(src =>
                {
                    string addrNeigh = src.SourceListingInfo != null &&
                                       src.SourceListingInfo.ContainsKey("AddrNeighborhood") &&
                                       src.SourceListingInfo["AddrNeighborhood"] != null
                        ? src.SourceListingInfo["AddrNeighborhood"]
                        : string.Empty;
                    var neighborhoods = addrNeigh.Split('^');
                    return String.Join(",", neighborhoods.Select(n => n.Split(':')[0]).ToArray());

                }))
                .ForMember(dst => dst.OpenHouse, map => map.ResolveUsing(src => new string[] {}))
                .ForMember(dst => dst.OpenHouseDate, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.OpenHouseDate2, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.OpenHouseDate3, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.OpenHouseDate4, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.OpenHouseTime, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.OpenHouseTime2, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.OpenHouseTime3, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.OpenHouseTime4, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.PostedDaysAgo, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.RealEstateTaxAnnual, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.RealEstateTaxMonthlyUnformatted, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.SeoURL, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.SqFeetInteriorDisplay,
                    map =>
                        map.ResolveUsing(
                            src =>
                                src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("SqFeetInterior") &&
                                src.SourceListingInfo["SqFeetInterior"] != null
                                    ? src.SourceListingInfo["SqFeetInterior"]
                                    : string.Empty))
                .ForMember(dst => dst.Subdivision, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.VideoTour, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.VirtualTour, map => map.ResolveUsing(src => string.Empty))
                .ForMember(dst => dst.Price, map => map.ResolveUsing(src =>
                {
                    double price = 0;
                    if (src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("Price") &&
                        src.SourceListingInfo["Price"] != null &&
                        double.TryParse(src.SourceListingInfo["Price"], out price))
                    {
                        return string.Format("{0:C}", price);
                    }
                    return string.Empty;

                }))
                .ForMember(dst => dst.PriceUnformatted, map =>
                    map.ResolveUsing(src =>
                    {
                        double price = 0;
                        if (src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("Price") &&
                            src.SourceListingInfo["Price"] != null &&
                            double.TryParse(src.SourceListingInfo["Price"], out price))
                        {
                            return price;
                        }

                        return 0;
                    }))
                .ForMember(dst => dst.PropertyThumbnail, map =>
                    map.ResolveUsing(src =>
                    {
                        string photos = src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("Photos") &&
                                        src.SourceListingInfo["Price"] != null
                            ? src.SourceListingInfo["Price"]
                            : string.Empty;

                        if (photos.Length > 0)
                        {
                            var temp = photos.Split('^');
                            return temp.Length > 0 ? temp[0] : string.Empty;
                        }

                        return string.Empty;
                    }))
                .ForMember(dst => dst.Photos, map =>
                    map.ResolveUsing(src =>
                    {
                        string temp = src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("Photos") &&
                                      src.SourceListingInfo["Photos"] != null
                            ? src.SourceListingInfo["Photos"]
                            : string.Empty;
                        List<KeyValuePair<int, string>> photos = new List<KeyValuePair<int, string>>();
                        if (!String.IsNullOrEmpty(temp))
                        {
                            string[] tempPhotos = temp.Split('^');
                            photos.AddRange(tempPhotos.Select((t, j) => new KeyValuePair<int, string>(j + 1, t)));
                        }
                        return photos;

                    }))
                .ForMember(dst => dst.Photos, map =>
                    map.ResolveUsing(src =>
                    {
                        string temp = src.SourceListingInfo != null && src.SourceListingInfo.ContainsKey("Photos") &&
                                      src.SourceListingInfo["Photos"] != null
                            ? src.SourceListingInfo["Photos"]
                            : string.Empty;
                        List<KeyValuePair<int, string>> photos = new List<KeyValuePair<int, string>>();
                        if (!String.IsNullOrEmpty(temp))
                        {
                            string[] tempPhotos = temp.Split('^');
                            photos.AddRange(
                                tempPhotos.Select(
                                    (t, j) => new KeyValuePair<int, string>(j + 1, HttpUtility.UrlEncode(t))));
                        }
                        return photos;

                    }));

        }
    }
}

