using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.SupportService
{
    public class CommentInfo
    {
        public int IdAppUser { get; set; }

        public int IdTicket { get; set; }

        public int IdComment { get; set; }

        public string Comment { get; set; }

        public string AttachedName { get; set; }

        public string AttachedUrl { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime? DateUpdated { get; set; }
	}
}
