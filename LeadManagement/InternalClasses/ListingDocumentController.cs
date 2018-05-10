using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using LeadManagement.InternalClasses;

namespace Gabriels.CRM.LeadManagement
{
    public static class ListingDocumentController
    {
        #region AddListingDocument
        [RequiresAuthentication]
        public static int AddListingDocument(string IdListing,
                            string IdDocumentTemplate,
                            int? IdDocumentType,
                            string DocumentName,
                            string DocumentContent,
                            string DocumentMetaData 
                            )
        {

            
            try
            {
                var currentUser = AuthenticationManager.CurrentUser;
                int IdAppUser = currentUser.IdAppUser;
                SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdListing", IdListing),
                                               new SqlParameter("@IdAppUser", IdAppUser),
                                               new SqlParameter("@IdDocumentTemplate", IdDocumentTemplate),
                                               new SqlParameter("@IdDocumentType", IdDocumentType),
                                               new SqlParameter("@DocumentName", DocumentName),
                                               new SqlParameter("@DocumentContent", DocumentContent),
                                               new SqlParameter("@DocumentMetaData", DocumentMetaData )
                                           };
               

                
                DataSet newListing = DbHelperSQL.RunProcedure("usp_Listing_CreateListingDocument", parameters, "document");
                if (newListing != null)
                {
                    DataRow row = newListing.Tables[0].Rows[0];
                    return Convert.ToInt32(row["IdDocument"]);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ListingDocumentController AddListingDocument  Error for idlisting[{0}]", IdListing), ex));

            }
            return -1;

        }
        #endregion
        #region UpdateListingDocument
        [RequiresAuthentication]
        public static bool UpdateListingDocument(int IdDocument,
                            string IdDocumentTemplate,
                            int? IdDocumentType,
                            string DocumentName,
                            string DocumentContent,
                            string DocumentMetaData
                            )
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;

            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdDocument", IdDocument),
                                               new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                               new SqlParameter("@IdDocumentTemplate", IdDocumentTemplate),
                                               new SqlParameter("@IdDocumentType", IdDocumentType),
                                               new SqlParameter("@DocumentName", DocumentName),
                                               new SqlParameter("@DocumentContent", DocumentContent),
                                               new SqlParameter("@DocumentMetaData", DocumentMetaData )
                                           };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Listing_UpdateListingDocument", parameters, out rowsAffected);
                return (rowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ListingDocumentController UpdateListingDocument  Error - IdDocument [{0}]", IdDocument), ex));

            }
            return false;

        }

       
        #endregion

        #region Custom_Warburg SubmitListingDocumentForReview

        public static bool SubmitListingDocumentForReview(int IdDocument)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdDocument", IdDocument)                                                
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_SubmitListingDocumentForReview", parameters, out rowsAffected);
                return (rowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ListingDocumentController SubmitListingDocumentForReview  Error - IdDocument [{0}]", IdDocument), ex));

            }
            return false;
        }

        #endregion

        #region UpdateListingDocumentPrintApprovalStatus

        public static bool UpdateListingDocumentPrintApprovalStatus(int IdAppUser, int IdDocument, int PrintApprovalStatus)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdDocument", IdDocument),
                                                new SqlParameter("@PrintApprovalStatus", PrintApprovalStatus),
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateListingDocumentPrintApprovalStatus", parameters, out rowsAffected);
                return (rowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ListingDocumentController UpdateListingDocumentPrintApprovalStatus  Error - IdDocument [{0}]", IdDocument), ex));

            }
            return false;
        }

        #endregion
        
        #region GetListingDocument
        public static List<ListingDocument> GetListingDocuments(string IdListing)
        {
            List<ListingDocument> listingDocuments = new List<ListingDocument>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdListing", IdListing)
                                            };
            try
            {
                DataSet listingDocumentsSet = DbHelperSQL.RunProcedure("usp_Listing_GetListingDocument", parameters, "listingdocuments");
                if (listingDocumentsSet != null)
                {
                    listingDocuments.AddRange(from DataRow record in listingDocumentsSet.Tables[0].Rows select new ListingDocument(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetListingDocuments  for {0} Error ", IdListing), ex));

            }
            return listingDocuments;
        }
        #endregion
        #region DeleteListingDocument
        [RequiresAuthentication]
        public static bool DeleteListingDocument(int IdDocument)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdDocument", IdDocument),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Listing_DeleteListingDocument", parameters, out rowsAffected);
                return (rowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ListingDocumentController DeleteListingDocument  Error - IdDocument [{0}]", IdDocument), ex));

            }
            return false;
        }
        #endregion


        #region GetListingDocumentTypes
        public static List<KeyValuePair<int, string>> GetListingDocumentTypes()
        {
            List<KeyValuePair<int, string>> listingDocumentTypes = new List<KeyValuePair<int, string>>();
            SqlParameter[] parameters = new SqlParameter[]{};
            try
            {
                DataSet types = DbHelperSQL.RunProcedure("usp_GetListingDocumentTypes", parameters, "listingdocumentstypes");
                if (types != null && types.Tables != null && types.Tables[0]!= null)
                {
                    listingDocumentTypes.AddRange(from DataRow record in types.Tables[0].Rows select new KeyValuePair<int, string>(Convert.ToInt32(record["IdDocumentType"]), Convert.ToString(record["DocumentType"])));
                }

}
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetListingDocumentTypes  for {0} Error "), ex));

            }
            return listingDocumentTypes;
        }
        #endregion

    }
}