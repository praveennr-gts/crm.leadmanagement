using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Runtime.Serialization;


namespace Gabriels.CRM.BusinessLayer.Entities.ListingSearch
{
	[Serializable]
	[DataContract(Namespace = "")]
	public class ListingSearchFilters
    {
        private string IdMLSField;
        private string idlistingField;
        private string searchAddressField;
        private string keywordField;
        private string priceMinField;
        private string priceMaxField;
        private string sizeMinField;
        private string sizeMaxField;
        private nameValueField channelField;
        private nameValueField datasourcetypeField;
        private nameValueField officeField;
        private nameValueField lotacreageField;
        private List<location> locationsField;
        private nameValueField bedroomsField;
        private nameValueField bathroomsField;
        private nameValueField openhouseField;
        private List<propertyType> propertyTypesField;
        private List<popularFeature> popularFeaturesField;
        private List<lifeStyle> lifeStylesField;
        private List<petPolicy> petPoliciesField;
        private List<parking> parkingsField;

        /// <remarks/>
        [DataMember(Name = "IdMLS", IsRequired = false, EmitDefaultValue = false)]
		public string IdMLS
        {
            get
            {
                return this.IdMLSField;
            }
            set
            {
                this.IdMLSField = value;
            }
        }

        [DataMember(Name = "IdListing", IsRequired = false, EmitDefaultValue = false)]
        public string IdListing
        {
            get
            {
                return this.idlistingField;
            }
            set
            {
                this.idlistingField = value;
            }
        }

        /// <remarks/>
        [DataMember(Name = "SearchAddress", IsRequired = false, EmitDefaultValue = false)]
        public string searchAddress
        {
            get
            {
                return this.searchAddressField;
            }
            set
            {
                this.searchAddressField = value;
            }
        }

        /// <remarks/>
        [DataMember(Name = "keyword", IsRequired = false, EmitDefaultValue = false)]
        public string keyword
        {
            get
            {
                return this.keywordField;
            }
            set
            {
                this.keywordField = value;
            }
        }

        /// <remarks/>  
        [DataMember(Name = "pricemin", IsRequired = false, EmitDefaultValue = false)]
        public string priceMin
        {
            get
            {
                return this.priceMinField;
            }
            set
            {
                this.priceMinField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "pricemax", IsRequired = false, EmitDefaultValue = false)]
        public string priceMax
        {
            get
            {
                return this.priceMaxField;
            }
            set
            {
                this.priceMaxField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "sizemin", IsRequired = false, EmitDefaultValue = false)]
        public string sizeMin
        {
            get
            {
                return this.sizeMinField;
            }
            set
            {
                this.sizeMinField = value;
            }
        }

        /// <remarks/>       
        [DataMember(Name = "sizemax", IsRequired = false, EmitDefaultValue = false)]
        public string sizeMax
        {
            get
            {
                return this.sizeMaxField;
            }
            set
            {
                this.sizeMaxField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "channel", IsRequired = false, EmitDefaultValue = false)]
        public nameValueField channel
        {
            get
            {
                return this.channelField;
            }
            set
            {
                this.channelField = value;
            }
        }

        /// <remarks/>       
        [DataMember(Name = "datasourcetype", IsRequired = false, EmitDefaultValue = false)]
        public nameValueField datasourcetype
        {
            get
            {
                return this.datasourcetypeField;
            }
            set
            {
                this.datasourcetypeField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "office", IsRequired = false, EmitDefaultValue = false)]
        public nameValueField office
        {
            get
            {
                return this.officeField;
            }
            set
            {
                this.officeField = value;
            }
        }

        /// <remarks/>       
        [DataMember(Name = "lotacreage", IsRequired = false, EmitDefaultValue = false)]
        public nameValueField lotacreage
        {
            get
            {
                return this.lotacreageField;
            }
            set
            {
                this.lotacreageField = value;
            }
        }

        /// <remarks/>
        [DataMember(Name = "locations", IsRequired = false, EmitDefaultValue = false)]
        public List<location> locations
        {
            get
            {
                return this.locationsField;
            }
            set
            {
                this.locationsField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "bedrooms", IsRequired = false, EmitDefaultValue = false)]
        public nameValueField bedrooms
        {
            get
            {
                return this.bedroomsField;
            }
            set
            {
                this.bedroomsField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "bathrooms", IsRequired = false, EmitDefaultValue = false)]
        public nameValueField bathrooms
        {
            get
            {
                return this.bathroomsField;
            }
            set
            {
                this.bathroomsField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "openHouse", IsRequired = false, EmitDefaultValue = false)]
        public nameValueField openhouse
        {
            get
            {
                return this.openhouseField;
            }
            set
            {
                this.openhouseField = value;
            }
        }

        /// <remarks/>
        [DataMember(Name = "propertyTypes", IsRequired = false, EmitDefaultValue = false)]
        public List<propertyType> propertyTypes
        {
            get
            {
                return this.propertyTypesField;
            }
            set
            {
                this.propertyTypesField = value;
            }
        }

        /// <remarks/>
        [DataMember(Name = "popularFeatures", IsRequired = false, EmitDefaultValue = false)]
        public List<popularFeature> popularFeatures
        {
            get
            {
                return this.popularFeaturesField;
            }
            set
            {
                this.popularFeaturesField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "lifeStyles", IsRequired = false, EmitDefaultValue = false)]
        public List<lifeStyle> lifeStyles
        {
            get
            {
                return this.lifeStylesField;
            }
            set
            {
                this.lifeStylesField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "petPolicies", IsRequired = false, EmitDefaultValue = false)]
        public List<petPolicy> petPolicies
        {
            get
            {
                return this.petPoliciesField;
            }
            set
            {
                this.petPoliciesField = value;
            }
        }

        /// <remarks/>        
        [DataMember(Name = "parkings", IsRequired = false, EmitDefaultValue = false)]
        public List<parking> parkings
        {
            get
            {
                return this.parkingsField;
            }
            set
            {
                this.parkingsField = value;
            }
        }
    }
}
