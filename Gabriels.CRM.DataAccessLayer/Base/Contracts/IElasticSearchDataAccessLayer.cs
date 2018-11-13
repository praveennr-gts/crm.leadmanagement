using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Base.Contracts
{
	internal interface IElasticSearchDataAccessLayer
	{
		Task IndexAsync<T>(T document) where T : class;

		Task UpdateAsync<T>(T document) where T : class;

		Task UpdatePartialAsync<T>(int id, object partialDocument) where T : class;
	}
}