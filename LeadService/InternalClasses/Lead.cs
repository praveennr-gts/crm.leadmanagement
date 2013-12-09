using System;
using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadService
{
    public class Lead : BaseLead
    {
        public bool Valid(string PostInfo)
        {
            return true;
        }
        public void SetLeadFromPostInfo(string PostInfo)
        {
            //Get the http request and split the data into Dictionary
            
                var data = PostInfo.Split('&')
                        .Select(X => X.Split('='))
                        .ToDictionary(X => X[0], X => X[1]);

           
            //use endeca to get all needed info to save the records in eneca

                try
                {
                    RecordType rt = (RecordType)Enum.Parse(typeof(RecordType), data[RequestKeys.RecordType]);
                    if (Enum.IsDefined(typeof(RecordType), data[RequestKeys.RecordType]))
                    {
                        this.RecordType = rt;
                    }
                    else
                    {
                        this.RecordType = RecordType.Listing;
                    }
                }
                catch
                {
                    this.RecordType = RecordType.Listing;
                }

            if(this.RecordType == RecordType.Listing)
            {
                EndecaUtility.SetConnection(BaseConfiguration.ENEHostName, BaseConfiguration.ENEPort);
                Dictionary<string, string> eneRecord = EndecaUtility.GetRecord(data[RequestKeys.IdRecord]);
                this.Title = SetTitle(eneRecord);
                this.IdAgents = SetAgentIds(eneRecord);
                this.IdRecord = data[RequestKeys.IdRecord];
                this.ContactIdAgent = data[RequestKeys.ContactAgentId];
            }
            else
            {
                //we don't need to query endeca for listing title and agents
                //if the leadtype is agent (sent from agent detail or agents results page )
                //or if the leadtype is office

                this.Title = "";
                this.IdAgents = data[RequestKeys.IdRecord];
                this.ContactIdAgent = data[RequestKeys.IdRecord];
                this.IdRecord = data[RequestKeys.IdRecord];
            }
       
            this.IdWebsite = SetIdWebsite(data);
            this.Email = data[RequestKeys.Email];
            this.Name = data[RequestKeys.Name];
            this.Phone = data[RequestKeys.Phone];
            this.IdUser = Convert.ToInt32(data[RequestKeys.IdUser]);
            this.Message = data[RequestKeys.Message];
            this.SEOUrl = data[RequestKeys.SEOUrl];
            
            this.RequestDateTime = SetContactDateTime(data, "|", "^");

        }
        #region Setters
        private string SetTitle(Dictionary<string, string> Rec )
        {
            List<string> titleParts = new List<string>
                                          {
                                              Rec.ContainsKey("Address") ? Convert.ToString(Rec["Address"]) : "",
                                              Rec.ContainsKey("AddrCity")
                                                  ? Convert.ToString(Rec["AddrCity"]).Split(':')[0]
                                                  : "",
                                              Rec.ContainsKey("AddrStateAbbr")
                                                  ? Convert.ToString(Rec["AddrStateAbbr"])
                                                  : "",
                                              Rec.ContainsKey("AddrZip") ? Convert.ToString(Rec["AddrZip"]) : ""
                                          };

            titleParts.RemoveAll(String.IsNullOrEmpty);
            var title = titleParts.Aggregate((I, J) => I + ", " + J);
            return title;

        }

        private string SetContactDateTime(Dictionary<string, string> Data, string TimeDilimeter, string DateTimeDilimeter)
        {
            var listDateAndTime =
                Data.Where(X => (X.Key == RequestKeys.Date || X.Key == RequestKeys.Time)).Where(
                    S => !string.IsNullOrEmpty(S.Value)).ToList();
            string datetime1 = (listDateAndTime.Count>1)?listDateAndTime.Select(X => X.Value).Aggregate((I, J) => I + TimeDilimeter + J):"";
            listDateAndTime =
                Data.Where(X => (X.Key == RequestKeys.Date2 || X.Key == RequestKeys.Time2)).Where(
                    S => !string.IsNullOrEmpty(S.Value)).ToList();
            string datetime2 = (listDateAndTime.Count > 1) ? listDateAndTime.Select(X => X.Value).Aggregate((I, J) => I + TimeDilimeter + J) : "";

            listDateAndTime =
               Data.Where(X => (X.Key == RequestKeys.Date3 || X.Key == RequestKeys.Time3)).Where(
                   S => !string.IsNullOrEmpty(S.Value)).ToList();
            string datetime3 = (listDateAndTime.Count > 1) ? listDateAndTime.Select(X => X.Value).Aggregate((I, J) => I + TimeDilimeter + J) : "";
            
            List<string> datetimes = new List<string> {datetime1, datetime2, datetime3};
            datetimes.RemoveAll(String.IsNullOrEmpty);
            return String.Join(DateTimeDilimeter, datetimes);
        }

        private string SetAgentIds(Dictionary<string, string> Rec)
        {
            if (Rec.ContainsKey("IdAgents"))
            {
                return Convert.ToString(Rec["IdAgents"]);
            }
            return null;

        }

        private Int16 SetIdWebsite(Dictionary<string, string> Data)
        {
            string id = Data[RequestKeys.IdRecord];
            string[] idListingParts = id.Split('-');
            if(idListingParts.Length > 0)
            {
                return Convert.ToInt16(idListingParts[0]);
            }
            return -1;
        }

        #endregion


    } 
}
