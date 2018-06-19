using System;
using System.Runtime.Serialization;

namespace Gabriels.CRM.BusinessLayer.Entities.ListingSearchFilters
{
    /// <remarks/>
    [Serializable]
    [DataContract(Namespace = "")]
    public class nameValueField
    {

        private string nameField;
        private string valueField;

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

        [DataMember(Name = "value")]
        public string value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }
}