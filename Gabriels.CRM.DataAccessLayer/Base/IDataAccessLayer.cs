using Gabriels.CRM.DataAccessLayer.Entities;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Base
{
	public interface IDataAccessLayer<T1, T2> where T1 : IEntity
	{
		T2 Create(T1 entity);

		T1 GetById(T2 id);

		void Update(T1 entity);

		void Delete(T1 entity);
	}
}
