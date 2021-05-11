using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Entities.Teams
{
	public class AgentInfo
	{
		public string AgentNameFirst { get; set; }
		public string AgentNameLast { get; set; }
		public string IdAgent { get; set; }
		public string AgentEmail { get; set; }
		public string AuthenticationToken { get; set; }
		public string IdTeam { get; set; }
		public string TeamName { get; set; }
		public string IsTeamLeader { get; set; }
		public string AgentDecodeSpokenLanguages { get; set; }
		public int Active { get; set; }
		public int? IdAppUser { get; set; }
	}
}
