using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadService
{
    public class Lead : BaseLead
    {
        /// <summary>
        /// User Message
        /// </summary>
        public string Message { get; set; }
        public bool Valid(System.Collections.Specialized.NameValueCollection  LeadInfo)
        {
            
            if (!LeadInfo.HasKeys())
                return false;

            try
            {
                if (!LeadInfo.AllKeys.Contains(RequestKeys.IdRecord) ||
                    !LeadInfo.AllKeys.Contains(RequestKeys.Name) ||
                    !LeadInfo.AllKeys.Contains(RequestKeys.Email) ||
                    !LeadInfo.AllKeys.Contains(RequestKeys.ContactAgentId) ||
                    !LeadInfo.AllKeys.Contains(RequestKeys.IdWebsite))
               {
                    return false;
               }
                if (IsBackfillListing(LeadInfo[RequestKeys.IdRecord]))
                {
                    //backfill liststins with idclient 20, 30 and 40 leads are ignore 
                    return false;
                }
                IdWebsite = GetIdWebsite(LeadInfo[RequestKeys.IdRecord]);
                if (IdWebsite == BaseConfiguration.SharedListingIdClient)
                {
                    IdWebsite = Convert.ToInt32(LeadInfo[RequestKeys.IdWebsite]);
                }

               if (!BaseConfiguration.Sites.Contains(String.Format("|" + IdWebsite + "|")))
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
       /// 
       /// </summary>
       /// <param name="data"></param>
        public void SetLead(System.Collections.Specialized.NameValueCollection data)
        {
           RecordType = GetRecordType(data[RequestKeys.IdRecord]);
           //we should get idwebsite from the listing record and use passed IdWebsite from service
           //only if this is SharedListing(idclient 10)
           IdWebsite = GetIdWebsite(data[RequestKeys.IdRecord]);
           if (IdWebsite == BaseConfiguration.SharedListingIdClient)
           {
               IdWebsite = Convert.ToInt32(data[RequestKeys.IdWebsite]);
           }
           
            //IdWebsite = GetIdWebsite(data[RequestKeys.IdRecord]);
            IdRecord = data[RequestKeys.IdRecord];
            if(RecordType == RecordType.Listing)
            {
                EndecaUtility.SetConnection(IdWebsite);
                Dictionary<string, string> eneRecord = EndecaUtility.GetRecord(data[RequestKeys.IdRecord]);
                Title = GetTitle(eneRecord);
                ContactIdAgent = GetAgentId(eneRecord, data[RequestKeys.ContactAgentId]);
                ContactIdAgent = RemoveSiteAndRecordTypePrefix(ContactIdAgent);
            }
            else if(RecordType == RecordType.Agent)
            {
                //we don't need to query endeca for listing title and agents
                //if the leadtype is agent (sent from agent detail or agents results page )
                //or if the leadtype is office
                Title = "";
                ContactIdAgent = RemoveSiteAndRecordTypePrefix(data[RequestKeys.IdRecord]);
            }
            else //RecordType == RecordType.Broker
            {
                Title = "";
                ContactIdAgent = "";
            }

            IdAccount = GetIdAccount(data[RequestKeys.IdRecord]);
            Email = data[RequestKeys.Email];
            Name = data[RequestKeys.Name];
            Phone = (data.AllKeys.Contains(RequestKeys.Phone))?data[RequestKeys.Phone]:"";
            IdUser = (data.AllKeys.Contains(RequestKeys.IdUser)) ? Convert.ToInt32(data[RequestKeys.IdUser]) : 0; 
            Message = data[RequestKeys.Message];
            SEOUrl = data[RequestKeys.SEOUrl];
            
            //lets put all dates into dictionary

            this.RequestDateTime = SetContactDateTime(data, "|", "^");

        }

        #region Helper Methods
        private string GetAgentId (Dictionary<string, string> Rec , string AgentName)
        {
            string id = "";
            if (Rec.ContainsKey("IdAgents"))
            {
                id = Convert.ToString(Rec["IdAgents"]);
            }
            //getting the agent by passed name
            //remove it later as reno will pass the idagent
            if (!String.IsNullOrEmpty(id))
            {
                //try to split
                string[] agentids = id.Split('^');
                if (agentids.Length > 1)
                {
                    //get endeca and try to match the name
                    List<Dictionary<string, string>> eneAgentRecords =
                        EndecaUtility.GetRecords(String.Join(" ", agentids));

                    foreach (Dictionary<string, string> agent in eneAgentRecords)
                    {

                        if (agent.ContainsKey("Agent1Name"))
                        {
                            if (Convert.ToString(agent["Agent1Name"]).Contains(AgentName))
                            {
                                return  Convert.ToString(agent["IdListing"]);
                             
                            }
                        }
                    }
                }
         
            }
            return id;
        }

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

            return string.Join(", ", titleParts);
        }
        private string SetContactDateTime(System.Collections.Specialized.NameValueCollection Data, string TimeDilimeter, string DateTimeDilimeter)
        {
            List<string> keys = new List<string> {RequestKeys.DateTime1, RequestKeys.DateTime2, RequestKeys.DateTime3};
            List<string> listDateAndTime = (from k in keys where !String.IsNullOrEmpty(Data[k]) select Data[k].Replace(" ", TimeDilimeter)).ToList();
            return String.Join(DateTimeDilimeter, listDateAndTime);
        }
        private int GetIdWebsite(string ID)
        {
            int idWebsite = 0;
            string[] idListingParts = ID.Split('-');
            if (idListingParts.Length > 0)
            {
                idWebsite = Convert.ToInt32(idListingParts[0]);
            }
            return idWebsite;
        }
        private bool IsBackfillListing(string ID)
        {
            int idClient = 0;
            string[] idListingParts = ID.Split('-');
            if (idListingParts.Length > 0)
            {
                idClient = Convert.ToInt32(idListingParts[0]);
            }
            return BaseConfiguration.BackFillIds.Contains(idClient);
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
