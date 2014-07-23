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

        public static List<UploadedFile> GetUploadedFiles(string Id, string Type)
        {
            //TODO: @Brian will you modify the procedure or I should call different procedure?
            List<UploadedFile> files = new List<UploadedFile>();
            if (Type == "listing")
            {


                SqlParameter[] parameters = new SqlParameter[]
                                                {
                                                    new SqlParameter("@IdListing", Id)
                                                };
                try
                {
                    DataSet agentFiles = DbHelperSQL.RunProcedure("usp_Listing_GetFiles", parameters, "Files");
                    if (agentFiles != null)
                    {
                        files.AddRange(from DataRow record in agentFiles.Tables[0].Rows select new UploadedFile(record));
                    }

                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(
                        new CRMException(String.Format("GetUploadedFiles Id:{0} Type:{1} Error ", Id, Type), ex));

                }
            }
            return files;

        }
        public static ProcessActionResult GetFile(int IdListingFile, string Password)
        {

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdListingFile", IdListingFile),
                                                new SqlParameter("@Password", AuthenticationManager.GenerateMD5Hash(Password))
                                            };
            try
            {
                DataSet foundfile = DbHelperSQL.RunProcedure("usp_Listing_GetFileById", parameters, "file");
                if (foundfile != null)
                {
                    UploadedFile file = new UploadedFile(foundfile.Tables[0].Rows[0]);
                    return new ProcessActionResult {Status = true, Data = file, Message = ""};
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("GetFile IdListing:{0} Error ", IdListingFile), ex));

            }
            return new ProcessActionResult{Status=false, Data=null, Message="Invalid Password"};

        }

        #endregion

    }
}