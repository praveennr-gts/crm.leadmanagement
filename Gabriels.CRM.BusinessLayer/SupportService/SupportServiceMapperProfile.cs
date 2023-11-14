using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.SupportService;
using Gabriels.CRM.DataAccessLayer.Entities.SupportService;

namespace Gabriels.CRM.BusinessLayer.SupportService
{
	public class SupportServiceMapperProfile : Profile
	{
		public SupportServiceMapperProfile()
		{
			CreateMap<TicketsConfiguration, TicketsConfigurationInfo>()
				.ForMember(dst => dst.IdAppUser, map => map.MapFrom(src => src.IdAppUser))
				.ForMember(dst => dst.PerPage, map => map.MapFrom(src => src.PerPage))
				.ForMember(dst => dst.SortColumn, map => map.MapFrom(src => src.SortColumn))
				.ForMember(dst => dst.SortMode, map => map.MapFrom(src => src.SortMode))
				.ForMember(dst => dst.TicketsTotal, map => map.MapFrom(src => src.TicketsTotal))
				.ForMember(dst => dst.TicketsOpened, map => map.MapFrom(src => src.TicketsOpened));
			CreateMap<TicketsConfigurationInfo, TicketsConfiguration>()
				.ForMember(dst => dst.IdAppUser, map => map.MapFrom(src => src.IdAppUser))
				.ForMember(dst => dst.PerPage, map => map.MapFrom(src => src.PerPage))
				.ForMember(dst => dst.SortColumn, map => map.MapFrom(src => src.SortColumn))
				.ForMember(dst => dst.SortMode, map => map.MapFrom(src => src.SortMode))
				.ForMember(dst => dst.TicketsTotal, map => map.MapFrom(src => src.TicketsTotal))
				.ForMember(dst => dst.TicketsOpened, map => map.MapFrom(src => src.TicketsOpened));


			CreateMap<Ticket, TicketInfo>()
				.ForMember(dst => dst.IdTicket, map => map.MapFrom(src => src.TicketId))
				.ForMember(dst => dst.Title, map => map.MapFrom(src => src.Title))
				.ForMember(dst => dst.IdAppUser, map => map.MapFrom(src => src.AppUserId))
				.ForMember(dst => dst.UserName, map => map.MapFrom(src => src.UserName))
				.ForMember(dst => dst.Token, map => map.MapFrom(src => src.Token))

				.ForMember(dst => dst.DateCreated, map => map.MapFrom(src => src.DateCreated))
				.ForMember(dst => dst.DateApproved, map => map.MapFrom(src => src.DateApproved))
				.ForMember(dst => dst.DateCompleted, map => map.MapFrom(src => src.DateCompleted))
				.ForMember(dst => dst.Amount, map => map.MapFrom(src => src.Amount))
				.ForMember(dst => dst.GTSAssignee, map => map.MapFrom(src => src.GTSAssignee))

				.ForMember(dst => dst.IdTicketType, map => map.MapFrom(src => src.Type))
				.ForMember(dst => dst.IdTicketStatusType, map => map.MapFrom(src => src.Status))
				.ForMember(dst => dst.IdTicketCostType, map => map.MapFrom(src => src.CostType))
				.ForMember(dst => dst.IdProductType, map => map.MapFrom(src => src.Product))

				.ForMember(dst => dst.LastComment, map => map.MapFrom(src => src.LastComment))
				.ForMember(dst => dst.LastCommentDate, map => map.MapFrom(src => src.LastCommentDate))
				.ForMember(dst => dst.LastCommentAuthor, map => map.MapFrom(src => src.LastCommentAuthor))
				.ForMember(dst => dst.LastCommentAuthorLogo, map => map.MapFrom(src => src.LastCommentAuthorLogo))

				.ForMember(dst => dst.OrderNo, map => map.MapFrom(src => src.OrderNo));
			CreateMap<TicketInfo, Ticket>()
				.ForMember(dst => dst.TicketId, map => map.MapFrom(src => src.IdTicket))
				.ForMember(dst => dst.Title, map => map.MapFrom(src => src.Title))
				.ForMember(dst => dst.AppUserId, map => map.MapFrom(src => src.IdAppUser))
				.ForMember(dst => dst.UserName, map => map.MapFrom(src => src.UserName))
				.ForMember(dst => dst.Token, map => map.MapFrom(src => src.Token))

				.ForMember(dst => dst.DateCreated, map => map.MapFrom(src => src.DateCreated))
				.ForMember(dst => dst.DateApproved, map => map.MapFrom(src => src.DateApproved))
				.ForMember(dst => dst.DateCompleted, map => map.MapFrom(src => src.DateCompleted))
				.ForMember(dst => dst.Amount, map => map.MapFrom(src => src.Amount))
				.ForMember(dst => dst.GTSAssignee, map => map.MapFrom(src => src.GTSAssignee))

				.ForMember(dst => dst.Type, map => map.MapFrom(src => src.IdTicketType))
				.ForMember(dst => dst.Status, map => map.MapFrom(src => src.IdTicketStatusType))
				.ForMember(dst => dst.CostType, map => map.MapFrom(src => src.IdTicketCostType))
				.ForMember(dst => dst.Product, map => map.MapFrom(src => src.IdProductType))

				.ForMember(dst => dst.LastComment, map => map.MapFrom(src => src.LastComment))
				.ForMember(dst => dst.LastCommentDate, map => map.MapFrom(src => src.LastCommentDate))
				.ForMember(dst => dst.LastCommentAuthor, map => map.MapFrom(src => src.LastCommentAuthor))
				.ForMember(dst => dst.LastCommentAuthorLogo, map => map.MapFrom(src => src.LastCommentAuthorLogo))

				.ForMember(dst => dst.OrderNo, map => map.MapFrom(src => src.OrderNo));

			CreateMap<ProductTypeInfo, TypeInfo>()
				.ForMember(dst => dst.Id, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.Value, map => map.MapFrom(src => src.Value));
			CreateMap<TicketTypeInfo, TypeInfo>()
				.ForMember(dst => dst.Id, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.Value, map => map.MapFrom(src => src.Value));
			CreateMap<TicketStatusTypeInfo, TypeInfo>()
				.ForMember(dst => dst.Id, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.Value, map => map.MapFrom(src => src.Value));
			CreateMap<TicketCostTypeInfo, TypeInfo>()
				.ForMember(dst => dst.Id, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.Value, map => map.MapFrom(src => src.Value));
		}
	}
}
