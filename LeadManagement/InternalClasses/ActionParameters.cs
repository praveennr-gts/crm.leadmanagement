namespace Gabriels.CRM.LeadManagement
{
    public class ActionParams
    {
        //extend more parameters for different actions
        public int idcampaign { get; set; }
        public int campaigntype { get; set; }
        public string idagent { get; set; }
        public int idlead { get; set; }
        public int idcontact { get; set;  }
        public string idleads { get; set; }

        public int mode { get; set; }
        public string idlisting { get; set; }
        public string idlistings { get; set; }
        public int idtemplate { get; set; }
        public int activitytype { get; set; }
        public string comments { get; set; }
        public string idrecord { get; set; }

        //edit/add lead
        public string name { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string leadstatus { get; set; }
        public string leadtype { get; set; }

        //login
        public int account { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string password { get; set; }
        public string token { get; set; }

        public string facebookurl { get; set; }
        public string twitterurl { get; set; }
        public string linkedinurl { get; set; }
       
        //push notifications

        public string platform { get; set; }
        public string idregistration { get; set; }
        public string hostname { get; set;  }

        //filtering criteria
        public string keyword { get; set; }
        public string location { get; set;  }
        public string channel { get; set; }
        public string propertytype { get; set; }
        public string pricemin { get; set; }
        public string pricemax { get; set; }
        public string beds { get; set; }   //if to use as refinement declare as long - changes must be added in listingcontroller
        public string baths { get; set; }
        public string filters { get; set; }

        public int pk { get; set; }
        public string value { get; set; }

        public int count { get; set;  }
        public bool status{get; set;}

    }
}
