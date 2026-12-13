using System;
using UnityEngine.Rendering;

namespace Sekai.Mysekai.Data
{
	[global::System.SerializableAttribute]
	public class PassStencilSettings
	{
		public global::Sekai.Mysekai.StencilIdReference stencilIdReference;

		public global::UnityEngine.Rendering.CompareFunction stencilComp;

		public global::UnityEngine.Rendering.StencilOp stencilPassOp;

		public global::UnityEngine.Rendering.StencilOp stencilFailOp;

		public global::UnityEngine.Rendering.StencilOp stencilZFailOp;
	}
}
