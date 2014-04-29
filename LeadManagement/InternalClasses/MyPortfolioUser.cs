using System;
using System.Data;


namespace Gabriels.CRM.LeadManagement
{
    public class MyPortfolioUser
    {
        #region Fields and Properties
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public bool IsLead { get; set; }
        public int IdUser { get; set; }
        public int SavedListingsCount { get; set; }
        public int SavedSearchesCount { get; set; }
        #endregion

        #region Constructor
        public MyPortfolioUser(DataRow Record)
        {
            Name = Record["Name"].ToString();
            Phone = Record["Phone"].ToString();
            Email = Record["Email"].ToString();
            IsLead = Convert.ToBoolean(Record["IsLead"]);
            IdUser = Convert.ToInt32(Record["IdUser"]);
            SavedListingsCount = (!Record.Table.Columns.Contains("SavedListingsCount") || Record["SavedListingsCount"] is DBNull) ? 0 : Convert.ToInt32(Record["SavedListingsCount"]);
            SavedSearchesCount = (!Record.Table.Columns.Contains("SavedSearchesCount") || Record["SavedSearchesCount"] is DBNull) ? 0 : Convert.ToInt32(Record["SavedSearchesCount"]);
        }
        #endregion
    }
}