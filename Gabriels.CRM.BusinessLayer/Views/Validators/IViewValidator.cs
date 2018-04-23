using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Views.Validators
{
	public interface IViewValidator
	{
		Task<bool> IsValidAsync(string view);
	}
}
