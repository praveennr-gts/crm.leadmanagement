using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.EnterListings
{
    public class EnterListingsAgentInfo : IEntity
    {
        public int? IdNo { get; set; }        
        public string IdAgent { get; set; }
        public string AgentName { get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public int IdPhone1Type { get; set; }
        public int IdPhone2Type { get; set; }
        public string Email { get; set; }
        public int IdRepresentation { get; set; }
        public int IdAppUser { get; set; }
        public int Primary { get; set; }
    }
}
