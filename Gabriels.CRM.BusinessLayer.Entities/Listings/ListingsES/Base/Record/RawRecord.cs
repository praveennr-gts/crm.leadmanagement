using System;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common.Abstract;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Record.Abstract;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Record
{
    // TODO: DAL. ES. JsonProperty seems to be ignored by ES. Need to find a way to define the json property name without relying on the property name. Renaming a property at the moment will cause elastic query generation to fail (both query and response will use the actual property name).

    // DO NOT CHANGE CURRENT PROPERTY NAMES. THEY ARE ONE-TO-ONE MATCH WITH THE ES JSON!

    // https://confluence.gabriels.net/display/TECH/AWS

    public class RawRecord : IRawRecord
    {
        public string Id { get; set; }

        public Elements.Common.Account Account { get; set; }

        public Address[] Addresses { get; set; }

        public MediaBase Media { get; set; }

        public MetaBase Meta { get; set; }

        /// <summary>
        /// Coordinates as array: [longitude, latitude]
        /// </summary>
        public float[] Location { get; set; }

        public DateTime Timestamp { get; set; }
    }
}