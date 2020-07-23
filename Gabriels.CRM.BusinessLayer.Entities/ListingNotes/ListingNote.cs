using System;
using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Base;
using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.Entities.ListingNotes
{
	public class ListingNote : IBusinessEntity
	{
		public string Note { get; set; }
		public string DateCreated { get; set; }
		public string CreatedBy { get; set; }
		public string IdAgent { get; set; }
		public int IdNote { get; set; }

	}
}