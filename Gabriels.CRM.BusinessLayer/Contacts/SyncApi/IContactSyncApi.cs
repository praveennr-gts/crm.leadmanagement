using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Contacts.SyncApi;

namespace Gabriels.CRM.BusinessLayer.Contacts.SyncApi
{
	/// <summary>
	/// Represents a collection of functions to interact with the API endpoints
	/// </summary>
	public interface IContactSyncApi
	{
		/// <summary>
		/// Create contact Create a new contact.
		/// </summary>
		/// <param name="body">Contact object that needs to be added.</param>
		/// <returns>ApiResponseSuccess</returns>
		CustomerOperationResponse CreateContact(SyncContact body);

		/// <summary>
		/// Creates list of contacts with given list. 
		/// </summary>
		/// <param name="body">List of contacts object</param>
		/// <returns>ApiResponseForList</returns>
		List<CustomerOperationResponse> CreateContactsWithList(List<SyncContact> body);

		/// <summary>
		/// Delete contact Deletes an existing contact.
		/// </summary>
		/// <param name="syncedContactId">The Id of the contact that needs to be deleted.</param>
		/// <param name="agentEmail">The agent's email that owns the contact.</param>
		/// <returns>ApiResponseSuccess</returns>
		void DeleteContact(int syncedContactId, string agentEmail);

		/// <summary>
		/// Update contact Update an existing contact.
		/// </summary>
		/// <param name="syncedContactId">The Id of the contact that needs to be updated.</param>
		/// <param name="body">Updated contact object</param>
		/// <returns>ApiResponseSuccess</returns>
		CustomerOperationResponse UpdateContact(int syncedContactId, SyncContact body);

		/// <summary>
		/// Update contacts Updates a list of contacts with given list.
		/// </summary>
		/// <param name="syncedContactIds">The Id of the contact that needs to be updated.</param>
		/// <param name="body">Updated list of contacts objects.</param>
		/// <returns>ApiResponseForList</returns>
		List<CustomerOperationResponse> UpdateContactsWithList(List<int> syncedContactIds, List<SyncContact> body);
	}
}