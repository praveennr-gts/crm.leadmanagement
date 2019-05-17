using System;
using Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Elements.Common;
using Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Elements.Common.Abstract;

namespace Gabriels.CRM.DataAccessLayer.Entities.RawData.Base.Record.Abstract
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