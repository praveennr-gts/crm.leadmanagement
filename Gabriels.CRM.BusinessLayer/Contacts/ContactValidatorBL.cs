using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Serialization;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	public class ContactValidatorBL : AbstractValidator<Contact>, IContactValidatorBL
	{
		private readonly IConfigurationDAL _configurationDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IJSSerializer _jsSerializer;

		public ContactValidatorBL(IConfigurationDAL configurationDAL, IApplicationUserProvider applicationUserProvider, IJSSerializer jsSerializer)
		{
			_configurationDAL = configurationDAL;
			_applicationUserProvider = applicationUserProvider;
			_jsSerializer = jsSerializer;
		}

		public async Task<InlineValidator<Contact>> SetContactValidator()
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var validatorConfiguration = await _configurationDAL.GetValidatorConfigurationAsync(user.Website.IdWebsite);
			//var contactValidator = _jsSerializer.Deserialize<ContactValidator>(validatorConfiguration.ContactValidator);

			var firstNameFieldValidator = new FieldValidator { FieldName = "FirstName", Validator = new Validator { IsRequired = true, RegExp = "/^[a-z ,.'-]+$/i", RegExpMessage = "Invalid characters were detected" } };
			var lastNameFieldValidator = new FieldValidator { FieldName = "LastName", Validator = new Validator { IsRequired = true, RegExp = "/^[a-z ,.'-]+$/i", RegExpMessage = "Invalid characters were detected" } };
			//var emailFieldValidator = new FieldValidator { FieldName = "Email", Validator = new Validator { IsRequired = true, RegExp = "^\w+@[a-zA-Z_]+?\.[a-zA-Z]{2,3}$", RegExpMessage = "Invalid characters were detected" } };
			var fieldValidators = new List<FieldValidator>();
			fieldValidators.Add(firstNameFieldValidator);
			fieldValidators.Add(lastNameFieldValidator);
			//fieldValidators.Add(emailFieldValidator);
			var contactValidator = new ContactValidator { FieldValidators = fieldValidators };

			var validator = new InlineValidator<Contact>();

			foreach (var fieldValidator in contactValidator.FieldValidators)
			{
				var contactField = typeof(Contact).GetProperty(fieldValidator.FieldName);
				var name = contactField.Name;
				if (fieldValidator.Validator.IsRequired)
				{
					validator.RuleFor(c => c).NotNull().NotEmpty().WithName(fieldValidator.FieldName).WithMessage(string.Format("{0} is null or empty", fieldValidator.FieldName));
				}

				//if (!string.IsNullOrEmpty(fieldValidator.Validator.RegExp))
				//{
				//	validator.RuleFor(c => contactField).Matches(fieldValidator.Validator.RegExp).WithName(fieldValidator.FieldName).WithMessage(fieldValidator.Validator.RegExpMessage);
				//}
			}

			return validator;
		}
	}
}
