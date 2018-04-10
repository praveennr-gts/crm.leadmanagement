using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
    public class CustomerInfo
    {
        #region Fields and Properties


        public int IdLead { get; set; }
        public string IdAgentSales { get; set; }
        public string IdAgentSim { get; set; }
        public string IdAgentCsm { get; set; }
        public int IdContractTerm { get; set; }
        public int IdWebsite { get; set; }
        public int ImplementationCycle { get; set; }
        public int Powering_Affinity { get; set; }
        public int Powering_Xcelerate { get; set; }
        public int Implementation_Affinity { get; set; }
        public int Implementation_Xcelerate { get; set; }
        public string BetaSiteUrl { get; set; }
        public string ProductionLaunchUrl { get; set; }
        public int IdAccountGroup { get; set; }
        public string AdminSiteUrl { get; set; }
        public string SiteName { get; set; }
        public int AdminGroupId { get; set; }
        public int BetaSiteStatus { get; set; }
        public int ImplementationType { get; set; }
        public int CustomerTier { get; set; }
        public string EstimatedLaunchDate { get; set; }
        public int Monthly_AdvanceAgentWebsite { get; set; }

        #endregion

        #region Constructor
        public CustomerInfo()
        {
        }
        public CustomerInfo(DataRow Record)
        {
            IdLead = Convert.ToInt32(Record["IdLead"]);
            IdAgentSales = Convert.ToString(Record["IdAgent_Sales"]);
            IdAgentSim = Convert.ToString(Record["IdAgent_SIM"]);
            IdAgentCsm = Convert.ToString(Record["IdAgent_CSM"]);
            IdContractTerm = Convert.ToInt32(Record["IdContractTerm"]);
            IdWebsite = Convert.ToInt32(Record["IdWebsite"]);
            ImplementationCycle = Convert.ToInt32(Record["ImplementationCycle"]);
            ImplementationType = Convert.ToInt32(Record["ImplementationType"]);
            Powering_Affinity = Convert.ToInt32(Record["Powering_Affinity"]);
            Powering_Xcelerate = Convert.ToInt32(Record["Powering_Xcelerate"]);
            Implementation_Affinity = Convert.ToInt32(Record["Implementation_Affinity"]);
            Implementation_Xcelerate = Convert.ToInt32(Record["Implementation_Xcelerate"]);
            BetaSiteUrl = Convert.ToString(Record["BetaSiteUrl"]);
            ProductionLaunchUrl = Convert.ToString(Record["ProductionLaunchUrl"]);
            IdAccountGroup = Convert.ToInt32(Record["IdAccountGroup"]);
            AdminSiteUrl = Convert.ToString(Record["AdminSiteUrl"]);
            SiteName = Convert.ToString(Record["SiteName"]);
            BetaSiteStatus = Convert.ToInt32(Record["BetaSiteStatus"]);
            AdminGroupId = Convert.ToInt32(Record["AdminGroupId"]);
            CustomerTier = Convert.ToInt32(Record["CustomerTier"]);
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			EstimatedLaunchDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["EstimatedLaunchDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy");
            Monthly_AdvanceAgentWebsite = Convert.ToInt32(Record["Monthly_AdvanceAgentWebsite"]);
        }


        #endregion
    }

    
}