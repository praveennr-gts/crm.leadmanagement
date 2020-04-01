using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Runtime.Serialization;
using System.Text;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts.SyncApi
{
	/// <summary>
	/// 
	/// </summary>
	[DataContract (Name = "customerOperationResponse")]
	public class CustomerOperationResponse : IEquatable<CustomerOperationResponse>, IValidatableObject
	{
		/// <summary>
		/// Gets or Sets Id
		/// </summary>
		[DataMember(Name = "id", EmitDefaultValue = false)]
		[JsonProperty(PropertyName = "id")]
		public int? Id { get; set; }

		/// <summary>
		/// Gets or Sets SyncedContactId
		/// </summary>
		[DataMember(Name = "syncedContactId", EmitDefaultValue = false)]
		[JsonProperty(PropertyName = "syncedContactId")]
		public int? SyncedContactId { get; set; }

		/// <summary>
		/// Gets or Sets Successful
		/// </summary>
		[DataMember(Name = "successful", EmitDefaultValue = false)]
		[JsonProperty(PropertyName = "successful")]
		public bool? Successful { get; set; }

		/// <summary>
		/// Gets or Sets Message
		/// </summary>
		[DataMember(Name = "message", EmitDefaultValue = false)]
		[JsonProperty(PropertyName = "message")]
		public string Message { get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="CustomerOperationResponse" /> class.
		/// </summary>
		/// <param name="id">id.</param>
		/// <param name="syncedContactId">syncedContactId.</param>
		/// <param name="successful">successful (required).</param>
		/// <param name="message">message.</param>
		public CustomerOperationResponse(int? id = default(int?), int? syncedContactId = default(int?),
			bool? successful = default(bool?), string message = default(string))
		{
			// to ensure "successful" is required (not null)
			if (successful != null)
			{
				Successful = successful;
			}
			else
			{
				throw new InvalidDataException(
					"successful is a required property for CustomerOperationResponse and cannot be null");
			}

			Id = id;
			SyncedContactId = syncedContactId;
			Message = message;
		}

		/// <summary>
		/// Returns the string presentation of the object
		/// </summary>
		/// <returns>String presentation of the object</returns>
		public override string ToString()
		{
			var sb = new StringBuilder();
			sb.Append("class CustomerOperationResponse {\n");
			sb.Append("  Id: ").Append(Id).Append("\n");
			sb.Append("  SyncedContactId: ").Append(SyncedContactId).Append("\n");
			sb.Append("  Successful: ").Append(Successful).Append("\n");
			sb.Append("  Message: ").Append(Message).Append("\n");
			sb.Append("}\n");
			return sb.ToString();
		}

		/// <summary>
		/// Get the JSON string presentation of the object
		/// </summary>
		/// <returns>JSON string presentation of the object</returns>
		public string ToJson()
		{
			return JsonConvert.SerializeObject(this, Formatting.Indented);
		}

		/// <summary>
		/// Returns true if objects are equal
		/// </summary>
		/// <param name="input">Object to be compared</param>
		/// <returns>Boolean</returns>
		public override bool Equals(object input)
		{
			return this.Equals(input as CustomerOperationResponse);
		}

		/// <summary>
		/// Returns true if CustomerOperationResponse instances are equal
		/// </summary>
		/// <param name="input">Instance of CustomerOperationResponse to be compared</param>
		/// <returns>Boolean</returns>
		public bool Equals(CustomerOperationResponse input)
		{
			return input != null &&
				(this.Id == input.Id || this.Id != null && this.Id.Equals(input.Id)) &&
				(this.SyncedContactId == input.SyncedContactId || this.SyncedContactId != null && this.SyncedContactId.Equals(input.SyncedContactId)) &&
				(this.Successful == input.Successful || this.Successful != null && this.Successful.Equals(input.Successful)) && 
				(this.Message == input.Message || this.Message != null && this.Message.Equals(input.Message));
		}

		/// <summary>
		/// Gets the hash code
		/// </summary>
		/// <returns>Hash code</returns>
		public override int GetHashCode()
		{
			unchecked // Overflow is fine, just wrap
			{
				int hashCode = 41;
				if (this.Id != null)
					hashCode = hashCode * 59 + this.Id.GetHashCode();
				if (this.SyncedContactId != null)
					hashCode = hashCode * 59 + this.SyncedContactId.GetHashCode();
				if (this.Successful != null)
					hashCode = hashCode * 59 + this.Successful.GetHashCode();
				if (this.Message != null)
					hashCode = hashCode * 59 + this.Message.GetHashCode();
				return hashCode;
			}
		}

		/// <summary>
		/// To validate all properties of the instance
		/// </summary>
		/// <param name="validationContext">Validation context</param>
		/// <returns>Validation Result</returns>
		IEnumerable<System.ComponentModel.DataAnnotations.ValidationResult> IValidatableObject.Validate(ValidationContext validationContext)
		{
			yield break;
		}
	}
}