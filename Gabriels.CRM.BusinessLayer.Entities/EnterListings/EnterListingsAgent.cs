using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.EnterListings
{
    public class EnterListingsAgent : IBusinessEntity
    {
        public int? IdAgentsNo { get; set; }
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
