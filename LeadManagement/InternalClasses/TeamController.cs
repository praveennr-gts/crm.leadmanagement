using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public static class TeamController
    {
        #region Get 
        public static List<Team> GetAgentTeams()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            
            var agentTeams = new List<Team>();

            IDataParameter[] parameters = {
				new SqlParameter("@IdAppUser", currentUser.IdAppUser)
            };

            try
            {
                var teams = DbHelperSQL.RunProcedure("usp_CRM_GetAgentTeams", parameters, "teams");
                if (teams != null)
                {
                    agentTeams.AddRange(from DataRow record in teams.Tables[0].Rows select new Team(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("GetAgentTeams {0} Error ", currentUser.IdAppUser), ex));
            }

            return agentTeams;
        }
        #endregion

        public static List<AgentInfo> GetTeamAgentsByTeamId(int IdTeam)
        {
            // either one parameter is null - if you pass idlisting the files would be retrieved for idlisting
            // if you pass idlead the files for lead will be retrieved
            List<AgentInfo> agents = new List<AgentInfo>();

            SqlParameter[] parameters = new SqlParameter[]
                                                {
                                                   new SqlParameter("@IdTeam", IdTeam)
                                                   };

            try
            {
                DataSet teamAgents = DbHelperSQL.RunProcedure("usp_CRM_GetAgentsByIdTeam", parameters, "agents");
                if (teamAgents != null)
                {
                    agents.AddRange(from DataRow record in teamAgents.Tables[0].Rows select new AgentInfo(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("GetAgentsByIdTeam {0} Error ", Convert.ToString(IdTeam)), ex));

            }

            return agents;
        }
    }
}