using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Calendar;
using Gabriels.CRM.DataAccessLayer.Entities.Calendar;

namespace Gabriels.CRM.BusinessLayer.Calendar
{
    public class CalendarMapperProfile : Profile
    {
        public CalendarMapperProfile()
        {
            CreateMap<CalendarEventInfo, CalendarEvent>()
                .ForMember(dst => dst.DateCreated, map => map.ResolveUsing(src => src.DateCreated.HasValue ? src.DateCreated.ToString() : null))
                .ForMember(dst => dst.StartDate, map => map.ResolveUsing(src => src.StartDate.HasValue ? src.StartDate.ToString() : null))
                .ForMember(dst => dst.EndDate, map => map.ResolveUsing(src => src.EndDate.HasValue ? src.EndDate.ToString() : null));

            CreateMap<RecurringEventInfo, RecurringEvent>()
                .ForMember(dst => dst.AllowUpdate, map => map.ResolveUsing(src => src.AllowUpdate.HasValue ? src.AllowUpdate.Value : 'Y'));

            CreateMap<RsvpEventInfo, RsvpEvent>()
                .ForMember(dst => dst.ConfirmedParticipantCount, map => map.ResolveUsing(src => src.ConfirmedParticipantCount.HasValue ? src.ConfirmedParticipantCount.Value : -1));

        }
    }
}
