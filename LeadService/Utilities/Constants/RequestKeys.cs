using System;

namespace Gabriels.CRM.LeadService
{
    /// <summary>
    /// RequestKeys 
    /// </summary>
    class RequestKeys
    {
        /// <summary>
        /// Id of the registered user (if the lead was sent from the registered User)
        /// </summary>
        public const String IdUser = "IdUser";
        /// <summary>
        /// User Email
        /// </summary>
        public const String Email = "UserEmail";
        /// <summary>
        /// User name
        /// </summary>
        public const String Name = "UserName";
        /// <summary>
        /// User phone
        /// </summary>
        public const String Phone = "UserPhone";
        /// <summary>
        /// User message
        /// </summary>
        public const String Message = "UserMessage";
        /// <summary>
        /// Record Id - listing or agent id 
        /// </summary>
        public const String IdRecord = "RecordId";
        /// <summary>
        /// 
        /// </summary>
        public const String Date = "Date";
        /// <summary>
        /// 
        /// </summary>
        public const String Time = "Time";
        /// <summary>
        /// 
        /// </summary>
        public const String Date2 = "Date2";
        /// <summary>
        /// 
        /// </summary>
        public const String Time2 = "Time2";
        /// <summary>
        /// 
        /// </summary>
        public const String Date3 = "Date3";

        /// <summary>
        /// 
        /// </summary>
        public const String Time3 = "Time3";  
        /// <summary>
        /// 
        /// </summary>
        public const String ContactAgentId = "RecipientAgentId";
        /// <summary>
        /// 
        /// </summary>
        public const String RecordType = "RecordType";
        /// <summary>
        /// 
        /// </summary>
        public const String SEOUrl = "Referrer";

        //RecordId=180-l-824-4457750&UserName=irina&UserEmail=irinak%40gabriels.net&
        //UserMessage=some+text+comes+here&UserPhone=&PreferredContactMethod=&
        //Date=12%2f11%2f2013&Time=morning&Date2=&Time2=any&Date3=&Time3=any&
        //Referrer=http%3a%2f%2firinak.cms.gabriels.net%2feng%2fsales%2fdetail%2f180-l-824-4457750%2fland-shelter-island-ny-11964



        //a=1&
        //idrecord=180-l-824-4457750&
        //email_agent_agentindex=0&
        //email_agent_user_name=irina&
        //email_agent_user_email=irinak%40gabriels.net&
        //email_agent_user_phone=&
        //email_agent_user_message=testing&//
        //email_agent_date=12%2F05%2F2013&email_agent_time=afternoon&email_agent_date2=&
        //email_agent_time2=any&email_agent_date3=&email_agent_time3=any&
        //email_agent_referrer=http%3A%2F%2Firinak.cms.gabriels.net%2Feng%2Fsales%2Fdetail%2F180-l-824-4457750%2Fland-shelter-island-ny-11964&ModuleGuid=793f6b04-be7c-4b3a-9ad7-219b4921fc4b
    }
}
