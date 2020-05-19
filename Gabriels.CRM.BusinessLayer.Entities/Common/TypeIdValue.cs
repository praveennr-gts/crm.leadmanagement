namespace Gabriels.CRM.BusinessLayer.Entities.Common
{
	public class TypeIdValue<T>
	{
		public int Id { get; set; }
		public T Value { get; set; }
	}
}