using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Gabriels.CRM.LeadCore.Utilities;
using System.Web;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
    public class Listing
    {
        #region Fields and Properties
        
        private Dictionary<string, string> _EneListing = new Dictionary<string, string>();
        private Dictionary<string, string> _Source = new Dictionary<string, string>();
        // private Dictionary<string, string> _ExtraInfo = new Dictionary<string, string>();
        private bool _UsePriceLocal = false;
       
        
        //"AgentDirectoryNames",
        //"AgentDirectoryEmails",
        //"AgentDirectoryPhonePrimaries",
        //"AgentDirectoryPhoneSecondaries",
        //"AgentDirectorySubDomains",
        //"AgentDirectoryTitles",

        
        public string ContactName
        {
            get { return !_EneListing.ContainsKey("ContactName") ? "" : Convert.ToString(_EneListing["ContactName"]); }
            set { }
        }
        public string ContactPhone
        {
            get { return !_EneListing.ContainsKey("ContactPhone") ? "" : Convert.ToString(_EneListing["ContactPhone"]); }
            set { }
        }
   
        public string ContactEmail
        {
            get { return !_EneListing.ContainsKey("ContactEmail") ? "" : Convert.ToString(_EneListing["ContactEmail"]); }
            set { }
        }
        public string ExpirationDate
        {
            get { return !_EneListing.ContainsKey("ExpirationDate") ? "" : Convert.ToString(_EneListing["ExpirationDate"]); }
            set { }
        }
        public string Category
        {
            get { return !_EneListing.ContainsKey("Category") ? "" : Convert.ToString(_EneListing["Category"]); }
            set { }
        }

        public string DateNewGTS
        {
            
            get
            {

                DateTime date = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
				var timezoneBL = Container.Resolve<ITimeZoneBL>();

                return !_EneListing.ContainsKey("DateNewGTS") ?
					"" : timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(date.AddMilliseconds(Convert.ToDouble(_EneListing["DateNewGTS"])), AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy");
            }
            set { }
            
        }
        public string DateNewSource
        {

            get
            {
                DateTime date = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
				var timezoneBL = Container.Resolve<ITimeZoneBL>();

                return !_EneListing.ContainsKey("DateNewSource") ?
					"" : timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(date.AddMilliseconds(Convert.ToDouble(_EneListing["DateNewSource"])), AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy");
            }
            set { }

        }

        public bool Expired
        {
            get
            {
                DateTime sevenDaysAgo = DateTime.Now.AddDays(-7);
                double sevenDaysAgoLoaded =
                    sevenDaysAgo.ToUniversalTime().Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).
                        TotalMilliseconds;
                if (_EneListing.ContainsKey("DateLastLoaded"))
                {
                   return Convert.ToDouble(_EneListing["DateLastLoaded"]) >= sevenDaysAgoLoaded;
                }
                return false;
            }
        }

        public string PropertyThumbnail { get { return !_EneListing.ContainsKey("PropertyThumbnail") ? "" : Convert.ToString(_EneListing["PropertyThumbnail"]); } set { }
        }
        
        public string RecordType { get { return !_EneListing.ContainsKey("RecordType") ? "" : Convert.ToString(_EneListing["RecordType"]); } set { }
        }
        
        public string Address { get { return !_EneListing.ContainsKey("Address") ? "" : Convert.ToString(_EneListing["Address"]); } set { }
        }
        public string AddrDisplay
        {
            get { return !_EneListing.ContainsKey("AddrDisplay") ? "" : Convert.ToString(_EneListing["AddrDisplay"]); }
            set { }
        }
        public string AddressDisplay
        {
            get
            {
                string addr = !String.IsNullOrEmpty(Address)? Address : AddrDisplay;
                addr = String.Format("{0} {1}", addr, (_EneListing.ContainsKey("UnitAptId") ? ", apt." + Convert.ToString(_EneListing["UnitAptId"]) : ""));
                List<string> parts = new List<string> { addr, AddrCity, AddrStateAbbr, AddrZip };
                return String.Join( ", ", parts.Where(Part => !string.IsNullOrWhiteSpace(Part)).Distinct().ToArray());
                
            }
        }


        public string AddressFormatted
        {
            get
            {
                string addr = !String.IsNullOrEmpty(Address) ? Address : AddrDisplay;
                return (String.IsNullOrEmpty(addr) ? "" : addr.Replace("#", ""));
            }
        }
        public string RealEstateTaxAnnual
        {
            get
            {
                return _EneListing.ContainsKey("RealEstateTaxAnnual")
                           ? String.Format("{0:C}", Convert.ToDouble(_EneListing["RealEstateTaxAnnual"]))
                           : "";
            }
            set { }
        }
        public Double RealEstateTaxMonthlyUnformatted
        {
            get
            {
                return (!_EneListing.ContainsKey("RealEstateTaxAnnual") || String.IsNullOrEmpty(Convert.ToString(_EneListing["RealEstateTaxAnnual"]))) ? 0 : Convert.ToDouble(_EneListing["RealEstateTaxAnnual"]) / 12;
            }
            set { }
        }
        public string RealEstateTaxMonthly
        {
            get
            {
                return _EneListing.ContainsKey("RealEstateTaxAnnual")
                           ? String.Format("{0:C}", Convert.ToDouble(_EneListing["RealEstateTaxAnnual"]) / 12)
                           : "";
            }
            set { }
        }
        public Double MonthlyCCMaintenanceUnformatted
        {
            get
            {
                return (!_EneListing.ContainsKey("MonthlyCCMaintenance") || String.IsNullOrEmpty(Convert.ToString(_EneListing["MonthlyCCMaintenance"]))) ? 0 : Convert.ToDouble(_EneListing["MonthlyCCMaintenance"]);
            }
            set { }
        }
        public string MonthlyCCMaintenance
        {
            get
            {
                return _EneListing.ContainsKey("MonthlyCCMaintenance")
                           ? String.Format("{0:C}", Convert.ToDouble(_EneListing["MonthlyCCMaintenance"]))
                           : "";
            }
            set { }
        }
        public string GeoLatLng
        {
            get
            {
                return _EneListing.ContainsKey("GeoLatLng")
                           ? Convert.ToString(_EneListing["GeoLatLng"])
                           : "";
            }
            set { }
        }
        public Double RealEstateTaxAnnualUnformatted
        {
            get
            {
                return (!_EneListing.ContainsKey("RealEstateTaxAnnual") || String.IsNullOrEmpty(Convert.ToString(_EneListing["RealEstateTaxAnnual"]))) ? 0 : Convert.ToDouble(_EneListing["RealEstateTaxAnnual"]);
            }
            set { }
        }

        public string Price
        {
            get
            {
                try
                {
                    string priceField = _UsePriceLocal ? "PriceLocal" : "Price";
                    return _EneListing.ContainsKey("PriceDisplay")
                                ? Convert.ToString(_EneListing["PriceDisplay"])
                                : (!_EneListing.ContainsKey(priceField) || String.IsNullOrEmpty(Convert.ToString(_EneListing[priceField])))
                                    ? "" : FormatCurrency((!_EneListing.ContainsKey("PriceLocalCurrency")
                                      ? "USD" : Convert.ToString(_EneListing["PriceLocalCurrency"])), Convert.ToDouble(_EneListing[priceField]));
                }catch(Exception ex)
                {
                    return "";
                }
             
            }
            set { }
        }
        
        public Double PriceUnformatted
        {
         get
            {
                try
                {
                    string priceField = _UsePriceLocal ? "PriceLocal" : "Price";
                    return (!_EneListing.ContainsKey(priceField) || String.IsNullOrEmpty(Convert.ToString(_EneListing[priceField]))) ? 0 : Convert.ToDouble(_EneListing[priceField]);
                }
                catch (Exception ex)
                {
                    return 0;
                }

            }
            set { }
        }

        public string AddrStateAbbr { get { return !_EneListing.ContainsKey("AddrStateAbbr") ? "" : Convert.ToString(_EneListing["AddrStateAbbr"]); } set { }
        }
        public string AddrState
        {
            get { return !_EneListing.ContainsKey("AddrState") ? "" : Convert.ToString(_EneListing["AddrState"]).Split(':')[0]; }
            set { }
        }
        public string AddrCity
        {
            get { return !_EneListing.ContainsKey("AddrCity") ? "" : Convert.ToString(_EneListing["AddrCity"]).Split(':')[0]; }
            set { }
        }
        public string AddrZip { get { return !_EneListing.ContainsKey("AddrZip") ? "" : Convert.ToString(_EneListing["AddrZip"]); } set { }
        }
        
        public string NameCountryISO3 { get { return !_EneListing.ContainsKey("NameCountryISO3") ? "" : Convert.ToString(_EneListing["NameCountryISO3"]); } set { }
        }
        public string AddrCountry
        {
            get { return !_EneListing.ContainsKey("AddrCountry") ? "" : Convert.ToString(_EneListing["AddrCountry"]).Split(':')[0]; }
            set { }
        }
        public string LotSizeDisplay
        {
            get { return !_EneListing.ContainsKey("LotSizeDisplay") ? "" : Convert.ToString(_EneListing["LotSizeDisplay"]); }
            set { }
        }
        public string SqFeetInteriorDisplay
        {
            get { return !_EneListing.ContainsKey("SqFeetInteriorDisplay") ? "" : Convert.ToString(_EneListing["SqFeetInteriorDisplay"]); }
            set { }
        }
        public string Inclusions
        {
            get { return !_EneListing.ContainsKey("DecodePopularFeature") ? "" : Convert.ToString(_EneListing["DecodePopularFeature"]).Replace("^", ","); }
            set { }
        }
        public string DecodeListingDescriptionType
        {
            get { return !_EneListing.ContainsKey("DecodeListingDescriptionType") ? "" : Convert.ToString(_EneListing["DecodeListingDescriptionType"]).Replace("^", ","); }
            set { }
        }
        public string BathsFull
        {
            get { return ((!_EneListing.ContainsKey("BathsFull")) || (_EneListing["BathsFull"]=="-1")) ? "" : Convert.ToString(_EneListing["BathsFull"]); }
            set { }
        }
        
        public string BathsPartial { get { return !_EneListing.ContainsKey("BathsPartial") ? "" : Convert.ToString(_EneListing["BathsPartial"]); } set { }
        }
        public string BathsCombined
        {
            get
            {
                string bf = "0";
                string bp = ".0";

                if ((_EneListing.ContainsKey("BathsFull")) && (_EneListing["BathsFull"] != "-1"))
                {
                    bf = Convert.ToString(_EneListing["BathsFull"]);
                }
                Int16 value;
                if (_EneListing.ContainsKey("BathsPartial") && Int16.TryParse(_EneListing["BathsPartial"], out value))
                {
                    if(value > 0 ) bp = ".5";

                }
                return bf + bp;
            }

            set { }
        }
        
        public string Bedroom {
            get { return ((!_EneListing.ContainsKey("Bedroom")) || (_EneListing["Bedroom"] == "-1")) ? "" : Convert.ToString(_EneListing["Bedroom"]); }
            set { }
        }
        
        public string BuiltYear { get { return !_EneListing.ContainsKey("BuiltYear") ? "" : Convert.ToString(_EneListing["BuiltYear"]); } set { }
        }

        private string _commentsLong = null;
        public string CommentsLong
        {
            get
            {
                if(this._ListingInfo.Defined)
                {
                    return  this._ListingInfo.CommentsLong;

                }else
                {
                    return _commentsLong ?? ((!_EneListing.ContainsKey("CommentsLong")) ? "" : Convert.ToString(_EneListing["CommentsLong"]));
                }
                
                
            }
            set { _commentsLong = value; }
        }
       
        public string CommentsShort
        {
            get { return !_EneListing.ContainsKey("CommentsShort") ? "" : Convert.ToString(_EneListing["CommentsShort"]); }
            set { }
        }
        public string CommentsAlternative
        {
            get { return !_EneListing.ContainsKey("CommentsAlternative") ? "" : Convert.ToString(_EneListing["CommentsAlternative"]); }
            set { }
        }
        public string CommentsAlternativeShort
        {
            get { return !_EneListing.ContainsKey("CommentsAlternativeShort") ? "" : Convert.ToString(_EneListing["CommentsAlternativeShort"]); }
            set { }
        }
        
        
        
        public int DaysOnMarket { get { return !_EneListing.ContainsKey("DaysOnMarket") ? -1 : Convert.ToInt32(_EneListing["DaysOnMarket"]); } set { }
        }

        public int CodeMarketStatus
        {
            get { return !_EneListing.ContainsKey("CodeMarketStatus") ? -1 : Convert.ToInt32(_EneListing["CodeMarketStatus"]); }
            set { }
        }

        public string DecodeParking
        {
            get { return !_EneListing.ContainsKey("DecodeParking") ? "" : Convert.ToString(_EneListing["DecodeParking"]); }
            set { }
        }

        public string DecodeMarketStatus
        {
            get { return !_EneListing.ContainsKey("DecodeMarketStatus") ? "" : Convert.ToString(_EneListing["DecodeMarketStatus"]); }
            set { }
        }

        public string AgentDirectoryName
        {
            get
            {
                string name = ((!_EneListing.ContainsKey("AgentDirectoryNames")) ? "" : Convert.ToString(_EneListing["AgentDirectoryNames"]));
                return (!name.Contains("^")) ? name : name.Split('^')[0];
               

            }
            set { }
        }
        public string AgentDirectoryNames
        {
            get
            {
                string name = ((!_EneListing.ContainsKey("AgentDirectoryNames")) ? "" : Convert.ToString(_EneListing["AgentDirectoryNames"]));
                return name; 

            }
            set { }
        }


        public List<ListingAgent> ContactListingAgentInfo { get; set; }

        public string AgentDirectoryEmail
        {
            get
            {
                string name = ((!_EneListing.ContainsKey("AgentDirectoryEmails")) ? "" : Convert.ToString(_EneListing["AgentDirectoryEmails"]));
                return (!name.Contains("^")) ? name : name.Split('^')[0];
            }
            set { }
        }
        public string AgentDirectoryEmails
        {
            get
            {
                string email = ((!_EneListing.ContainsKey("AgentDirectoryEmails")) ? null : Convert.ToString(_EneListing["AgentDirectoryEmails"]));
                return email;
            }
            set { }
        }

        public string OpenHouseDate
        {
            get
            {
                //if (this._ListingInfo.OpenHouse == 1 )
                //{
                //    return this._ListingInfo.OpenHouse1Date;
                //}else
                //{
                    double date1 = ((!_EneListing.ContainsKey("OpenHouse1Date")) ? 0 : Convert.ToDouble(_EneListing["OpenHouse1Date"]));
                    return GetOpenHouseDateTime(date1, "");
                //}
                
            }
        }
        public string OpenHouseDate2
        {
            get
            {
                //if (this._ListingInfo.OpenHouse == 1)
                //{
                //    return this._ListingInfo.OpenHouse2Date;
                //}else
                //{
                    double date2 = ((!_EneListing.ContainsKey("OpenHouse2Date")) ? 0 : Convert.ToDouble(_EneListing["OpenHouse2Date"]));
                    return GetOpenHouseDateTime(date2, "");
                //}
               
            }
        }

        public string OpenHouseDate3
        {
            get
            {
                //if (this._ListingInfo.OpenHouse == 1)
                //{
                //    return this._ListingInfo.OpenHouse3Date;
                //}else
                //{
                    double date3 = ((!_EneListing.ContainsKey("OpenHouse3Date")) ? 0 : Convert.ToDouble(_EneListing["OpenHouse3Date"]));
                    return GetOpenHouseDateTime(date3, "");
                //}
                
            }
        }
        public string OpenHouseDate4
        {
            get
            {
                //if (this._ListingInfo.OpenHouse == 1 )
                //{
                //    return this._ListingInfo.OpenHouse4Date;
                //}else
                //{
                    double date4 = ((!_EneListing.ContainsKey("OpenHouse4Date")) ? 0 : Convert.ToDouble(_EneListing["OpenHouse4Date"]));
                    return GetOpenHouseDateTime(date4, "");
                //}
                
            }
        }

        public string OpenHouseTime
        {
            get
            {
                //if (this._ListingInfo.OpenHouse == 1)
                //{
                //    return this._ListingInfo.OpenHouse1Time;
                //}else
                //{
                    return ((!_EneListing.ContainsKey("OpenHouse1Time"))
                           ? ""
                           : Convert.ToString(_EneListing["OpenHouse1Time"]));
                //}
               
            }
        }
        public string OpenHouseTime2
        {
            get
            {
                //if (this._ListingInfo.OpenHouse == 1)
                //{
                //    return this._ListingInfo.OpenHouse2Time;
                //}
                //else
                //{
                    return ((!_EneListing.ContainsKey("OpenHouse2Time"))
                                ? ""
                                : Convert.ToString(_EneListing["OpenHouse2Time"]));
                //}
            }
        }

        public string OpenHouseTime3
        {
            get
            {
                //if (this._ListingInfo.OpenHouse == 1)
                //{
                //    return this._ListingInfo.OpenHouse3Time;
                //}
                //else
                //{
                    return ((!_EneListing.ContainsKey("OpenHouse3Time"))
                                ? ""
                                : Convert.ToString(_EneListing["OpenHouse3Time"]));
                //}
            }
        }
        public string OpenHouseTime4
        {
            get
            {
                //if (this._ListingInfo.OpenHouse == 1)
                //{
                //    return this._ListingInfo.OpenHouse4Time;
                //}
                //else
                //{
                    return ((!_EneListing.ContainsKey("OpenHouse4Time"))
                                ? ""
                                : Convert.ToString(_EneListing["OpenHouse4Time"]));
                //}
            }
        }

        public string[] OpenHouse
        {
            get
            {
                List<string> datestimes = new List<string>();
                //if(this._ListingInfo.OpenHouse==1)
                //{
                //    datestimes.Add(string.Format("{0} {1}", this._ListingInfo.OpenHouse1Date, this._ListingInfo.OpenHouse1Time));
                //    datestimes.Add(string.Format("{0} {1}", this._ListingInfo.OpenHouse2Date, this._ListingInfo.OpenHouse2Time));
                //    datestimes.Add(string.Format("{0} {1}", this._ListingInfo.OpenHouse3Date, this._ListingInfo.OpenHouse3Time));
                //    datestimes.Add(string.Format("{0} {1}", this._ListingInfo.OpenHouse4Date, this._ListingInfo.OpenHouse4Time));
                //}
                //else
                //{
                    double date1 = ((!_EneListing.ContainsKey("OpenHouse1Date")) ? 0 : Convert.ToDouble(_EneListing["OpenHouse1Date"]));
                    string time1 = ((!_EneListing.ContainsKey("OpenHouse1Time")) ? "" : " " + Convert.ToString(_EneListing["OpenHouse1Time"]));
                    string dt1 = GetOpenHouseDateTime(date1, time1);

                    datestimes.Add(dt1);

                    double date2 = ((!_EneListing.ContainsKey("OpenHouse2Date")) ? 0 : Convert.ToDouble(_EneListing["OpenHouse2Date"]));
                    string time2 = ((!_EneListing.ContainsKey("OpenHouse2Time")) ? "" : " " + Convert.ToString(_EneListing["OpenHouse2Time"]));
                    string dt2 = GetOpenHouseDateTime(date2, time2);

                    datestimes.Add(dt2);

                    double date3 = ((!_EneListing.ContainsKey("OpenHouse3Date")) ? 0 : Convert.ToDouble(_EneListing["OpenHouse3Date"]));
                    string time3 = ((!_EneListing.ContainsKey("OpenHouse3Time")) ? "" : " " + Convert.ToString(_EneListing["OpenHouse3Time"]));
                    string dt3 = GetOpenHouseDateTime(date3, time3);

                    datestimes.Add(dt3);


                    double date4 = ((!_EneListing.ContainsKey("OpenHouse4Date")) ? 0 : Convert.ToDouble(_EneListing["OpenHouse4Date"]));
                    string time4 = ((!_EneListing.ContainsKey("OpenHouse4Time")) ? "" : " " + Convert.ToString(_EneListing["OpenHouse4Time"]));
                    string dt4 = GetOpenHouseDateTime(date4, time4);

                    datestimes.Add(dt4);
                //}

                return datestimes.Where(S => !string.IsNullOrWhiteSpace(S)).Distinct().ToArray();
            }
            set { }
        }


        public string AdvertiserName
        {
            get
            {
                return ((!_EneListing.ContainsKey("AdvertiserName")) ? "" : Convert.ToString(_EneListing["AdvertiserName"]));
                
            }
            set { }
        }
        public string PostedDaysAgo
        {
            get
            {
                
            switch(DaysOnMarket)
            {
                case -1:
                    return "";
                case 0:
                    return "Today";
                case 1:
                    return "Yesterday";
                default:
                    return String.Format("{0} days ago", DaysOnMarket);
            }
            }
            set { }
        }

      
        public string Neighborhood { get
        {
            if (!_EneListing.ContainsKey("AddrNeighborhood")) return "";
            String[] neighborhoods  = Convert.ToString(_EneListing["AddrNeighborhood"]).Split('^');
            return String.Join(",", neighborhoods.Select(N => N.Split(':')[0]).ToArray());
        }set { }
        
        }
        
        public string DecodePropertyType { get { return !_EneListing.ContainsKey("DecodePropertyType") ?"" : Convert.ToString(_EneListing["DecodePropertyType"]); }set { }
        }
        
        public int IdAccount { get { return !_EneListing.ContainsKey("IdAccount") ? 0 : Convert.ToInt32(_EneListing["IdAccount"]); } set { }
        }
        
        public int IdAccountGroup { get { return !_EneListing.ContainsKey("IdAccountGroup") ? 0 : Convert.ToInt32(_EneListing["IdAccountGroup"]); } set { }
        }

        public string IdListing
        {
            get { return !_EneListing.ContainsKey("IdListing") ? "" : Convert.ToString(_EneListing["IdListing"]); }
            set { }
        }

        public string IdWeb
        {
            get { return !_EneListing.ContainsKey("IdWeb") ? "" : Convert.ToString(_EneListing["IdWeb"]); }
            set { }
        }

        public string IdMLS
        {
            get { return !_EneListing.ContainsKey("IdMLS") ? "" : Convert.ToString(_EneListing["IdMLS"]); }
            set { }
        }
        public string IdAgents
        {
            get { return !_EneListing.ContainsKey("IdAgents") ? "" : Convert.ToString(_EneListing["IdAgents"]); }
            set { }
        }
        public string IdBroker
        {
            get { return !_EneListing.ContainsKey("IdBroker") ? "" : Convert.ToString(_EneListing["IdBroker"]); }
            set { }
        }

        public bool IsBrokerListing
        {
            get {
                
                return _EneListing.ContainsKey("IdBroker") && (Convert.ToString(_EneListing["IdBroker"]).StartsWith(String.Format("{0}-b",Convert.ToString(this.IdWebsite))) ||
                    Convert.ToString(_EneListing["IdBroker"]).StartsWith(String.Format("{0}-b", Convert.ToString(EndecaUtility.OverrideIdWebsite(this.IdWebsite)))));
            }
            set { }
        }
        
        public string SeoURL
        {
            get {
                if(_EneListing.ContainsKey("PropertyWebsiteURL") && !String.IsNullOrEmpty(_EneListing["PropertyWebsiteURL"]))
                {
                    return Convert.ToString(_EneListing["PropertyWebsiteURL"]);
                }else
                {
                    return (String.IsNullOrEmpty(this.WebsiteUrl) ? "" : String.Format("http://{0}/id/{1}", this.WebsiteUrl, this.IdListing));
                }
                
            }
            set { }
        }
        public string PropertyWebsiteURL
        {
            get
            {
                if (_EneListing.ContainsKey("PropertyWebsiteURL") && !String.IsNullOrEmpty(_EneListing["PropertyWebsiteURL"]))
                {
                    return Convert.ToString(_EneListing["PropertyWebsiteURL"]);
                }
                else
                {
                    return "";
                }

            }
            set { }
        }


        public string Subdivision
        {
            get { return !_EneListing.ContainsKey("Subdivision") ? "" : Convert.ToString(_EneListing["Subdivision"]).Split(':')[0]; }
            set { }
        }

        public string VideoTour
        {
            get
            {
                var tour = this._Multimedia.FirstOrDefault(M => M.Type == 32);
                if (tour != null)
                {
                    return tour.Path;
                }
                return !_EneListing.ContainsKey("VideoTour") ? "" : Convert.ToString(_EneListing["VideoTour"]);
            }
            set { }
        }
        public string VirtualTour
        {
            get
            {
                var tour = this._Multimedia.FirstOrDefault(M => M.Type == 16);
                if (tour != null)
                {
                    return tour.Path;
                }
                return !_EneListing.ContainsKey("VirtualTour") ? "" : Convert.ToString(_EneListing["VirtualTour"]);
            }
            set { }
        }
        public List<KeyValuePair< int, string>> Photos
        {
            get
            {
            
                string photos = _EneListing.ContainsKey("Photos") ? Convert.ToString(_EneListing["Photos"]) : null;
                string floorplans = _EneListing.ContainsKey("FloorPlans") ? Convert.ToString(_EneListing["FloorPlans"]) : null;
                return GetPhotos(photos, floorplans);

            }
            set { } 
        }
        public List<KeyValuePair<int, string>> PhotosUrlEncoded
        {
            get
            {

                string photos = _EneListing.ContainsKey("Photos") ? Convert.ToString(_EneListing["Photos"]) : null;
                string floorplans = _EneListing.ContainsKey("FloorPlans") ? Convert.ToString(_EneListing["FloorPlans"]) : null;
                return GetPhotos(photos, floorplans, true);

            }
            set { }
        }

        public string Channel {
            get
            {
                string displaychannel = "";

                if (!_EneListing.ContainsKey("CodeListingType"))
                {
                    displaychannel = "";
                }
                else
                {
                    switch (Convert.ToString(_EneListing["CodeListingType"]).ToLower())
                    {
                        case "a":
                           displaychannel =  "Rental Apartments";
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
                }
                return displaychannel;
            }

           
        }
        private string WebsiteUrl { get; set; }
        private int IdWebsite { get; set; }
        #endregion

        /// <summary>
        /// returns the original source of the listing data
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetSource()
        {
            return this._Source;
        }

        //public Dictionary<string, string> ListingExtraInfo
        //{
        //    get
        //    {
        //        return this._ExtraInfo;
        //    }
        //}
        /// <summary>
        /// calls Endeca and checks if Agent exists in Endeca
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public bool Exists()
        {
            return _EneListing.Count > 0;
        }
        

        private int _NumberOfPhotos = 6;
        private List<TypeMultimedia> _Multimedia = new List<TypeMultimedia>();
        private TypeListingInfo _ListingInfo = new TypeListingInfo();
        public List<DripMarketingCampaign> DripMarketingCampaigns = new List<DripMarketingCampaign>();
        public Listing(Dictionary<string, string> EneListingRecord, 
            Website Website = null, 
            int NOfPhotos = 6, 
            bool UsePriceLocal = false, 
            Pipeline Pipeline = Pipeline.ActiveListings)
        {
            this._EneListing = EneListingRecord;
            this._Source = EneListingRecord;
            //I don't see it is being used anywhere 
            //this._ExtraInfo = ListingController.GetListingExtraInfo(this.IdAccountGroup, this.IdAccount, this.IdListing);

            this.WebsiteUrl  = Website != null ? Website.WebsiteUrl : "";
            this.IdWebsite = Website != null ? Website.IdWebsite : -1;
            this._UsePriceLocal = UsePriceLocal;
            _NumberOfPhotos = NOfPhotos;
            if (_NumberOfPhotos == int.MaxValue) //detail view
            { 
                string id = this.IdListing;

                if(Pipeline == Pipeline.OfflineListings){
                    id +=  "-offline";
                }
                
                this._Multimedia = ListingController.GetListingMultimedia(id, this.IdWebsite);
                this._ListingInfo = ListingController.GetListingInfo(id, this.IdWebsite);
                //here we will also get openhouse and comments...

            }
            

           
        }

        public Listing(string JsonListingInfo, string IdAgent,  string IdPocketListing, string Type, int NOfPhotos = 6, string AllowUpdate = null)
        {
            _NumberOfPhotos = NOfPhotos;
            try
            {
                Dictionary<string, string> data =
                    (Dictionary<string, string>)
                    LeadManagementHelper.Deserialize(JsonListingInfo, typeof (Dictionary<string, string>));
                //we will need to make sure the dictionary contains missing fields - (like decode property types and all)
                //later we will refactor listing object - not now...
                //! propertytype
                data["IdListing"] = IdPocketListing;
                data["IdAgents"] = IdAgent;
                this._Source = new Dictionary<string, string>(data);
                this._Source.Add("AllowUpdate", AllowUpdate);
                data["RecordType"] = Type;
                //should we also think of agent info?
                if (data.ContainsKey("PropertyType"))
                {
                    string[] types = data["PropertyType"].Split('|');
                    if (types.Length > 1)
                    {
                        data["DecodePropertyType"] = types[1];
                    }

                }
                if (data.ContainsKey("LifeStyle"))
                {
                    string[] style = data["LifeStyle"].Split('|');
                    if (style.Length > 1)
                    {
                        data["DecodeLifeStyle"] = style[1];
                    }

                }
                if (data.ContainsKey("Channel"))
                {
                    string[] channel = data["Channel"].Split('|');
                    if (channel.Length > 1)
                    {
                        data["CodeListingType"] = channel[1].Substring(0,1).ToUpper();
                    }

                }
                if (data.ContainsKey("Photos"))
                {
                    string[] temp = data["Photos"].Split('^');
                    if (temp.Length > 0)
                        data["PropertyThumbnail"] = temp[0];
                }
                this._EneListing = data;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Pocket Listing deserialization error [ {0} ]", JsonListingInfo), ex));
            }


        }

        #region Private Methods
        private string GetOpenHouseDateTime(double OpenHouseDate, string OpenHouseTime)
        {
            try
            {
                string dt = "";
                if (OpenHouseDate != 0)
                {
                    System.DateTime dtDateTime1 = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
                    dt = dtDateTime1.AddMilliseconds(OpenHouseDate).ToShortDateString();
                    dt += (String.IsNullOrEmpty(OpenHouseTime)) ? "" : (" " + OpenHouseTime);
                }
                return dt;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        private string FormatCurrency(string CurrencyCode,double Amount)
        {
            var culture = (from c in CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                           let r = new RegionInfo(c.LCID)
                           where r != null && r.ISOCurrencySymbol.ToUpper() == CurrencyCode.ToUpper()
                           select c).FirstOrDefault();
            if (culture == null)
                return Amount.ToString("0.00");
            //var culture = new CultureInfo("mt");
           
            if (CurrencyCode.ToUpper()=="EUR")
            {
                culture.NumberFormat.CurrencyGroupSeparator = ".";
            }
            //CLM-1591 - https://msdn.microsoft.com/en-us/library/system.globalization.numberformatinfo.currencypositivepattern.aspx
            // 0-- /$n/, 1 -- /n$/, 2 -- /$ n/, 3 -- /n $/
            culture.NumberFormat.CurrencyPositivePattern = 2;
            return string.Format(culture, "{0:C0}", Amount);

        }
        private List<KeyValuePair<int, string>> GetPhotos(string Photos, string FloorPlans, bool UrlEncode = false) {
            
            List<KeyValuePair<int, string>> _photos = new List<KeyValuePair<int, string>>();
            if (!String.IsNullOrEmpty(Photos))
            {
                string[] tempPhotos = Photos.Split('^');
                _photos.AddRange(tempPhotos.Select((T, J) => new KeyValuePair<int, string>(J + 1, UrlEncode ? HttpUtility.UrlEncode(T):T)));
            }

            if (_NumberOfPhotos == int.MaxValue) //overriding the photos only when passign unlimitted photos 
            {
                List<TypeMultimedia> photos = this._Multimedia.Where(M => M.Type == 1).ToList();
                if (photos.Count > 0)
                {
                    _photos = new List<KeyValuePair<int, string>>();
                    for (int i = 1; i < photos.Count + 1; i++)
                    {
                        int ind = photos[i - 1].OrderNo ?? i;
                        _photos.Add(
                            new KeyValuePair<int, string>(ind, UrlEncode ? HttpUtility.UrlEncode(photos[i - 1].Path) : photos[i - 1].Path));
                    }
                }
                if (!String.IsNullOrEmpty(FloorPlans))//add only for brochure generated image...
                {
                    string[] tempFloorPlans = FloorPlans.Split('^');
                    _photos.AddRange(tempFloorPlans.Select((T, J) => new KeyValuePair<int, string>(J + 1, UrlEncode ? HttpUtility.UrlEncode(T) : T)));
                }
            }
            if (_photos.Count >= _NumberOfPhotos)
            {
                _photos = _photos.Take(_NumberOfPhotos).ToList();
            }
            return _photos;
        }
        #endregion
    }

    public class RecommendedListing
    {
        public string ListingAddress { get; set; }
        public string PropertyThumbnail { get; set; }
        public string IdListing { get; set; }
        public int IdLead { get; set; }
        public int IdRecommendedListing { get; set; }
        public int IdRecommendedStatus { get; set; }
        public string RecommendedStatusName { get; set; }
        public string DateCreated { get; set; }
        public bool Expired { get; set; }
        
        public RecommendedListing(DataRow Record)
        {
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy");
            IdListing = Record["IdListing"].ToString();
            IdLead = Convert.ToInt32(Record["IdLead"]);
            IdRecommendedListing = Convert.ToInt32(Record["IdRecommendedListing"]);
            IdRecommendedStatus = Convert.ToInt32(Record["IdRecommendedStatus"]);
            RecommendedStatusName = Convert.ToString(Record["RecommendedStatusName"]);
            ListingAddress = "";
            PropertyThumbnail = "";
            Expired = false;
        }
    }
}