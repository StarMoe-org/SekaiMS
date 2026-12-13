using System.Collections.Generic;

namespace Sekai.Mysekai.ContentList
{
	public interface IContentList<T>
	{
		global::System.Collections.Generic.IReadOnlyList<T> CellDataList { get; }
	}
}
