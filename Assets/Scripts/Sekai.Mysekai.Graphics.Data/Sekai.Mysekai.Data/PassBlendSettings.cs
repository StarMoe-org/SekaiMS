using System;
using UnityEngine.Rendering;

namespace Sekai.Mysekai.Data
{
	[global::System.SerializableAttribute]
	public class PassBlendSettings
	{
		public UnityEngine.Rendering.BlendMode srcBlend = UnityEngine.Rendering.BlendMode.One;

		public UnityEngine.Rendering.BlendMode dstBlend;
	}
}
