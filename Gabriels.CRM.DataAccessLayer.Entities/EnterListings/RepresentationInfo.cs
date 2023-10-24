using Gabriels.CRM.DataAccessLayer.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Entities.EnterListings
{
    public class RepresentationInfo : IEntity
    {
        public int IdRep { get; set; }
        public string Name { get; set; }
    }
}
