using Gabriels.CRM.BusinessLayer.Entities.Base;
using System;

namespace Gabriels.CRM.BusinessLayer.Entities.EnterListings
{
    public class EnterListingsOpenHouse : IBusinessEntity
    {
        public int? IdOpenhousesNo { get; set; }
        public DateTime? OpenHouseDate { get; set; }
        public int IdOpenHouseTime { get; set; }
        public int IdOpenHouseType { get; set; }
        public string OpenHouseTime { get; set; }
        public string OpenHouseURL { get; set; }
    }
}
