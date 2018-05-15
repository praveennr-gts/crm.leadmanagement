using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.BusinessLayer.Exceptions
{
	public class ConfigurationException : CRMException
	{
		public ConfigurationException(string view, string feature)
			: base(string.Format("Feature '{0}' for view '{1}'", feature, view))
		{

		}
	}
}
