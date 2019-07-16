using System;
using System.Collections.Generic;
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

			var validatorConfiguration = await _configurationBL.GetValidatorConfigurationAsync(_applicationUserProvider.GetApplicationUser().Website.IdWebsite);

			try
			{
				var contactValidator = _jsSerializer.Deserialize<ContactValidator>(validatorConfiguration.ContactValidator);

				var validationResults = new List<ValidationResult>();

				foreach (var fieldValidator in contactValidator.FieldValidators)
				{
					var validator = new InlineValidator<string>();
					if (fieldValidator.Validator.IsRequired)
					{
						validator.RuleFor(s => s).NotNull().NotEmpty().WithMessage(string.Format("'{0}' is null or empty.", fieldValidator.FieldName))
							.DependentRules(() => { validator.RuleFor(s => s).Matches(fieldValidator.Validator.RegExp).WithMessage(string.Format("{0} for '{1}'", fieldValidator.Validator.RegExpMessage, fieldValidator.FieldName)); });
					}
					else if (!string.IsNullOrEmpty(fieldValidator.Validator.RegExp))
					{
						validator.RuleFor(s => s).Matches(fieldValidator.Validator.RegExp).WithMessage(string.Format("{0} for '{1}'", fieldValidator.Validator.RegExpMessage, fieldValidator.FieldName));
					}

					if (fieldValidator.FieldName == "Email")
					{
						foreach (var contactEmail in contact.Emails)
						{
							validationResults.Add(validator.Validate(contactEmail.Email));
						}
					}
					else
					{
						validationResults.Add(validator.Validate(typeof(Contact).GetProperty(fieldValidator.FieldName).GetValue(contact).ToString()));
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
