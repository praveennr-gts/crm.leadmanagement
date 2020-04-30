using System;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Elements.Common.Abstract;

namespace Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Record.Abstract
{
	public interface IRawRecord
	{
		string Id { get; set; }
		string Account { get; }
		Address[] Addresses { get; }
		MediaBase Media { get; }
		MetaBase Meta { get; }
		float[] Location { get; }
		DateTime Timestamp { get; }
	}
}