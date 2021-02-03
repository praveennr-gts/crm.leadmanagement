using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Entities.Calendar
{
    public class RsvpEvent
    {
        public int IdRSVPEvent { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string DateCreated { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public char IsAllDay { get; set; }
        public int ParticipantLimit { get; set; }
        public string IsConfirmed { get; set; }
        public int ConfirmedParticipantCount { get; set; }
    }
}
