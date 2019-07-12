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
			var contactValidator = _jsSerializer.Deserialize<ContactValidator>(validatorConfiguration.ContactValidator);

			var validator = new InlineValidator<Contact>();

			foreach (var fieldValidator in contactValidator.FieldValidators)
			{
				if (fieldValidator.Validator.IsRequired)
				{
					validator.RuleFor(c => fieldValidator.FieldName).NotNull().NotEmpty().WithMessage(string.Format("{0} is null or empty", fieldValidator.FieldName));
				}

				if (!string.IsNullOrEmpty(fieldValidator.Validator.RegExp))
				{
					validator.RuleFor(x => x.FirstName).Matches(fieldValidator.Validator.RegExp).WithMessage(fieldValidator.Validator.RegExpMessage);
				}
			}

			return validator;
		}
	}
}
