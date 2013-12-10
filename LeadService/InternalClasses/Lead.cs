using System;
using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadService.Entities;

namespace Gabriels.CRM.LeadService
{
    public class Lead : BaseLead
    {
        public bool Valid(string PostInfo)
        {
            return true;
        }
        /// <summary>
        /// Sets the lead data properties from requested data (form or qs)
        /// </summary>
        /// <param name="RequestedData"></param>
        public void SetLead(string RequestedData)
        {
            //Get the http request and split the data into Dictionary
            
                var data = RequestedData.Split('&')
                        .Select(X => X.Split('='))
                        .ToDictionary(X => X[0], X => X[1]);

           
            //use endeca to get all needed info to save the records in eneca

            SetRecordType(data[RequestKeys.RecordType]);

            if(this.RecordType == RecordType.Listing)
            {
                EndecaUtility.SetConnection(BaseConfiguration.ENEHostName, BaseConfiguration.ENEPort);
                Dictionary<string, string> eneRecord = EndecaUtility.GetRecord(data[RequestKeys.IdRecord]);
                SetTitle(eneRecord);
                SetAgentIds(eneRecord);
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

            SetIdWebsite(data[RequestKeys.IdRecord]);
            this.Email = data[RequestKeys.Email];
            this.Name = data[RequestKeys.Name];
            this.Phone = data[RequestKeys.Phone];
            this.IdUser = Convert.ToInt32(data[RequestKeys.IdUser]);
            this.Message = data[RequestKeys.Message];
            this.SEOUrl = data[RequestKeys.SEOUrl];
            
            //lets put all dates into dictionary
            this.RequestDateTime = SetContactDateTime(data, "|", "^");

        }

        #region Setters

        private void SetRecordType(string RType)
        {
            try
            {
                RecordType rt = (RecordType)Enum.Parse(typeof(RecordType), RType);
                this.RecordType = Enum.IsDefined(typeof(RecordType), RType) ? rt : LeadCore.RecordType.Listing;
            }
            catch
            {
                this.RecordType = LeadCore.RecordType.Listing;
            }


        }
        private void SetTitle(Dictionary<string, string> Rec )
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
            this.Title =  title;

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

        private void SetAgentIds(Dictionary<string, string> Rec)
        {
            if (Rec.ContainsKey("IdAgents"))
            {
                this.IdAgents = Convert.ToString(Rec["IdAgents"]);
            }
        }

        private void SetIdWebsite(string ID)
        {
            string[] idListingParts = ID.Split('-');
            if(idListingParts.Length > 0)
            {
                this.IdWebsite =  Convert.ToInt16(idListingParts[0]);
            }
        }


        private void SetIdAccount(string ID)
        {
            string[] idListingParts = ID.Split('-');
            if (idListingParts.Length > 3)  //valid id 
            {
                this.IdAccount =  Convert.ToInt16(idListingParts[3]);
            }
        }

        #endregion


    } 
}
