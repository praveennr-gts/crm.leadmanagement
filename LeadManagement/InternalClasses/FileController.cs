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
    public static class FileController
    {
        #region Get files
        [RequiresAuthentication]
        public static int CreateFolder(int IdFileType, string FileName,int IdParentFile, string Tag = "")
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            int idFile = -1;
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@Url", ""),
                                                new SqlParameter("@IdFileType", IdFileType),
                                                new SqlParameter("@IdParentFile", IdParentFile),
                                                new SqlParameter("@FileName", FileName),
												new SqlParameter("@Tag", Tag)
											};
            try
            {
                DataSet result = DbHelperSQL.RunProcedure("usp_File_CreateFile", parameters, "folder");
                if (result.Tables[0].Rows.Count > 0)
                {
                    idFile = Convert.ToInt32(result.Tables[0].Rows[0]["IdFile"]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CreateFolder {0}-{1}", AuthenticationToken, FileName), ex));
            }
            return idFile; 
        }

        public static bool DeleteFile (int IdFile)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdFile", IdFile)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_File_DeleteFile", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DeleteFile {0}", IdFile), ex));
            }
            return false;
        }
        [RequiresAuthentication]
        public static List<UploadedProtectedFile> GetProtectedFiles(string IdSource, int IdFileType)
        {
            // either one parameter is null - if you pass idlisting the files would be retrieved for idlisting
            // if you pass idlead the files for lead will be retrieved

            var currentUser = AuthenticationManager.CurrentUser;            
            string AuthenticationToken = currentUser.Token;
         
            List<UploadedProtectedFile> files = new List<UploadedProtectedFile>();
          
                SqlParameter[] parameters = new SqlParameter[]
                                                {
                                                   new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                    new SqlParameter("@IdSource", IdSource),
                                                   new SqlParameter("@IdFileType", IdFileType),
                                                };

                try
                {
                    DataSet agentFiles = DbHelperSQL.RunProcedure("usp_File_GetProtectedFiles", parameters, "Files");
                    if (agentFiles != null)
                    {
                        files.AddRange(from DataRow record in agentFiles.Tables[0].Rows select new UploadedProtectedFile(record));
                    }

                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(
                        new CRMException(String.Format("GetProtectedFiles IdSource:{0} IdFileType:{1} Error ", IdSource, IdFileType), ex));

                }
            
            return files;

        }
        [RequiresAuthentication]
        public static bool UpdateFile(int IdFile, int IdParentFile, string FileName, string IdAgent,string Tag = null)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAgent", IdAgent),
                                                new SqlParameter("@IdFile", IdFile),
                                                new SqlParameter("@FileName", FileName),
                                                new SqlParameter("@IdParentFile", IdParentFile),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@Tag", Tag)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_File_UpdateFile", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("UpdateFile {0}", IdFile), ex));
            }
            return false;

        }
        public static bool UpdateProtectedFile(int IdFile, int IdDocumentType)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdFile", IdFile),
                                                new SqlParameter("@IdDocumentType", IdDocumentType)                                                
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_GTS_UpdateCustomerDocument", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("UpdateFile {0}", IdFile), ex));
            }
            return false;

        }
        public static bool DeleteProtectedFile(int IdFile)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdFile", IdFile)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_File_DeleteProtectedFile", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DeleteFile {0}", IdFile), ex));
            }
            return false;

        }


        

        #endregion

    }
}