using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
  public static class PrintController
    {

        #region UpdatePrintOrderStatus

        public static bool UpdatePrintOrderStatus(int IdPrintOrder)
        {


            List<SqlParameter> parameters = new List<SqlParameter>
                                                {
                                                    new SqlParameter("@IdPrintOrder", IdPrintOrder)

                                                };
            SqlParameter processstatus = new SqlParameter
                                             {
                                                 ParameterName = "@ProcessStatus",
                                                 SqlDbType = SqlDbType.SmallInt,
                                                 Value = 0
                                             };
            parameters.Add(processstatus);

            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Utility_UpdateListingPrintOrderStatus", parameters.ToArray(),
                                         out rowsAffected);
                return (rowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(
                        String.Format("PrintController UpdatePrintOrderStatus  Error - IdPrintOrder [{0}]", IdPrintOrder),
                        ex));

            }
            return false;

        }

        #endregion

        #region GetPrintOrders
        [RequiresAuthentication]
        public static List<PrintOrder> GetPrintOrders()
        {
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

            List<PrintOrder> orders = new List<PrintOrder>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAgent", IdAgent),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount)
                                            };
            try
            {
                DataSet dsorders = DbHelperSQL.RunProcedure("usp_Listing_GetPrintOrder", parameters, "orders");
                if (dsorders != null)
                {
                    orders.AddRange(from DataRow record in dsorders.Tables[0].Rows select new PrintOrder(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(
                        String.Format("GetPrintOrders {0}-{1}-{2} Error ", IdAccount, IdAccountGroup,
                                      String.IsNullOrEmpty(IdAgent) ? "" : IdAgent), ex));

            }
            return orders;
        }
        #endregion
    }

   


public class PrintOrder{
        public int IdPrintOrder { get; set; }
        public string IdPrintOrderDisplay { get; set; }
        public int ProcessStatus { get; set; }
        public string TransactionAmount { get; set; }
        public int IdDocument { get; set; }
        public string IdListing { get; set; }
        public string DocumentContent { get; set; }
        public string DocumentName { get; set; }
        public string Date { get; set; }
        
        public PrintOrder(DataRow Record)
        {
            IdPrintOrder = Convert.ToInt32(Record["IdPrintOrder"]);
            ProcessStatus = Convert.ToInt32(Record["ProcessStatus"]);
            IdPrintOrderDisplay = Convert.ToString(Record["IdPrintOrderDisplay"]);
            TransactionAmount = Convert.ToString(Record["TransactionAmount"]);
            IdDocument = Convert.ToInt32(Record["IdDocument"]);
            DocumentContent = Convert.ToString(Record["DocumentContent"]);
            DocumentName = Convert.ToString(Record["DocumentName"]);
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			Date = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy");
            IdListing = Convert.ToString(Record["IdListing"]);
        }


    }
}