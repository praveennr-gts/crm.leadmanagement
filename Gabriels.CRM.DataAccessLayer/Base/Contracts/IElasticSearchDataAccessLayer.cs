using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Base.Contracts
{
	internal interface IElasticSearchDataAccessLayer
	{
		Task<bool> Index<T>(T document) where T : class;
	}
}