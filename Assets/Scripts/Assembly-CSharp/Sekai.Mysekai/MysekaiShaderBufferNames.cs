using UnityEngine;

namespace Sekai.Mysekai
{
	public static class MysekaiShaderBufferNames
	{
		public static class Road
		{
			public static readonly int RoadConnection = global::UnityEngine.Shader.PropertyToID("_RoadConnectionBuf");

			public static readonly int AlphaTilingOffset = global::UnityEngine.Shader.PropertyToID("_AlphaTilingOffsetBuf");

			public static readonly int RoadCenter = global::UnityEngine.Shader.PropertyToID("_RoadCenterBuf");

			public static readonly int UseAlphaClip = global::UnityEngine.Shader.PropertyToID("_UseAlphaClipBuf");
		}
	}
}
