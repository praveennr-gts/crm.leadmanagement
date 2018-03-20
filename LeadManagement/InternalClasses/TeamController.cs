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

        #region Create
        [RequiresAuthentication]
        public static int CreateTeam(string Name, string Description, string IdAgentList, string IdAgentTeamLeaderList)
        {
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;

            int idTeam = -1;
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@Description", Description),
                                                new SqlParameter("@IdAgentList", IdAgentList),
                                                new SqlParameter("@IdAgentTeamLeaderList", IdAgentTeamLeaderList)
                                            };
            try
            {
                DataSet result = DbHelperSQL.RunProcedure("usp_CRM_CreateAgentTeam", parameters, "team");
                if (result.Tables[0].Rows.Count > 0)
                {
                   idTeam = Convert.ToInt32(result.Tables[0].Rows[0]["IdTeam"]);
                  
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Create Team {0}-{1}", IdAccountGroup, IdAccount), ex));
            }
            return idTeam;
        }
        #endregion
        #region Get 
        [RequiresAuthentication]
        public static List<Team> GetAgentTeams()
        {

            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
            List<Team> agentTeams = new List<Team>();

            SqlParameter[] parameters = new SqlParameter[]
                                                {
                                                   new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                   new SqlParameter("@IdAccount", IdAccount),
                                                   new SqlParameter("@IdAgent", IdAgent),
                                                };

            try
            {
                DataSet teams = DbHelperSQL.RunProcedure("usp_CRM_GetAgentTeams", parameters, "teams");
                if (teams != null)
                {
                    agentTeams.AddRange(from DataRow record in teams.Tables[0].Rows select new Team(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("GetAgentTeams {0}-{1} Error ", IdAccountGroup, IdAccount), ex));

            }

            return agentTeams;

        }
        #endregion
        #region update
        public static bool UpdateAgentTeam(int IdTeam, string Name, string Description, string IdAgentList, string IdAgentTeamLeaderList, string Active)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdTeam", IdTeam),
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@Description", Description),
                                                new SqlParameter("@Active", Active),
                                                new SqlParameter("@IdAgentList ", IdAgentList ),
                                                new SqlParameter("@IdAgentTeamLeaderList", IdAgentTeamLeaderList)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateAgentTeam", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("UpdateTeam {0}", IdTeam), ex));
            }
            return false;

        }
        #endregion
        #region Delete
        public static bool DeleteTeam(int IdTeam)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdTeam", IdTeam)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_DeleteAgentTeam", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DeleteTeam {0}", IdTeam), ex));
            }
            return false;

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