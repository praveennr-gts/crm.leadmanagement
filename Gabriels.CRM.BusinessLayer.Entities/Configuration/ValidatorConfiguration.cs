using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Configuration
{
	public class ValidatorConfiguration : IBusinessEntity
	{
		public string ContactValidator { get; set; }

		public string ContactUploadValidator { get; set; }
	}
}
