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
			CreateMap<AgentInfo, Agent>()
				.ForMember(dst => dst.AgentName, map => map.ResolveUsing(
				src => (src.AgentNameFirst ?? "") + " " + (src.AgentNameLast ?? "")))
				.ForMember(dst => dst.AgentId, map => map.ResolveUsing(
					src => src.IdAgent ?? ""))
				.ForMember(dst => dst.Email, map => map.ResolveUsing(
					src => src.AgentEmail ?? ""))
				.ForMember(dst => dst.IdTeam, map => map.ResolveUsing(
					src => src.IdTeam ?? "0"))
				.ForMember(dst => dst.TeamName, map => map.UseValue(""))
				.ForMember(dst => dst.Token, map => map.UseValue(""))
				.ForMember(dst => dst.IsTeamLeader, map => map.ResolveUsing(
					src => src.IsTeamLeader.Equals("Y")))
				.ForMember(dst => dst.AgentDecodeSpokenLanguages, map => map.ResolveUsing(
					src => src.AgentDecodeSpokenLanguages.Equals("Y")))
				.ForMember(dst => dst.Active, map => map.ResolveUsing(
					src => src.Active == 1))
				.ForMember(dst => dst.IdAppUser, map => map.ResolveUsing(
					src => src.IdAppUser ?? 0));
		}
	}
}
