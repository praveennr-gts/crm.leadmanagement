namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common
{
    public class Regions
    {
        public string Neighborhood { get; set; }

        public string Subdivision { get; set; }

        public string City { get; set; }

        public string County { get; set; }

        public string State { get; set; }

        public string StateGroup { get; set; }

        public string Country { get; set; }

        public string CountryGroup { get; set; }

        public string GetLowestLevel()
        {
            if (Neighborhood != null)
            {
                return Neighborhood;
            }

            if (City != null)
            {
                return City;
            }

            if (County != null)
            {
                return County;
            }

            if (State != null)
            {
                return State;
            }

            if (StateGroup != null)
            {
                return StateGroup;
            }

            if (Country != null)
            {
                return Country;
            }

            if (CountryGroup != null)
            {
                return CountryGroup;
            }

            return null;
        }
    }
}