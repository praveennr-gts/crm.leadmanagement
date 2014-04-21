using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public static class CalendarController
    {
        #region Add New Calendar Event

        public static bool AddEvent(int IdAccountGroup, 
                                    int IdAccount, 
                                    string Title, 
                                    string Description, 
                                    char IsPrivate,
                                    string EventDate, 
                                    int IdEventType = 10,
                                    int EventDuration = -1, 
                                    int IdLead = -1, 
                                    int IdContact = -1, 
                                    string IdAgent = null)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup ),
                                                new SqlParameter("@IdAccount", IdAccount ),
                                                new SqlParameter("@IdAgent", IdAgent  ),
                                                new SqlParameter("@IdEventType", IdEventType),
                                                new SqlParameter("@Title", Title),
                                                new SqlParameter("@Description", Description),
                                                new SqlParameter("@IsPrivate", IsPrivate),
                                                new SqlParameter("@EventDate", EventDate),
                                                new SqlParameter("@EventDuration  ", EventDuration),
                                                new SqlParameter("@IdLead", IdLead ),
                                                new SqlParameter("@IdContact", IdContact )
                                               
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_CreateCalendarEvent", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("CreateCalendarEvent", ex));
            }
            return false;
        }

        #endregion
    }
}