namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common
{
    /// <summary>
    /// Container class for account information
    /// </summary>
    /// <remarks>
    /// ElasticSearch custom deserializer: AccountConverter
    /// </remarks>
    public class Account
    {
        public string IdAccountGroup { get; set; }
        public string IdClient { get; set; }
        public string IdAccount { get; set; }

        public override string ToString()
        {
            return string.Format("{0}/{1}/{2}", IdAccountGroup, IdClient, IdAccount);
        }
    }
}