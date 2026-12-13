using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FenceMeshDrawData
	{
		[global::JetBrains.Annotations.CanBeNullAttribute]
		public readonly global::UnityEngine.Material material;

		public readonly global::UnityEngine.Mesh mesh;

		public readonly global::UnityEngine.Texture2D texture;

		public readonly global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> transforms = new global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>();

		public FenceMeshDrawData(global::UnityEngine.Texture2D texture, [global::JetBrains.Annotations.CanBeNullAttribute] global::UnityEngine.Material material, global::UnityEngine.Mesh mesh)
		{
			this.material = material;
			this.mesh = mesh;
			this.texture = texture;
		}

		public void UnregisterTransforms()
		{
			transforms.Clear();
		}
	}
}
