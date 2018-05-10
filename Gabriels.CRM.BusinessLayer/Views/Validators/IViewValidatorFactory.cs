namespace Gabriels.CRM.BusinessLayer.Views.Validators
{
	public interface IViewValidatorFactory
	{
		IViewValidator ViewFeatureValidator { get; set; }
		IViewValidator ViewPermissionValidator { get; set; }
	}
}