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

            RecordType = GetRecordType(data[RequestKeys.IdRecord]);
            IdWebsite = GetIdWebsite(data[RequestKeys.IdRecord]);
            IdRecord = data[RequestKeys.IdRecord];
            if(RecordType == RecordType.Listing)
            {
                EndecaUtility.SetConnection(IdWebsite);
                Dictionary<string, string> eneRecord = EndecaUtility.GetRecord(data[RequestKeys.IdRecord]);
                Title = GetTitle(eneRecord);
            }
            else
            {
                //we don't need to query endeca for listing title and agents
                //if the leadtype is agent (sent from agent detail or agents results page )
                //or if the leadtype is office
                Title = "";
            }
            ContactIdAgent = RemoveSiteAndRecordTypePrefix(data[RequestKeys.ContactAgentId]);
            IdAccount = GetIdAccount(data[RequestKeys.IdRecord]);
            Email = data[RequestKeys.Email];
            Name = data[RequestKeys.Name];
            Phone = (data.ContainsKey(RequestKeys.Phone))?data[RequestKeys.Phone]:"";
            IdUser = (data.ContainsKey(RequestKeys.IdUser)) ? Convert.ToInt32(data[RequestKeys.IdUser]) : 0; 
            Message = data[RequestKeys.Message];
            SEOUrl = data[RequestKeys.SEOUrl];
            
            //lets put all dates into dictionary
            this.RequestDateTime = SetContactDateTime(data, "|", "^");

        }

        #region Helper Methods

        private RecordType GetRecordType(string ID)
        {
            RecordType recordType = RecordType.Listing;
            string[] idListingParts = ID.Split('-');
            string rType = "";
            if (idListingParts.Length > 1)
            {
                switch(idListingParts[1].ToLower())
                {
                    case "l":
                        {
                            recordType = RecordType.Listing;
                            break;
                        }
                    case "a":
                        {
                            recordType = RecordType.Agent;
                            break;
                        }
                    case "b":
                        {
                            recordType = RecordType.Broker;
                            break;
                        }
                    default :
                        {
                            recordType = RecordType.Listing;
                            break;
                        }

                }
               
            }
            return recordType;
        }
        private string GetTitle(Dictionary<string, string> Rec )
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
                Data.Where(X => (X.Key == RequestKeys.DateTime1 || X.Key == RequestKeys.DateTime2 || X.Key == RequestKeys.DateTime3)).Where(
                    S => !string.IsNullOrEmpty(S.Value)).Select(S=>S.Value.Replace(" ", TimeDilimeter)).ToList();
            
            listDateAndTime.RemoveAll(String.IsNullOrEmpty);
            return String.Join(DateTimeDilimeter, listDateAndTime);
        }
        private int GetIdWebsite(string ID)
        {
            int idWebsite = 0;
            string[] idListingParts = ID.Split('-');
            if(idListingParts.Length > 0)
            {
                idWebsite =  Convert.ToInt32(idListingParts[0]);
            }
            return idWebsite;
        }
        private int GetIdAccount(string ID)
        {
            int idAccount = 0;
            string[] idListingParts = ID.Split('-');
            if (idListingParts.Length > 3)  //valid id 
            {
                idAccount = Convert.ToInt32(idListingParts[2]);
            }
            return idAccount;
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
