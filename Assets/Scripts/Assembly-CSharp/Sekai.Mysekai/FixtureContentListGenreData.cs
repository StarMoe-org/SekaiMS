using System.Collections.Generic;

namespace Sekai.Mysekai
{
	public sealed class FixtureContentListGenreData
	{
		public readonly global::System.Collections.Generic.IEnumerable<int> MainGenreIds;

		public readonly global::System.Collections.Generic.IEnumerable<int> SubGenreIds;

		public FixtureContentListGenreData(global::System.Collections.Generic.IEnumerable<int> mainGenreIds, global::System.Collections.Generic.IEnumerable<int> subGenreIds)
		{
			MainGenreIds = mainGenreIds;
			SubGenreIds = subGenreIds;
		}
	}
}
