using Endeca.Navigation;

namespace LeadCore.Utilities.EndecaSort
{
	public class EndecaStratifySort : IEndecaSort
	{
		private readonly string _fieldName;

		public EndecaStratifySort(string fieldName)
		{
			_fieldName = fieldName;
		}

		public ERecSortKey GetEndecaERecSortKey()
		{
			return new ERecSortKey(string.Format("Endeca.stratify(collection()/record[{0}],*)", _fieldName));
		}
	}
}
