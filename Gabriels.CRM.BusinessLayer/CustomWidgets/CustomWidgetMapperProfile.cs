using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.CustomWidgets;
using Gabriels.CRM.DataAccessLayer.Entities.CustomWidgets;

namespace Gabriels.CRM.BusinessLayer.CustomWidgets
{
    public class CustomWidgetMapperProfile : Profile
    {
        public CustomWidgetMapperProfile()
        {
            CreateMap<CustomWidgetInfo, CustomWidget>().ReverseMap();
        }

    }
}
