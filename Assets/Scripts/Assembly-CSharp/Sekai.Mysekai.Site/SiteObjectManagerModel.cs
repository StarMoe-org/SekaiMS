using System.Collections.Generic;
using Sekai.Mysekai.Data;

namespace Sekai.Mysekai.Site
{
	public class SiteObjectManagerModel
	{
		public const int Capacity = 2048;

		public readonly global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.Site.SiteObjectView> SiteObjectViewList = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.Site.SiteObjectView>(2048);

		public global::Sekai.Mysekai.FieldCamera FieldCamera { get; set; }

		public global::Sekai.Mysekai.Data.MysekaiGraphicsConfig GraphicsConfig { get; set; }
	}
}
