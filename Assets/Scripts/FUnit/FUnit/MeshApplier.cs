using UnityEngine;

namespace FUnit
{
	public class MeshApplier
	{
		private enum MeshOwner
		{
			Renderer,
			MeshFilter
		}

		private readonly global::UnityEngine.SkinnedMeshRenderer renderer;

		private readonly global::UnityEngine.MeshFilter meshFilter;

		private readonly MeshOwner ownerType;

		public global::UnityEngine.GameObject Owner => ((ownerType == MeshOwner.Renderer) ? ((global::UnityEngine.Component)renderer) : ((global::UnityEngine.Component)meshFilter)).gameObject;

		public global::UnityEngine.Mesh TargetMesh { get; }

		public MeshApplier(global::UnityEngine.SkinnedMeshRenderer renderer)
		{
			this.renderer = renderer;
			TargetMesh = renderer.sharedMesh;
			ownerType = MeshOwner.Renderer;
		}

		public MeshApplier(global::UnityEngine.MeshFilter meshFilter)
		{
			this.meshFilter = meshFilter;
			TargetMesh = meshFilter.sharedMesh;
			ownerType = MeshOwner.MeshFilter;
		}

		public MeshApplier(global::UnityEngine.SkinnedMeshRenderer renderer, global::UnityEngine.Mesh mesh)
		{
			this.renderer = renderer;
			TargetMesh = mesh;
			ownerType = MeshOwner.Renderer;
		}

		public MeshApplier(global::UnityEngine.MeshFilter meshFilter, global::UnityEngine.Mesh mesh)
		{
			this.meshFilter = meshFilter;
			TargetMesh = mesh;
			ownerType = MeshOwner.MeshFilter;
		}

		public static MeshApplier Create(global::UnityEngine.GameObject gameObject)
		{
			if (gameObject == null)
			{
				return null;
			}
			if (gameObject.TryGetComponent<global::UnityEngine.SkinnedMeshRenderer>(out var component))
			{
				return new MeshApplier(component);
			}
			if (gameObject.TryGetComponent<global::UnityEngine.MeshFilter>(out var component2))
			{
				return new MeshApplier(component2);
			}
			return null;
		}

		public static MeshApplier Create(global::UnityEngine.GameObject gameObject, global::UnityEngine.Mesh mesh)
		{
			if (gameObject == null)
			{
				return null;
			}
			if (gameObject.TryGetComponent<global::UnityEngine.SkinnedMeshRenderer>(out var component))
			{
				return new MeshApplier(component, mesh);
			}
			if (gameObject.TryGetComponent<global::UnityEngine.MeshFilter>(out var component2))
			{
				return new MeshApplier(component2, mesh);
			}
			return null;
		}

		public void ApplyMesh()
		{
			switch (ownerType)
			{
			case MeshOwner.Renderer:
				renderer.sharedMesh = TargetMesh;
				break;
			case MeshOwner.MeshFilter:
				meshFilter.sharedMesh = TargetMesh;
				meshFilter.mesh = TargetMesh;
				break;
			}
		}

		public override string ToString()
		{
			return $"{Owner} : {ownerType} : {TargetMesh}";
		}
	}
}
