using Gabriels.CRM.BusinessLayer.Entities.Contacts.SyncApi;
using RestSharp;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Contacts.SyncApi
{
    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public class ContactApi : IContactSyncApi
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ContactApi"/> class.
        /// </summary>
        /// <param name="apiClient"> an instance of ApiClient (optional)</param>
        /// <returns></returns>
        public ContactApi(ApiClient apiClient = null)
        {
            if (apiClient == null) // use the default one in Configuration
                this.ApiClient = Configuration.DefaultApiClient;
            else
                this.ApiClient = apiClient;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContactApi"/> class.
        /// </summary>
        /// <returns></returns>
        public ContactApi(string basePath)
        {
            this.ApiClient = new ApiClient(basePath);
        }

        /// <summary>
        /// Sets the base path of the API client.
        /// </summary>
        /// <param name="basePath">The base path</param>
        /// <value>The base path</value>
        public void SetBasePath(string basePath)
        {
            this.ApiClient.BasePath = basePath;
        }

        /// <summary>
        /// Gets the base path of the API client.
        /// </summary>
        /// <param name="basePath">The base path</param>
        /// <value>The base path</value>
        public string GetBasePath(string basePath)
        {
            return this.ApiClient.BasePath;
        }

        /// <summary>
        /// Gets or sets the API client.
        /// </summary>
        /// <value>An instance of the ApiClient</value>
        public ApiClient ApiClient { get; set; }

        /// <summary>
        /// Create contact Create a new contact.
        /// </summary>
        /// <param name="body">Contact object that needs to be added.</param> 
        /// <returns>ApiResponse</returns>            
        public CustomerOperationResponse CreateContact(SyncContact body)
        {
            // verify the required parameter 'body' is set
            if (body == null)
            {
                throw new ApiException(400, "Missing required parameter 'body' when calling CreateContact");
            }

            var path = "/contact";
            path = path.Replace("{format}", "json");

            var queryParams = new Dictionary<string, string>();
            var headerParams = new Dictionary<string, string>();
            var formParams = new Dictionary<string, string>();
            var fileParams = new Dictionary<string, FileParameter>();

            var postBody = ApiClient.Serialize(body); // http body (model) parameter

            // authentication setting, if any
            var authSettings = new string[] { };

            // make the HTTP request
            var response = (IRestResponse) ApiClient.CallApi(path, Method.POST, queryParams, postBody, headerParams,
                formParams, fileParams, authSettings);

            if (((int) response.StatusCode) >= 400)
            {
                throw new ApiException((int) response.StatusCode, "Error calling CreateContact: " + response.Content,
                    response.Content);
            }
            else if (((int) response.StatusCode) == 0)
            {
                throw new ApiException((int) response.StatusCode,
                    "Error calling CreateContact: " + response.ErrorMessage, response.ErrorMessage);
            }

            return (CustomerOperationResponse) ApiClient.Deserialize(response.Content,
                typeof(CustomerOperationResponse), response.Headers);
        }

        /// <summary>
        /// Creates list of contacts with given list. 
        /// </summary>
        /// <param name="body">List of contacts object</param> 
        /// <returns><list type="CustomerOperationResponse" /></returns>            
        public List<CustomerOperationResponse> CreateContactsWithList(List<SyncContact> body)
        {

            // verify the required parameter 'body' is set
            if (body == null)
            {
                throw new ApiException(400, "Missing required parameter 'body' when calling CreateContactsWithList");
            }


            var path = "/contact/createWithList";
            path = path.Replace("{format}", "json");

            var queryParams = new Dictionary<string, string>();
            var headerParams = new Dictionary<string, string>();
            var formParams = new Dictionary<string, string>();
            var fileParams = new Dictionary<string, FileParameter>();

            var postBody = ApiClient.Serialize(body); // http body (model) parameter

            // authentication setting, if any
            var authSettings = new string[] { };

            // make the HTTP request
            var response = (IRestResponse) ApiClient.CallApi(path, Method.POST, queryParams, postBody, headerParams,
                formParams, fileParams, authSettings);

            if (((int) response.StatusCode) >= 400)
            {
                throw new ApiException((int) response.StatusCode,
                    "Error calling CreateContactsWithList: " + response.Content, response.Content);
            }
            else if (((int) response.StatusCode) == 0)
            {
                throw new ApiException((int) response.StatusCode,
                    "Error calling CreateContactsWithList: " + response.ErrorMessage, response.ErrorMessage);
            }

            return (List<CustomerOperationResponse>) ApiClient.Deserialize(response.Content,
                typeof(List<CustomerOperationResponse>), response.Headers);
        }

        /// <summary>
        /// Delete contact Deletes an existing contact.
        /// </summary>
        /// <param name="syncedContactId">The Id of the contact that needs to be deleted.</param> 
        /// <returns>ApiResponse</returns>            
        public void DeleteContact(string syncedContactId)
        {

            // verify the required parameter 'syncedContactId' is set
            if (syncedContactId == null)
            {
                throw new ApiException(400, "Missing required parameter 'syncedContactId' when calling DeleteContact");
            }

            var path = "/contact/{SyncedContactId}";
            path = path.Replace("{format}", "json");
            path = path.Replace("{" + "SyncedContactId" + "}", ApiClient.ParameterToString(syncedContactId));

            var queryParams = new Dictionary<string, string>();
            var headerParams = new Dictionary<string, string>();
            var formParams = new Dictionary<string, string>();
            var fileParams = new Dictionary<string, FileParameter>();
            string postBody = null;

            // authentication setting, if any
            var authSettings = new string[] { };

            // make the HTTP request
            var response = (IRestResponse) ApiClient.CallApi(path, Method.DELETE, queryParams, postBody, headerParams,
                formParams, fileParams, authSettings);

            if (((int) response.StatusCode) >= 400)
            {
                throw new ApiException((int) response.StatusCode, "Error calling DeleteContact: " + response.Content,
                    response.Content);
            }
            else if (((int) response.StatusCode) == 0)
            {
                throw new ApiException((int) response.StatusCode,
                    "Error calling DeleteContact: " + response.ErrorMessage, response.ErrorMessage);
            }

            //return (CustomerOperationResponse)ApiClient.Deserialize(response.Content, typeof(CustomerOperationResponse), response.Headers);
        }

        /// <summary>
        /// Update contact Update an existing contact.
        /// </summary>
        /// <param name="syncedContactId">The Id of the contact that needs to be updated.</param> 
        /// <param name="body">Updated contact object</param> 
        /// <returns>ApiResponseSuccess</returns>            
        public CustomerOperationResponse UpdateContact(string syncedContactId, SyncContact body)
        {

            // verify the required parameter 'syncedContactId' is set
            if (syncedContactId == null)
            {
                throw new ApiException(400, "Missing required parameter 'syncedContactId' when calling UpdateContact");
            }

            // verify the required parameter 'body' is set
            if (body == null)
            {
                throw new ApiException(400, "Missing required parameter 'body' when calling UpdateContact");
            }


            var path = "/contact/{SyncedContactId}";
            path = path.Replace("{format}", "json");
            path = path.Replace("{" + "SyncedContactId" + "}", ApiClient.ParameterToString(syncedContactId));

            var queryParams = new Dictionary<string, string>();
            var headerParams = new Dictionary<string, string>();
            var formParams = new Dictionary<string, string>();
            var fileParams = new Dictionary<string, FileParameter>();

            var postBody = ApiClient.Serialize(body); // http body (model) parameter

            // authentication setting, if any
            var authSettings = new string[] { };

            // make the HTTP request
            var response = (IRestResponse) ApiClient.CallApi(path, Method.PUT, queryParams, postBody, headerParams,
                formParams, fileParams, authSettings);

            if (((int) response.StatusCode) >= 400)
            {
                throw new ApiException((int) response.StatusCode, "Error calling UpdateContact: " + response.Content,
                    response.Content);
            }
            else if (((int) response.StatusCode) == 0)
            {
                throw new ApiException((int) response.StatusCode,
                    "Error calling UpdateContact: " + response.ErrorMessage, response.ErrorMessage);
            }

            return (CustomerOperationResponse) ApiClient.Deserialize(response.Content,
                typeof(CustomerOperationResponse), response.Headers);
        }

        /// <summary>
        /// Update contacts Updates a list of contacts with given list.
        /// </summary>
        /// <param name="syncedContactIds">The Id of the contact that needs to be updated.</param> 
        /// <param name="body">Updated list of contacts objects.</param> 
        /// <returns>ApiResponseForList</returns>            
        public List<CustomerOperationResponse> UpdateContactsWithList(List<string> syncedContactIds,
            List<SyncContact> body)
        {

            // verify the required parameter 'syncedContactIds' is set
            if (syncedContactIds == null)
            {
                throw new ApiException(400,
                    "Missing required parameter 'syncedContactIds' when calling UpdateContactsWithList");
            }

            // verify the required parameter 'body' is set
            if (body == null)
            {
                throw new ApiException(400, "Missing required parameter 'body' when calling UpdateContactsWithList");
            }

            var path = "/contact/updateWithList";
            path = path.Replace("{format}", "json");
            path = path.Replace("{" + "SyncedContactIds" + "}", ApiClient.ParameterToString(syncedContactIds));

            var queryParams = new Dictionary<string, string>();
            var headerParams = new Dictionary<string, string>();
            var formParams = new Dictionary<string, string>();
            var fileParams = new Dictionary<string, FileParameter>();

            var postBody = ApiClient.Serialize(body); // http body (model) parameter

            // authentication setting, if any
            var authSettings = new string[] { };

            // make the HTTP request
            var response = (IRestResponse) ApiClient.CallApi(path, Method.POST, queryParams, postBody, headerParams,
                formParams, fileParams, authSettings);

            if (((int) response.StatusCode) >= 400)
            {
                throw new ApiException((int) response.StatusCode,
                    "Error calling UpdateContactsWithList: " + response.Content, response.Content);
            }
            else if (((int) response.StatusCode) == 0)
            {
                throw new ApiException((int) response.StatusCode,
                    "Error calling UpdateContactsWithList: " + response.ErrorMessage, response.ErrorMessage);
            }

            return (List<CustomerOperationResponse>) ApiClient.Deserialize(response.Content,
                typeof(List<CustomerOperationResponse>), response.Headers);
        }
    }
}