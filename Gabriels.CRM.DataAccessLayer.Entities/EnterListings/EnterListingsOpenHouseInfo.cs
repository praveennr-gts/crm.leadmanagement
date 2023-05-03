using Gabriels.CRM.DataAccessLayer.Entities.Base;
using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.EnterListings
{
    public class EnterListingsOpenHouseInfo : IEntity
    {
        public int? IdNo { get; set; }        
        public DateTime? OpenHouseDate { get; set; }
        public int IdOpenHouseTime { get; set; }
        public int IdOpenHouseType { get; set; }
        public string OpenHouseTime { get; set; }
        public string OpenHouseURL { get; set; }
    }
}
