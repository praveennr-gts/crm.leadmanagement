using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common.Abstract;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements
{
    public class SalesMedia : MediaBase
    {
        public string Thumbnail { get; set; }

        public Photo[] Photos { get; set; }

        public Floorplan[] Floorplans { get; set; }

        public string HeaderImage { get; set; }

        public string FooterImage { get; set; }

        public string VideoTour { get; set; }

        public string VirtualTour { get; set; }

        public string VirtualTour3D { get; set; }

        public Vod Vod { get; set; }
    }
}