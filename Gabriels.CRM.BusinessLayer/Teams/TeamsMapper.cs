using System;
using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Teams;
using Gabriels.CRM.DataAccessLayer.Entities.Teams;

namespace Gabriels.CRM.BusinessLayer.Teams
{
	public class TeamsMapper : Profile
	{
		public TeamsMapper()
		{
			CreateMap<TeamInfo, Team>();

			CreateMap<AgentInfo, Agent>()
				.ForMember(dst => dst.AgentName, map => map.MapFrom(
				src => (src.AgentNameFirst ?? "") + " " + (src.AgentNameLast ?? "")))
				.ForMember(dst => dst.AgentId, map => map.MapFrom(
					src => src.IdAgent ?? ""))
				.ForMember(dst => dst.Email, map => map.MapFrom(
					src => src.AgentEmail ?? ""))
				.ForMember(dst => dst.IdTeam, map => map.MapFrom(
					src => src.IdTeam ?? "0"))
				.ForMember(dst => dst.TeamName, map => map.MapFrom((src, dest, result) => string.Empty))
				.ForMember(dst => dst.Token, map => map.MapFrom((src, dest, result) => string.Empty))
				.ForMember(dst => dst.IsTeamLeader, map => map.MapFrom(
					src => src.IsTeamLeader.Equals("Y")))
				.ForMember(dst => dst.AgentDecodeSpokenLanguages, map => map.MapFrom(
					src => src.AgentDecodeSpokenLanguages ?? ""))
				.ForMember(dst => dst.Active, map => map.MapFrom(
					src => src.Active == 1))
				.ForMember(dst => dst.IdAppUser, map => map.MapFrom(
					src => src.IdAppUser ?? 0));
		}
	}
}
