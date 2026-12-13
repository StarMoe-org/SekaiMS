using System;
using UnityEngine;

namespace FUnit.RendererExtensions
{
	public static class RendererUtilities
	{
		public static int GetSubMeshCount(this global::UnityEngine.Renderer renderer)
		{
			global::UnityEngine.Mesh sharedMesh = renderer.GetSharedMesh();
			if (sharedMesh != null)
			{
				return sharedMesh.subMeshCount;
			}
			return 0;
		}

		public static global::UnityEngine.Mesh GetSharedMesh(this global::UnityEngine.Renderer renderer)
		{
			if (renderer == null)
			{
				return null;
			}
			if (renderer is null)
			{
				throw new global::System.NullReferenceException();
			}
			if (renderer is global::UnityEngine.SkinnedMeshRenderer)
			{
				return (renderer as global::UnityEngine.SkinnedMeshRenderer).sharedMesh;
			}
			if (renderer.TryGetComponent<global::UnityEngine.MeshFilter>(out var component))
			{
				return component.mesh;
			}
			return null;
		}
	}
}
