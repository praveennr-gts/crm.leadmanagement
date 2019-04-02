namespace Gabriels.CRM.DataAccessLayer.Entities.Common
{
	public class TypeIdValueInfo<T>
	{
		public int Id { get; set; }
		public T Value { get; set; }
	}
}