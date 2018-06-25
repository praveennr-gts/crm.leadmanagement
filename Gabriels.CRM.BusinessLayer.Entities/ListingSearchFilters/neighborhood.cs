using System;
using System.Runtime.Serialization;

namespace Gabriels.CRM.BusinessLayer.Entities.ListingSearchFilters
{
    /// <remarks/>
    [Serializable]
    [DataContract(Name = "neighborhood", Namespace = "")]
    public class neighborhood : searchLocation { }
}