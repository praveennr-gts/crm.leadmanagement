using System;

namespace Gabriels.CRM.BusinessLayer.Views.Validators
{
	public class ViewValidatorFactory : IViewValidatorFactory
	{
		public IViewValidator ViewFeatureValidator { get; set; }
		public IViewValidator ViewPermissionValidator { get; set; }

		public ViewValidatorFactory(Func<ViewFeatureValidator> viewFeatureValidatorDelegate, Func<ViewPermissionValidator> viewPermissionValidatorDelegate)
		{
			ViewFeatureValidator = viewFeatureValidatorDelegate();
			ViewPermissionValidator = viewPermissionValidatorDelegate();
		}
	}
}
