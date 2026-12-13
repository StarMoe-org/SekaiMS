using System.Collections.Generic;
using Sekai.Mysekai.Data;

namespace Sekai.Mysekai
{
	public class TreeFixtureDitherManagerModel
	{
		public const int Capacity = 256;

		public readonly global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.TreeFixtureView> TreeFixtureViewHashSet = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.TreeFixtureView>(256);

		public FieldCamera FieldCamera { get; set; }

		public global::Sekai.Mysekai.Data.MysekaiGraphicsConfig GraphicsConfig { get; set; }
	}
}
