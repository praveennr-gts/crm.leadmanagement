using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public static class ServiceProviderController
    {
        #region Get ServiceProviders/ ServiceProvider Categories
        [RequiresAuthentication]
        public static ServiceProvider GetServiceProvider(int IdServiceProvider)
        {

            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                               new SqlParameter("@IdServiceProvider", IdServiceProvider),
                                               new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                            };
            try
            {
                DataSet serviceProviders = DbHelperSQL.RunProcedure("usp_CRM_GetServiceProviderById", parameters, "providers");
                if (serviceProviders != null)
                {
                    if (serviceProviders.Tables[0].Rows.Count > 0)
                    {
                        return new ServiceProvider(serviceProviders.Tables[0].Rows[0]);
                    }
                    
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Retrieving service provider id {0} Error ", IdServiceProvider), ex));

            }
            return null;
        }

        [RequiresAuthentication]
        public static List<ServiceProvider> GetServiceProviders(int? IdServiceProviderCategory = null)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;

            List<ServiceProvider> providers = new List<ServiceProvider>();
            
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdServiceProviderCategory", IdServiceProviderCategory)
                                            };
            try
            {
                DataSet serviceProviders = DbHelperSQL.RunProcedure("usp_CRM_GetServiceProvider", parameters, "providers");
                if (serviceProviders != null)
                {
                    providers.AddRange(from DataRow record in serviceProviders.Tables[0].Rows select new ServiceProvider(record));
                    return providers;
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Retrieving service providers for {0}-{1} Error ",  IdAccount.ToString(), IdAccountGroup.ToString()), ex));

            }
            return providers;

        }
        [RequiresAuthentication]

        public static List<KeyValuePair<int, string>> GetServiceProviderCategories()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            List<KeyValuePair<int, string>> categories = new List<KeyValuePair<int, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount)
                                            };
            try
            {
                DataSet serviceCategories = DbHelperSQL.RunProcedure("usp_CRM_GetServiceProviderCategory", parameters, "serviceprovidercategories");
                if (serviceCategories != null)
                {
                    categories.AddRange(from DataRow record in serviceCategories.Tables[0].Rows select new KeyValuePair<int, string>(Convert.ToInt32(record["IdServiceProviderCategory"]), Convert.ToString(record["Description"])));
                    
                }


            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("usp_CRM_GetServiceProviderCategory for {0}",IdAccount.ToString()), ex));

            }
            return categories;

        }
        #endregion

        #region Add Service Provider
        [RequiresAuthentication]
        public static KeyValuePair<int, string> AddServiceProvider(int IdServiceProviderCategory,
                                        string Name,
                                        string Email,
                                        string Phone,
                                        string Company,
                                        string ExtraInfo,
                                        string Website,
                                        string Tag = null
                                       )
        {
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdServiceProviderCategory", IdServiceProviderCategory),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@Email", Email),
                                                new SqlParameter("@Phone", Phone),
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@Company", Company),
                                                new SqlParameter("@Website", Website),
                                                new SqlParameter("@ExtraInfo", String.IsNullOrEmpty(ExtraInfo)?"{}":ExtraInfo),
                                                new SqlParameter("@Tag", Tag)
                                            };
 
	        try
            {
                DataSet ds = DbHelperSQL.RunProcedure("usp_CRM_CreateServiceProvider", parameters, "provider");
                int idServiceProvider = Convert.ToInt32(ds.Tables[0].Rows[0]["IdServiceProvider"]);
                return new KeyValuePair<int, string>(idServiceProvider, idServiceProvider > -1 ? "" : Convert.ToString(ds.Tables[0].Rows[0]["ErrorMessage"]));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AddServiceProvider IdAccount {0}", IdAccount), ex));
            }
            return new KeyValuePair<int, string>(-1, "Add Service Provider failed. Please retry.");
        }

        #endregion

        #region Update ServiceProvider
        [RequiresAuthentication]
        public static bool UpdateServiceProvider(int IdServiceProvider, 
                                        int IdServiceProviderCategory,
                                        string Name,
                                        string Email,
                                        string Phone,
                                        string Company,                                        
                                        string ExtraInfo,
                                        string Website,
                                        string Tag = null)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAppUser = currentUser.IdAppUser;

            if (!String.IsNullOrEmpty(Tag))
            {
                string[] tags = Tag.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(T => T.Trim()).ToArray();
                Tag = String.Join(",", tags);
            }
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdServiceProvider", IdServiceProvider),
                                                new SqlParameter("@IdServiceProviderCategory", IdServiceProviderCategory),
                                                new SqlParameter("@Email", Email),
                                                new SqlParameter("@Phone", Phone),
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@Company", Company),
                                                new SqlParameter("@Website", Website),
                                                new SqlParameter("@ExtraInfo", String.IsNullOrEmpty(ExtraInfo)?"{}":ExtraInfo),
                                                new SqlParameter("@Tag", Tag)
                                            };
            try
            {
                int rowsAffected = 0;
                //string temp =
                //    String.Format("usp_CRM_UpdateServiceProvider " +
                //                  String.Join(", ", parameters.Select(P => P.ParameterName + "=" + P.Value).ToArray()));
                DbHelperSQL.RunProcedure("usp_CRM_UpdateServiceProvider", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("UpdateServiceProvider IdContact {0}", IdServiceProvider), ex));
            }
            return false;
        }
        #endregion
        #region Delete ServiceProvider
        public static bool DeleteServiceProvider(int IdServiceProvider)
        {
            
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdServiceProvider", IdServiceProvider),
                                                new SqlParameter("@Active", 'N')
                                            };
            try
            {
                int rowsAffected = 0;
                //string temp =
                //    String.Format("usp_CRM_UpdateServiceProvider " +
                //                  String.Join(", ", parameters.Select(P => P.ParameterName + "=" + P.Value).ToArray()));
                DbHelperSQL.RunProcedure("usp_CRM_UpdateServiceProvider", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DeleteServiceProvider IdContact {0}", IdServiceProvider), ex));
            }
            return false;
        }
        #endregion

        #region Review
        [RequiresAuthentication]
        public static bool ReviewServiceProvider(int IdServiceProvider, int Rating, string Comments)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string IdAgent = currentUser.IdUser; 

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdServiceProvider", IdServiceProvider),
                                                new SqlParameter("@IdAgent", IdAgent),
                                                new SqlParameter("@Rating", Rating),
                                                new SqlParameter("@Comments", Comments)
                                            };
            try
            {
                int rowsAffected = 0;
                //string temp =
                //    String.Format("usp_CRM_AppendServiceProviderReview " +
                //                  String.Join(", ", parameters.Select(P => String.Format("{0}='{1}'", P.ParameterName,P.Value)).ToArray()));
                DbHelperSQL.RunProcedure("usp_CRM_AppendServiceProviderReview", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("ReviewServiceProvider IdContact {0}", IdServiceProvider), ex));
            }
            return false;
        }
        public static List<ServiceProviderReview> GetServiceProviderReviews(int IdServiceProvider)
        {
            List<ServiceProviderReview> providerReviews = new List<ServiceProviderReview>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdServiceProvider", IdServiceProvider)
                                            };
            try
            {
                DataSet reviews = DbHelperSQL.RunProcedure("usp_CRM_GetServiceProviderReview", parameters, "reviews");
                if (reviews != null)
                {
                    providerReviews.AddRange(from DataRow record in reviews.Tables[0].Rows select new ServiceProviderReview(record));
                    return providerReviews;
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM GetServiceProviderReviews {0} Error ", IdServiceProvider.ToString()), ex));

            }
            return providerReviews;
        }
       
        #endregion

    }
}