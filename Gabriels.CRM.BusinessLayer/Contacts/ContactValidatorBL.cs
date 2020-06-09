using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Results;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Serialization;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	public class ContactValidatorBL : AbstractValidator<string>, IContactValidatorBL
	{
		private readonly IConfigurationBL _configurationBL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IJSSerializer _jsSerializer;

		public ContactValidatorBL(IConfigurationBL configurationBL, IApplicationUserProvider applicationUserProvider, IJSSerializer jsSerializer)
		{
			_configurationBL = configurationBL;
			_applicationUserProvider = applicationUserProvider;
			_jsSerializer = jsSerializer;
		}

		public async Task<IEnumerable<ValidationResult>> ValidateContactAsync(Contact contact)
		{
			var validatorConfiguration = await _configurationBL.GetValidatorConfigurationAsync(_applicationUserProvider.GetApplicationUser().Website.ClientIdWebsite);

			try
			{
				var contactValidator = _jsSerializer.Deserialize<ContactValidator>(validatorConfiguration.ContactValidator);

				var validationResults = new List<ValidationResult>();

				foreach (var fieldValidator in contactValidator.FieldValidators)
				{
					var validator = new InlineValidator<string>();
					var fieldValues = new List<string>();
					if (fieldValidator.FieldName == "Email")
					{
						if (contact.Emails != null)
							foreach (var contactEmail in contact.Emails.Where(e => !string.IsNullOrEmpty(e.Email)))
							{
								fieldValues.Add(contactEmail.Email);
							}
					}
					else
					{
						var value = typeof(Contact).GetProperty(fieldValidator.FieldName).GetValue(contact).ToString();
						if (!string.IsNullOrEmpty(value))
						{
							fieldValues.Add(value);
						}
					}

					validator.RuleFor(s => s)
						.NotNull()
						.NotEmpty()
						.WithMessage(string.Format("'{0}' is null or empty.", fieldValidator.FieldName))
						.When(n => fieldValidator.Validator.IsRequired)
						.DependentRules(() => {
							validator.RuleFor(s => s)
								.Matches(fieldValidator.Validator.RegExp)
								.WithMessage(string.Format("{0} for '{1}'", fieldValidator.Validator.RegExpMessage, fieldValidator.FieldName))
								.When(r => fieldValues.Count > 0 && !string.IsNullOrEmpty(fieldValidator.Validator.RegExp));
						});

					foreach (var fieldValue in fieldValues)
					{
						validationResults.Add(validator.Validate(fieldValue));
					}
				}

				return validationResults;
			}
			catch (Exception ex)
			{
				return new List<ValidationResult> { new ValidationResult(new List<ValidationFailure> { new ValidationFailure(ex.Source, ex.Message) }) };
			}
		}
	}
}
