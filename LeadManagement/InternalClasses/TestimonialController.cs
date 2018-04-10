using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
    public class Testimonial
    {
        #region Fields and Properties - IdTestimonial, IdDeal, ProcessStatus, DateCreated, Rating, Message, DateSubmitted
        public int IdTestimonial { get; set; }        
        public int IdDeal { get; set; }
        public int ProcessStatus { get; set; }
        public string DateCreated { get; set; }
        public int Rating { get; set; }
        public string Message { get; set; }
        public string DateSubmitted { get; set; }
        #endregion
        #region constructors
        public Testimonial()
        {
      
        }
        public Testimonial(DataRow Record)
        {
            IdTestimonial = (Record.Table.Columns.Contains("IdTestimonial")) ? Convert.ToInt32(Record["IdTestimonial"]) : 0;
            IdDeal = (Record.Table.Columns.Contains("IdDeal")) ? Convert.ToInt32(Record["IdDeal"]) : 0;
            ProcessStatus = (Record.Table.Columns.Contains("ProcessStatus")) ? Convert.ToInt32(Record["ProcessStatus"]) : 0;
            Message = (Record.Table.Columns.Contains("Message")) ? Convert.ToString(Record["Message"]) : null;
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm tt");
            Rating = (!Record.Table.Columns.Contains("Rating")  || Record["Rating"] is DBNull) ? 0: Convert.ToInt16(Record["Rating"]);
			DateSubmitted = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateSubmitted"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm tt");
        }

        #endregion
    }

    public static class TestimonialController {
        public static bool ResendTestimonial(int IdTestimonial)
        {
            List<SqlParameter> parameters = new List<SqlParameter>
                                          {
                                                new SqlParameter("@IdTestimonial", IdTestimonial)
                                                
                                          };
            SqlParameter param = new SqlParameter("@ProcessStatus", SqlDbType.Int);
            param.Value = 0;
            parameters.Add(param);
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Utility_UpdateTestimonialProcessStatus", parameters.ToArray(), out rowsAffected);
                return (rowsAffected > 0);               
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ResendTestimonial IdTestimonial {0}", IdTestimonial), ex));
            }
            return false;
        }
        public static int RequestTestimonial(int IdDeal)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                                new SqlParameter("@IdDeal", IdDeal)
                                           };
            try
            {

                DataSet ds = DbHelperSQL.RunProcedure("usp_CRM_RequestTestimonial", parameters, "testimonial");
                return Convert.ToInt32(ds.Tables[0].Rows[0]["IdTestimonial"]);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("RequestTestimonial IdDeal {0}", IdDeal), ex));
            }
            return 0;
            
        }
       
        public static List<Testimonial> GetTestimonials(int IdDeal)
        {
           List<Testimonial> testimonials = new List<Testimonial>();
           SqlParameter[] parameters = new SqlParameter[]
                                           {
                                                new SqlParameter("@IdDeal", IdDeal)
                                           };
            try
            {

                DataSet ds = DbHelperSQL.RunProcedure("usp_CRM_GetTestimonial", parameters, "testimonial");
                if(ds != null && ds.Tables != null && ds.Tables.Count > 0 )
                    testimonials.AddRange(from DataRow record in ds.Tables[0].Rows select new Testimonial(record));

                return testimonials;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("GetTestimonials IdDeal {0}", IdDeal), ex));
            }
            return null;

        }


    }
}