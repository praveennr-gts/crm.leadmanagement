using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadService.Entities;



namespace Gabriels.CRM.LeadService
{
    public class Lead : BaseLead
    {
        public bool Valid(string LeadInfo)
        {
            
            if (String.IsNullOrEmpty(LeadInfo))
                return false;
            try
            {
                
                var parsedData = LeadInfo.Split('&')
                       .Select(X => X.Split('='))
                       .ToDictionary(X => X[0], X => X[1]);
                if (!parsedData.ContainsKey(RequestKeys.IdRecord) ||
                    !parsedData.ContainsKey(RequestKeys.Name) ||
                    !parsedData.ContainsKey(RequestKeys.Email)||
                    !parsedData.ContainsKey(RequestKeys.ContactAgentId)||
                    !parsedData.ContainsKey(RequestKeys.IdWebsite))
                {
                    return false;
                }
               if(!BaseConfiguration.Sites.Contains(String.Format("|" + parsedData[RequestKeys.IdWebsite] + "|")))
               {
                    return false;
               }



            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("{0} - Lead Valid() Invalid LeadInfo", LeadInfo), ex));
            }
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

                SetRecordType(data[RequestKeys.IdRecord]);

            if(this.RecordType == RecordType.Listing)
            {
                EndecaUtility.SetConnection(BaseConfiguration.ENEHostName, BaseConfiguration.ENEPort);
                Dictionary<string, string> eneRecord = EndecaUtility.GetRecord(data[RequestKeys.IdRecord]);

                SetTitle(eneRecord);
                this.IdRecord = data[RequestKeys.IdRecord];
              
            }
            else
            {
                //we don't need to query endeca for listing title and agents
                //if the leadtype is agent (sent from agent detail or agents results page )
                //or if the leadtype is office
                this.Title = "";
                this.IdRecord = data[RequestKeys.IdRecord];
            }
            this.ContactIdAgent = RemoveSiteAndRecordTypePrefix(data[RequestKeys.ContactAgentId]);
            SetIdWebsite(data[RequestKeys.IdRecord]);
            SetIdAccount(data[RequestKeys.IdRecord]);
            this.Email = data[RequestKeys.Email];
            this.Name = data[RequestKeys.Name];
            this.Phone = (data.ContainsKey(RequestKeys.Phone))?data[RequestKeys.Phone]:"";
            this.IdUser = (data.ContainsKey(RequestKeys.IdUser)) ? Convert.ToInt32(data[RequestKeys.IdUser]) : 0; 
            this.Message = data[RequestKeys.Message];
            this.SEOUrl = data[RequestKeys.SEOUrl];
            
            //lets put all dates into dictionary
            this.RequestDateTime = SetContactDateTime(data, "|", "^");

        }

        #region Setters

        private void SetRecordType(string ID)
        {
            string[] idListingParts = ID.Split('-');
            string rType = "";
            if (idListingParts.Length > 1)
            {
                switch(idListingParts[1].ToLower())
                {
                    case "l":
                        {
                            this.RecordType = RecordType.Listing;
                            break;
                        }
                    case "a":
                        {
                            this.RecordType = RecordType.Agent;
                            break;
                        }
                    case "b":
                        {
                            this.RecordType = RecordType.Broker;
                            break;
                        }
                    default :
                        {
                            this.RecordType = RecordType.Listing;
                            break;
                        }

                }
               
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
                Data.Where(X => (X.Key == RequestKeys.DateTime1 || X.Key == RequestKeys.DateTime2 || X.Key == RequestKeys.DateTime3)).Where(
                    S => !string.IsNullOrEmpty(S.Value)).Select(S=>S.Value.Replace(" ", TimeDilimeter)).ToList();
            
            listDateAndTime.RemoveAll(String.IsNullOrEmpty);
            return String.Join(DateTimeDilimeter, listDateAndTime);
        }

        private void SetIdWebsite(string ID)
        {
            string[] idListingParts = ID.Split('-');
            if(idListingParts.Length > 0)
            {
                this.IdWebsite =  Convert.ToInt32(idListingParts[0]);
            }
        }


        private void SetIdAccount(string ID)
        {
            string[] idListingParts = ID.Split('-');
            if (idListingParts.Length > 3)  //valid id 
            {
                this.IdAccount =  Convert.ToInt32(idListingParts[2]);
            }
        }

        private string RemoveSiteAndRecordTypePrefix(string ID)
        {
            string[] idListingParts = ID.Split('-');
            if (idListingParts.Length > 3)  //valid id 
            {
                return String.Format("{0}-{1}", idListingParts[2], idListingParts[3]);
            }
            return ID;
        }

        #endregion


    } 
}
