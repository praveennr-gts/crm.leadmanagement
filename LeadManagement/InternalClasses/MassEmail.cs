using System.Data;
namespace Gabriels.CRM.LeadManagement
{
    public class MassEmailCampaign:Campaign
    {
        #region Fields and Properties
        
       
        #endregion
        #region Constructor


        public MassEmailCampaign()
        {

        }

        public MassEmailCampaign(DataRow Record):base(Record, CampaignType.MassEmail)
        {
           
        }


        #endregion
    }

    
}