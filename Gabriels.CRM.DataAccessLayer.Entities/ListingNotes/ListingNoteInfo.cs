using System;
using System.Collections.Generic;
using System.Linq;
using System;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingNotes
{
	public class ListingNoteInfo : IEntity
	{
		public string Note { get; set; }
		public string DateCreated { get; set; }
		public string CreatedBy { get; set; }
		public string IdAgent { get; set; }
		public int IdNote { get; set; }

	}
}
