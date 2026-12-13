using System.Collections.Generic;

namespace Sekai.Mysekai
{
	public class ColorFenceDrawDataCollection
	{
		public readonly global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiFixtureColorId, global::Sekai.Mysekai.ColorFenceDrawData> colorVariationDatas = new global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiFixtureColorId, global::Sekai.Mysekai.ColorFenceDrawData>();

		public void UnregisterTransforms()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.MysekaiFixtureColorId, global::Sekai.Mysekai.ColorFenceDrawData> colorVariationData in colorVariationDatas)
			{
				colorVariationData.Value.UnregisterTransforms();
			}
		}
	}
}
