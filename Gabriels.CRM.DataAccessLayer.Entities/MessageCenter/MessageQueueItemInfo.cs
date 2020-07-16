using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Gabriels.CRM.DataAccessLayer.Entities.MessageCenter
{
	public class MessageQueueItemInfo
	{
		public int IdLogMessageCenter { get; set; }
		public string FromIdAgent { get; set; }
		public string ToIdAgent { get; set; }
		public string Body { get; set; }
		public int MessageVia { get; set; }
		public string DateCreated { get; set; }
	}
}
