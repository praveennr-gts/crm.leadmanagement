using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.SupportService;
using Gabriels.CRM.BusinessLayer.Entities.SupportService.TicketData;
using Gabriels.CRM.DataAccessLayer.Entities.SupportService;
using Gabriels.CRM.DataAccessLayer.Entities.SupportService.TicketDataInfo;
using Gabriels.CRM.DataAccessLayer.Entities.SupportService.TicketTypes;
using System;
using System.Collections.Generic;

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
				.ForMember(dst => dst.IdTicket, map => map.MapFrom(src => src.IdTicket))
				.ForMember(dst => dst.Title, map => map.MapFrom(src => src.Title))
				.ForMember(dst => dst.IdAppUser, map => map.MapFrom(src => src.IdAppUser))
				.ForMember(dst => dst.UserName, map => map.MapFrom(src => src.UserName))
				.ForMember(dst => dst.Token, map => map.MapFrom(src => src.Token))

				.ForMember(dst => dst.DateCreated, map => map.MapFrom(src => src.DateCreated))
				.ForMember(dst => dst.DateApproved, map => map.MapFrom(src => src.DateApproved))
				.ForMember(dst => dst.DateCompleted, map => map.MapFrom(src => src.DateCompleted))
				.ForMember(dst => dst.Amount, map => map.MapFrom(src => src.Amount))
				.ForMember(dst => dst.GTSAssignee, map => map.MapFrom(src => src.GTSAssignee))

				.ForMember(dst => dst.IdTicketType, map => map.MapFrom(src => src.IdType))
				.ForMember(dst => dst.IdTicketStatusType, map => map.MapFrom(src => src.IdStatus))
				.ForMember(dst => dst.IdTicketCostType, map => map.MapFrom(src => src.IdCostType))
				.ForMember(dst => dst.IdProductType, map => map.MapFrom(src => src.IdProductType))

				.ForMember(dst => dst.LastComment, map => map.MapFrom(src => src.LastComment))
				.ForMember(dst => dst.LastCommentDate, map => map.MapFrom(src => src.LastCommentDate))
				.ForMember(dst => dst.LastCommentAuthor, map => map.MapFrom(src => src.LastCommentAuthor))
				.ForMember(dst => dst.LastCommentAuthorLogo, map => map.MapFrom(src => src.LastCommentAuthorLogo))

				.ForMember(dst => dst.OrderNo, map => map.MapFrom(src => src.OrderNo));
			CreateMap<TicketInfo, Ticket>()
				.ForMember(dst => dst.IdTicket, map => map.MapFrom(src => src.IdTicket))
				.ForMember(dst => dst.Title, map => map.MapFrom(src => src.Title))
				.ForMember(dst => dst.IdAppUser, map => map.MapFrom(src => src.IdAppUser))
				.ForMember(dst => dst.UserName, map => map.MapFrom(src => src.UserName))
				.ForMember(dst => dst.Token, map => map.MapFrom(src => src.Token))

				.ForMember(dst => dst.DateCreated, map => map.MapFrom(src => src.DateCreated))
				.ForMember(dst => dst.DateApproved, map => map.MapFrom(src => src.DateApproved))
				.ForMember(dst => dst.DateCompleted, map => map.MapFrom(src => src.DateCompleted))
				.ForMember(dst => dst.Amount, map => map.MapFrom(src => src.Amount))
				.ForMember(dst => dst.GTSAssignee, map => map.MapFrom(src => src.GTSAssignee))

				.ForMember(dst => dst.IdType, map => map.MapFrom(src => src.IdTicketType))
				.ForMember(dst => dst.IdStatus, map => map.MapFrom(src => src.IdTicketStatusType))
				.ForMember(dst => dst.IdCostType, map => map.MapFrom(src => src.IdTicketCostType))
				.ForMember(dst => dst.IdProductType, map => map.MapFrom(src => src.IdProductType))
				.ForMember(dst => dst.IdSSLTicketStatus, map => map.MapFrom(src => (SSLTicketStatus)src.IdSSLTicketStatusType))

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

			CreateMap<InvolvedUserInfo, InvolvedUser>()
				.ForMember(dst => dst.IdAppUser, map => map.MapFrom(src => src.IdAppUser))
				.ForMember(dst => dst.UserName, map => map.MapFrom(src => src.UserName))
				.ForMember(dst => dst.UserLogo, map => map.MapFrom(src => src.UserLogo))
				.ForMember(dst => dst.IsStaffMember, map => map.MapFrom(src => src.IsStaffMember));

			CreateMap<CommentInfo, Comment>()
				.ForMember(dst => dst.IdAppUser, map => map.MapFrom(src => src.IdAppUser))
				.ForMember(dst => dst.IdTicket, map => map.MapFrom(src => src.IdTicket))
				.ForMember(dst => dst.IdComment, map => map.MapFrom(src => src.IdComment))
				.ForMember(dst => dst.Text, map => map.MapFrom(src => src.Comment))
				.ForMember(dst => dst.AttachedName, map => map.MapFrom(src => src.AttachedName))
				.ForMember(dst => dst.AttachedUrl, map => map.MapFrom(src => src.AttachedUrl))
				.ForMember(dst => dst.DateCreated, map => map.MapFrom(src => src.DateCreated))
				.ForMember(dst => dst.DateUpdated, map => map.MapFrom(src => src.DateUpdated));

			CreateMap<Tuple<IEnumerable<TicketInfo>, IEnumerable<InvolvedUserInfo>, IEnumerable<CommentInfo>>,
				Tuple<IEnumerable<Ticket>, IEnumerable<InvolvedUser>, IEnumerable<Comment>>>();

			CreateMap<SearchDataInfo, SearchData>()
				.ForMember(dst => dst.IdAppUser, map => map.MapFrom(src => src.IdAppUser))
				.ForMember(dst => dst.Title, map => map.MapFrom(src => src.Title))
				.ForMember(dst => dst.Category, map => map.MapFrom(src => src.Category));
			CreateMap<LoginTokenDataInfo, LoginTokenData>()
				.ForMember(dst => dst.Token, map => map.MapFrom(src => src.Token));
			CreateMap<SearchTicketDataInfo, SearchTicketData>()
				.ForMember(dst => dst.IdTicket, map => map.MapFrom(src => src.IdTicket));

			CreateMap<SupportTeamMemberInfo, SupportTeamMember>();
			CreateMap<RoundRobinUserInfo, RoundRobinUser>();
			CreateMap<RoundRobinUser, RoundRobinUserInfo>();
		}
	}
}
