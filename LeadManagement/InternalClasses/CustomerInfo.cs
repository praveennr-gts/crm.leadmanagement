using System;
using System.Data;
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
        public int Powering { get; set; }
        public string BetaSiteUrl { get; set; }
        public string ProductionLaunchUrl { get; set; }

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
            Powering = Convert.ToInt32(Record["Powering"]);
            BetaSiteUrl = Convert.ToString(Record["BetaSiteUrl"]);
            ProductionLaunchUrl = Convert.ToString(Record["ProductionLaunchUrl"]);
        }


        #endregion
    }

    
}