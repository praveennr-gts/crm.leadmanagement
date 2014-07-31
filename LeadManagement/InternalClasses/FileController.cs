using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public static class FileController
    {
        #region Get files

        public static List<UploadedFile> GetUploadedFiles(string IdListing, string IdLead)
        {
            // either one parameter is null - if you pass idlisting the files would be retrieved for idlisting
            // if you pass idlead the files for lead will be retrieved
            List<UploadedFile> files = new List<UploadedFile>();
          
                SqlParameter[] parameters = new SqlParameter[]
                                                {
                                                   new SqlParameter("@IdListing", IdListing),
                                                   new SqlParameter("@IdLead", IdLead),
                                                };

                try
                {
                    DataSet agentFiles = DbHelperSQL.RunProcedure("usp_File_GetFiles", parameters, "Files");
                    if (agentFiles != null)
                    {
                        files.AddRange(from DataRow record in agentFiles.Tables[0].Rows select new UploadedFile(record));
                    }

                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(
                        new CRMException(String.Format("GetUploadedFiles Id:{0} IdLead:{1} Error ", IdListing, IdLead), ex));

                }
            
            return files;

        }

        public static List<Media> GetMedia(int IdAccount, int IdAccountGroup)
        {
            // either one parameter is null - if you pass idlisting the files would be retrieved for idlisting
            // if you pass idlead the files for lead will be retrieved
            List<Media> media = new List<Media>();

            SqlParameter[] parameters = new SqlParameter[]
                                                {
                                                   new SqlParameter("@IdAccount", IdAccount),
                                                   new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                };

            try
            {
                DataSet mediaFiles = DbHelperSQL.RunProcedure("usp_File_GetMediaFiles", parameters, "Media");
                if (mediaFiles != null)
                {
                    media.AddRange(from DataRow record in mediaFiles.Tables[0].Rows select new Media(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException("GetMedia", ex));

            }

            return media;

        }
        #endregion

    }
}