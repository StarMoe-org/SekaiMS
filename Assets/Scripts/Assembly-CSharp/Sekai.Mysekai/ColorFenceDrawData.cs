using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ColorFenceDrawData
	{
		public readonly global::System.Collections.Generic.Dictionary<global::UnityEngine.Mesh, global::Sekai.Mysekai.FenceMeshDrawData> meshDatas = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Mesh, global::Sekai.Mysekai.FenceMeshDrawData>();

		public void UnregisterTransforms()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::UnityEngine.Mesh, global::Sekai.Mysekai.FenceMeshDrawData> meshData in meshDatas)
			{
				meshData.Value.UnregisterTransforms();
			}
		}
	}
}
