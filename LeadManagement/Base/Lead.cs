using System;
using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Endeca;
using System.Data.SqlClient;
using System.Data;

namespace Gabriels.CRM.LeadService
{
    public class Lead : BaseLead
    {
        public bool Valid(string PostInfo)
        {
            return true;
        }
        public void SetLeadFromRecord()
        {
            //this.Title
            //this.IdAgents 
            //this.IdWebsite 
            //this.IdRecord 
            //this.Email
            //this.Name
            //this.Message 
            //this.ContactIdAgent 
            //this.SEOUrl
            //this.RecordType 
            //this.RequestDateTime 

        }
     
    } 
}
