using System;
using AutoMapper;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Sales.Elements;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Agents;

namespace Gabriels.CRM.BusinessLayer.Agents.Mappers
{
	public class AgentESInfoToAgentESMapperProfile : Profile
	{
		public AgentESInfoToAgentESMapperProfile()
		{
			CreateMap<AgentESInfo, AgentES>()
				.ForMember(dst => dst.IdAgent, map => map.MapFrom(src => src.Id))
				.ForMember(dst => dst.Agent1Name, map => map.MapFrom(src => src.Meta.Name))
				.ForMember(dst => dst.Agent1NameLast, map => map.MapFrom(src => src.Meta.LastName));
		}
	}
}
