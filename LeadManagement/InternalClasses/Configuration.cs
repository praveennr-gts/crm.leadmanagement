using System;
using System.Data;


namespace Gabriels.CRM.LeadManagement
{
    public class Configuration
    {
        /// <summary>
        /// Used to set configuration options for user
        /// </summary>
        public string JSONConfiguration { get; set; }

        private object _defaultConfiguration =
            new
                {
                    host = "",
                    isMobile = false,
                    tplBaseUrl = "/includes/templates/",
                    allowChildContactsPerAccount = false,
                    showMyPortfolio = true
                };

        public Configuration(string Configuration = null)
        {
            //validate the string? 
            JSONConfiguration = (string.IsNullOrEmpty(Configuration)
                                     ? LeadManagementHelper.Serialize(_defaultConfiguration)
                                     : Configuration);

        }

    }

}
