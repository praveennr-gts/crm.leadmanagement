using System;
using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.LeadCore.Endeca;

namespace Gabriels.CRM.LeadCore
{
    public class BaseLead
    {
        #region Fields
        /// <summary>
        /// IdLead generated for the lead in db
        /// </summary>
        public int IdLead { get; set; }

        /// <summary>
        /// IdLead generated for the lead in db
        /// </summary>
        public int IdUser { get; set; }

        /// <summary>
        /// IdWebsite - comes as part of a listing id
        /// </summary>
        public int IdWebsite { get; set; }

        /// <summary>
        /// The ^ separated list of agents
        /// </summary>
        public string IdAgents { get; set; }

        /// <summary>
        /// The IdAgent that has to be contacted with the lead
        /// </summary>
        public string ContactIdAgent { get; set; }

        /// <summary>
        /// The IdRecord (can be IdListing, IdAgent or IdBroker depending from where the lead was sent)
        /// </summary>
        public string IdRecord { get; set; }

        /// <summary>
        /// Agent, Listing, Broker
        /// </summary>
        public RecordType RecordType { get; set; }

        /// <summary>
        /// User Email
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// User Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// User Phone
        /// </summary>
        
        public string Phone { get; set; }

        /// <summary>
        /// User Message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Record Title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// ^ concat dates
        /// </summary>
        public string RequestDateTime { get; set; }

        /// <summary>
        /// the refferer field in postinfo 
        /// </summary>
        public string SEOUrl { get; set; }

        #endregion

        public BaseLead()
        {
            
        }
        /// <summary>
        /// Checks the validity of posted info 
        /// </summary>
        /// <param name="PostInfo"></param>
        /// <returns></returns>
        public bool Valid(string PostInfo)
        {
            return true;
        }

      

    } 
}
