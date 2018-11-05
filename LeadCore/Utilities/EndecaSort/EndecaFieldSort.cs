using Endeca.Navigation;

namespace LeadCore.Utilities.EndecaSort
{
	public class EndecaFieldSort : IEndecaSort
	{
		private readonly string _fieldName;
		private readonly bool _sortAscending;

		public EndecaFieldSort(string fieldName, bool sortAscending)
		{
			_fieldName = fieldName;
			_sortAscending = sortAscending;
		}

		public ERecSortKey GetEndecaERecSortKey()
		{
			return new ERecSortKey(_fieldName, _sortAscending);
		}
	}
}
