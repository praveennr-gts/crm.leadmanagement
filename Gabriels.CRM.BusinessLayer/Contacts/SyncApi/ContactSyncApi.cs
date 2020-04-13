using Gabriels.CRM.BusinessLayer.Entities.Contacts.SyncApi;
using RestSharp;
using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.BusinessLayer.EnviromentVariables;

namespace Gabriels.CRM.BusinessLayer.Contacts.SyncApi
{
    /// <summary>
    /// Represents a collection of functions to interact with the API endpoints
    /// </summary>
    public class ContactSyncApi : IContactSyncApi
    {
        private readonly IEnviromentVariablesBL _environmentVariablesBL;
        //private const string OverwriteContactSyncAgentEmailEnvironmentVariable = "OverwriteContactSyncAgentEmail";
        //private readonly string OverwriteContactSyncAgentEmail = _environmentVariablesBL
        //    .GetEnvironmentVariableAsync(OverwriteContactSyncAgentEmailEnvironmentVariable);
        private readonly string OverwriteContactSyncAgentEmail = "abigail";

        #region Contructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ContactSyncApi"/> class.
        /// </summary>
        /// <param name="apiClient"> an instance of ApiClient (optional)</param>
        /// <returns></returns>
        public ContactSyncApi(ApiClient apiClient = null)
        {
            if (apiClient == null) // use the default one in Configuration
            {
                this.ApiClient = Configuration.DefaultApiClient;
            }
            else
            {
                this.ApiClient = apiClient;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContactSyncApi"/> class.
        /// </summary>
        /// <returns></returns>
        public ContactSyncApi(string basePath)
        {
            this.ApiClient = new ApiClient(basePath);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContactSyncApi"/> class.
        /// </summary>
        /// <param name="environmentVariablesBL">The <see cref="IEnviromentVariablesBL"/> instance.</param>
        /// <param name="apiClient"> an instance of ApiClient (optional)</param>
        /// <returns></returns>
        public ContactSyncApi(IEnviromentVariablesBL environmentVariablesBL, ApiClient apiClient = null)
            : this(apiClient)
        {
            _environmentVariablesBL = environmentVariablesBL;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContactSyncApi"/> class.
        /// </summary>
        /// <param name="environmentVariablesBL">The <see cref="IEnviromentVariablesBL"/> instance.</param>
        /// <param name="basePath">The ApiClient's base path.</param>
        /// <returns></returns>
        public ContactSyncApi(IEnviromentVariablesBL environmentVariablesBL, string basePath) : this(basePath)
        {
            _environmentVariablesBL = environmentVariablesBL;
        }

        #endregion Constructors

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
        /// Sets the base path of the API client.
        /// </summary>
        /// <param name="basePath">The base path</param>
        /// <value>The base path</value>
        public void SetBasePath(string basePath)
        {
            this.ApiClient.BasePath = basePath;
        }

        /// <summary>
        /// Gets the authorization token of the API client.
        /// </summary>
        /// <param name="token">The authorization token</param>
        /// <value>The authorization token</value>
        public string GetToken(string token)
        {
            return this.ApiClient.Token;
        }

        /// <summary>
        /// Sets the authorization token of the API client.
        /// </summary>
        /// <param name="token">The authorization token</param>
        /// <value>The authorization token</value>
        public void SeToken(string token)
        {
            this.ApiClient.Token = token;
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
        /// <param name="overwriteAgentEmail">Overwrite agent's email with this value.</param>
        /// <returns>ApiResponse</returns>            
        public CustomerOperationResponse CreateContact(SyncContact body, string overwriteAgentEmail = "")
        {
            // check if we need an overwrite for the original agent email
            TryOverwriteAgentEmail(body, overwriteAgentEmail);

            // verify the required parameter 'body' is set
            if (body == null)
            {
                throw new ApiException(400, "Missing required parameter 'body' when calling CreateContact");
            }
            
            // verify the required parameter 'email' is set
            if (string.IsNullOrWhiteSpace(body.Email))
            {
                throw new ApiException(400, "Missing required parameter 'email' when calling CreateContact");
            }

            // verify the required parameter 'agentEmail' is set
            var agentEmail = body.AgentEmail;
            if (string.IsNullOrWhiteSpace(agentEmail))
            {
                throw new ApiException(400, "Missing required parameter 'Agent Email' when calling CreateContact");
            }

            var path = "/api/v1/ls/agent/{email}/customer";
            path = path.Replace("{email}", agentEmail);

            var queryParams = new Dictionary<string, string>();
            var headerParams = new Dictionary<string, string>();
            var formParams = new Dictionary<string, string>();
            var fileParams = new Dictionary<string, FileParameter>();

            var postBody = ApiClient.Serialize(body); // http body (model) parameter

            // authentication setting, if any
            var authSettings = new[] {"ReSource"};

            // make the HTTP request
            var response = (IRestResponse) ApiClient.CallApi(path, Method.POST, queryParams, postBody, headerParams, formParams, fileParams, authSettings);

            if (((int) response.StatusCode) >= 400)
            {
                throw new ApiException((int) response.StatusCode, $"Error calling CreateContact: {response.Content}", response.Content);
            }
            else if (((int) response.StatusCode) == 0)
            {
                throw new ApiException((int) response.StatusCode, $"Error calling CreateContact: {response.ErrorMessage}", response.ErrorMessage);
            }

            return (CustomerOperationResponse) ApiClient.Deserialize(response.Content, typeof(CustomerOperationResponse), response.Headers);
        }

        /// <summary>
        /// Creates list of contacts with given list. 
        /// </summary>
        /// <param name="body">List of contacts object</param>
        /// <param name="overwriteAgentEmail">Overwrite agent's email with this value.</param>
        /// <returns><list type="CustomerOperationResponse" /></returns>            
        public List<CustomerOperationResponse> CreateContactsWithList(List<SyncContact> body, string overwriteAgentEmail = "")
        {
            // check if we need an overwrite for the original agent email
            TryOverwriteMultipleAgentEmail(body, overwriteAgentEmail);

            // verify the required parameter 'body' is set
            if (body == null)
            {
                throw new ApiException(400, "Missing required parameter 'body' when calling CreateContactsWithList");
            }
            
            // verify the required parameter 'email' is set
            if (body.Any(contact => string.IsNullOrWhiteSpace(contact.Email)))
            {
                throw new ApiException(400, "Missing required parameter 'email' when calling CreateContactsWithList");
            }

            // verify the required parameter 'agentEmail' is set
            var agentEmail = body.FirstOrDefault(i => !string.IsNullOrWhiteSpace(i.AgentEmail))?.AgentEmail;
            if (string.IsNullOrWhiteSpace(agentEmail))
            {
                throw new ApiException(400, "Missing required parameter 'Agent Email' when calling CreateContactsWithList");
            }

            var path = "/api/v1/ls/agent/{email}/customers";
            path = path.Replace("{email}", agentEmail);

            var queryParams = new Dictionary<string, string>();
            var headerParams = new Dictionary<string, string>();
            var formParams = new Dictionary<string, string>();
            var fileParams = new Dictionary<string, FileParameter>();

            var postBody = ApiClient.Serialize(body); // http body (model) parameter

            // authentication setting, if any
            var authSettings = new[] {"ReSource"};

            // make the HTTP request
            var response = (IRestResponse) ApiClient.CallApi(path, Method.POST, queryParams, postBody, headerParams, formParams, fileParams, authSettings);

            //TODO: see if this is true!
            // Do no throw error here because we can't process the good ones anymore.
            //if (((int) response.StatusCode) >= 400)
            //{
            //    throw new ApiException((int) response.StatusCode, $"Error calling CreateContactsWithList: {response.Content}", response.Content);
            //}
            //else if (((int) response.StatusCode) == 0)
            //{
            //    throw new ApiException((int) response.StatusCode, $"Error calling CreateContactsWithList: {response.ErrorMessage}", response.ErrorMessage);
            //}

            return (List<CustomerOperationResponse>) ApiClient.Deserialize(response.Content, typeof(List<CustomerOperationResponse>), response.Headers);
        }

        /// <summary>
        /// Delete contact Deletes an existing contact.
        /// </summary>
        /// <param name="syncedContactId">The Id of the contact that needs to be deleted.</param>
        /// <param name="agentEmail">The agent's email that owns the contact.</param>
        /// <param name="overwriteAgentEmail">Overwrite agent's email with this value.</param>
        /// <returns>ApiResponse</returns>            
        public void DeleteContact(int syncedContactId, string agentEmail, string overwriteAgentEmail = "")
        {
            // check if we need an overwrite for the original agent email
            agentEmail = OverwriteAgentEmail(agentEmail, overwriteAgentEmail);

            // verify the required parameter 'syncedContactId' is set
            if (syncedContactId <= 0)
            {
                throw new ApiException(400, "Missing required parameter 'syncedContactId' when calling DeleteContact");
            }

            // verify the required parameter 'agentEmail' is set
            if (string.IsNullOrWhiteSpace(agentEmail))
            {
                throw new ApiException(400, "Missing required parameter 'Agent Email' when calling UpdateContactsWithList");
            }

            var path = "/api/v1/ls/agent/{email}/customer/{syncedContactId}";
            path = path.Replace("{email}", agentEmail);
            path = path.Replace("{syncedContactId}", ApiClient.ParameterToString(syncedContactId));

            var queryParams = new Dictionary<string, string>();
            var headerParams = new Dictionary<string, string>();
            var formParams = new Dictionary<string, string>();
            var fileParams = new Dictionary<string, FileParameter>();
            string postBody = null;

            // authentication setting, if any
            var authSettings = new[] {"ReSource"};

            // make the HTTP request
            var response = (IRestResponse) ApiClient.CallApi(path, Method.DELETE, queryParams, postBody, headerParams, formParams, fileParams, authSettings);

            if (((int) response.StatusCode) >= 400)
            {
                throw new ApiException((int) response.StatusCode, "Error calling DeleteContact: " + response.Content, response.Content);
            }
            else if (((int) response.StatusCode) == 0)
            {
                throw new ApiException((int) response.StatusCode, "Error calling DeleteContact: " + response.ErrorMessage, response.ErrorMessage);
            }

            //return (CustomerOperationResponse)ApiClient.Deserialize(response.Content, typeof(CustomerOperationResponse), response.Headers);
        }

        /// <summary>
        /// Update contact Update an existing contact.
        /// </summary>
        /// <param name="syncedContactId">The Id of the contact that needs to be updated.</param> 
        /// <param name="body">Updated contact object</param>
        /// <param name="overwriteAgentEmail">Overwrite agent's email with this value.</param>
        /// <returns>ApiResponseSuccess</returns>            
        public CustomerOperationResponse UpdateContact(int syncedContactId, SyncContact body, string overwriteAgentEmail = "")
        {
            // check if we need an overwrite for the original agent email
            TryOverwriteAgentEmail(body, overwriteAgentEmail);

            // verify the required parameter 'syncedContactId' is set
            if (syncedContactId <= 0)
            {
                //throw new ApiException(400, "Missing required parameter 'syncedContactId' when calling UpdateContact");
                return CreateContact(body);
            }

            // verify the required parameter 'body' is set
            if (body == null)
            {
                throw new ApiException(400, "Missing required parameter 'body' when calling UpdateContact");
            }

            // verify the required parameter 'email' is set
            if (string.IsNullOrWhiteSpace(body.Email))
            {
                throw new ApiException(400, "Missing required parameter 'email' when calling UpdateContact");
            }

            // verify the required parameter 'agentEmail' is set
            var agentEmail = body.AgentEmail;
            if (string.IsNullOrWhiteSpace(agentEmail))
            {
                throw new ApiException(400, "Missing required parameter 'Agent Email' when calling UpdateContact");
            }

            var path = "/api/v1/ls/agent/{email}/customer/{syncedContactId}";
            path = path.Replace("{email}", agentEmail);
            path = path.Replace("{syncedContactId}", ApiClient.ParameterToString(syncedContactId));

            var queryParams = new Dictionary<string, string>();
            var headerParams = new Dictionary<string, string>();
            var formParams = new Dictionary<string, string>();
            var fileParams = new Dictionary<string, FileParameter>();

            var postBody = ApiClient.Serialize(body); // http body (model) parameter

            // authentication setting, if any
            var authSettings = new[] {"ReSource"};

            // make the HTTP request
            var response = (IRestResponse) ApiClient.CallApi(path, Method.PUT, queryParams, postBody, headerParams, formParams, fileParams, authSettings);

            if (((int) response.StatusCode) >= 400)
            {
                throw new ApiException((int) response.StatusCode, $"Error calling UpdateContact: {response.Content}", response.Content);
            }
            else if (((int) response.StatusCode) == 0)
            {
                throw new ApiException((int) response.StatusCode, $"Error calling UpdateContact: {response.ErrorMessage}", response.ErrorMessage);
            }

            return (CustomerOperationResponse) ApiClient.Deserialize(response.Content, typeof(CustomerOperationResponse), response.Headers);
        }

        /// <summary>
        /// Update contacts Updates a list of contacts with given list.
        /// </summary>
        /// <param name="body">Updated list of contacts objects.</param>
        /// <param name="overwriteAgentEmail">Overwrite agent's email with this value.</param>
        /// <returns>ApiResponseForList</returns>            
        public List<CustomerOperationResponse> UpdateContactsWithList(List<SyncContact> body, string overwriteAgentEmail = "")
        {
            // check if we need an overwrite for the original agent email
            TryOverwriteMultipleAgentEmail(body, overwriteAgentEmail);

            // verify the required parameter 'body' is set
            if (body == null || body.Count < 1)
            {
                throw new ApiException(400, "Missing required parameter 'body' when calling UpdateContactsWithList");
            }
            
            // verify the required parameter 'email' is set
            if (body.Any(contact => string.IsNullOrWhiteSpace(contact.Email)))
            {
                throw new ApiException(400, "Missing required parameter 'email' when calling CreateContactsWithList");
            }

            // verify the required parameter 'agentEmail' is set
            var agentEmail = body.FirstOrDefault(i => !string.IsNullOrWhiteSpace(i.AgentEmail))?.AgentEmail;
            if (string.IsNullOrWhiteSpace(agentEmail))
            {
                throw new ApiException(400, "Missing required parameter 'Agent Email' when calling UpdateContactsWithList");
            }

            var path = "/api/v1/ls/agent/{email}/customers";
            path = path.Replace("{email}", agentEmail);

            var queryParams = new Dictionary<string, string>();
            var headerParams = new Dictionary<string, string>();
            var formParams = new Dictionary<string, string>();
            var fileParams = new Dictionary<string, FileParameter>();

            var postBody = ApiClient.Serialize(body); // http body (model) parameter

            // authentication setting, if any
            var authSettings = new[] {"ReSource"};

            // make the HTTP request
            var response = (IRestResponse) ApiClient.CallApi(path, Method.PUT, queryParams, postBody, headerParams, formParams, fileParams, authSettings);

            //TODO: see if this is true!
            // Do no throw error here because we can't process the good ones anymore.
            //if (((int) response.StatusCode) >= 400)
            //{
            //    throw new ApiException((int) response.StatusCode, $"Error calling UpdateContactsWithList: {response.Content}", response.Content);
            //}
            //else if (((int) response.StatusCode) == 0)
            //{
            //    throw new ApiException((int) response.StatusCode, $"Error calling UpdateContactsWithList: {response.ErrorMessage}", response.ErrorMessage);
            //}

            return (List<CustomerOperationResponse>) ApiClient.Deserialize(response.Content, typeof(List<CustomerOperationResponse>), response.Headers);
        }

        private void TryOverwriteMultipleAgentEmail(List<SyncContact> contacts, string overwriteAgentEmail)
        {
            foreach (var contact in contacts)
            {
                TryOverwriteAgentEmail(contact, overwriteAgentEmail);
            }
        }

        private void TryOverwriteAgentEmail(SyncContact contact, string overwriteAgentEmail)
        {
            contact.AgentEmail = OverwriteAgentEmail(contact.AgentEmail, overwriteAgentEmail);
        }

        private string OverwriteAgentEmail(string originalAgentEmail, string overwriteAgentEmail) =>
            !string.IsNullOrWhiteSpace(OverwriteContactSyncAgentEmail) && OverwriteContactSyncAgentEmail.Contains("@")
                ? OverwriteContactSyncAgentEmail
                : !string.IsNullOrWhiteSpace(overwriteAgentEmail) && overwriteAgentEmail.Contains("@")
                    ? overwriteAgentEmail
                    : originalAgentEmail;
    }
}