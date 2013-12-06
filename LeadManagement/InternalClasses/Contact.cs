using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Gabriels.CRM.LeadManagement
{
    public class Contact
    {
       public string UserEmail { get; set; }
       public string UserName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string Zip { get; set; }
        public string EmailAlert { get; set; }
        public string AgentAssociationId { get; set; }
        public string AgentAssociationEmail { get; set; }
        public string DateCreated { get; set; }

    }

}