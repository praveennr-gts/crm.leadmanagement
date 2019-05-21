using System;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common.Abstract;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Record.Abstract
{
    public interface IRawRecord
    {
        string Id { get; set; }
		Elements.Common.Account Account { get; }
        Address[] Addresses { get; }
        MediaBase Media { get; }
        MetaBase Meta { get; }
        float[] Location { get; }
        DateTime Timestamp { get; }
    }
}