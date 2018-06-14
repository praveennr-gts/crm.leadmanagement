using System;
using System.Runtime.Serialization;

namespace Gabriels.CRM.BusinessLayer.Entities.ListingSearchFilters
{
    /// <remarks/>   
    [Serializable]
    [DataContract(Namespace = "")]
    public partial class searchLocation
    {
        private string nameField;
        private string idField;
        private string typeField;
        private string regionFilterValueField;

        /// <remarks/>        
        [DataMember(Name = "name", IsRequired = false, EmitDefaultValue = false)]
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

        [DataMember(Name = "id", IsRequired = false, EmitDefaultValue = false)]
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
        /// <remarks/>

        [DataMember(Name = "regionFilterValue", IsRequired = false, EmitDefaultValue = false)]
        public string regionFilterValue
        {
            get
            {
                return this.regionFilterValueField;
            }
            set
            {
                this.regionFilterValueField = value;
            }
        }

        [DataMember(Name = "type", IsRequired = false, EmitDefaultValue = false)]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

    }
}