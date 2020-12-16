using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.EWS
{
	public class CrmContactInfo : IEntity
	{
        public int IdContact { get; set; }
        public int IdParentContact { get; set; }
        public int IdAccount { get; set; }
        public int IdAccountGroup { get; set; }
        public string IdAgent { get; set; }
        public string Tag { get; set; }

        public bool Active { get; set; }

        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public string ExternalSyncId { get; set; }
        public DateTime DateModified { get; set; }

    }
}

