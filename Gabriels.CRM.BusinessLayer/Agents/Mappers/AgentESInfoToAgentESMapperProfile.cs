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
			CreateMap<AgentESInfo, AgentES>();
		}
	}
}
