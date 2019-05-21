using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Elements.Common.Abstract;
using Newtonsoft.Json;

namespace Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Base.Sales.Elements
{
    public class SalesMedia : MediaBase
    {
        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }

        [JsonProperty("photos")]
        public Photo[] Photos { get; set; }

        [JsonProperty("floorplans")]
        public Floorplan[] Floorplans { get; set; }

        [JsonProperty("headerImage")]
        public string HeaderImage { get; set; }

        [JsonProperty("footerImage")]
        public string FooterImage { get; set; }

        [JsonProperty("videoTour")]
        public string VideoTour { get; set; }

        [JsonProperty("virtualTour")]
        public string VirtualTour { get; set; }

        [JsonProperty("virtualTour3D")]
        public string VirtualTour3D { get; set; }

        [JsonProperty("vod")]
        public Vod Vod { get; set; }
    }
}