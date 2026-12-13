using System.Collections.Generic;

namespace Sekai.Mysekai
{
	public interface IFixtureFootprint
	{
		GridBound BoundingBox { get; }

		global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.GridBound> AddUsingGridBounds { get; }
	}
}
