using System;
using System.Runtime.Serialization;

namespace Gabriels.CRM.BusinessLayer.Entities.ListingSearchFilters
{
    /// <remarks/>
    [Serializable]
    [DataContract(Namespace = "")]
    public partial class nameIdField
    {

        private string nameField;
        private string idField;
        /// <remarks/>       
        [DataMember(Name = "name")]
        public string name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "id")]
        public string id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }
    }
}