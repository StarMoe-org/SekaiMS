using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Mysekai
{
	public class MysekaiFenceMeshInstancingDrawer : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.Vector3 CULLING_BOUNDS_CENTER;

		private global::UnityEngine.Vector3 CULLING_BOUNDS_SIZE;

		private const int SUBMESH_COUNT = 1;

		private const int INSTANCE_COUNT_PER_DRAW = 511;

		[global::UnityEngine.SerializeField]
		private bool _isActive;

		private readonly global::UnityEngine.RenderParams[] _renderParams;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::UnityEngine.Mesh _mesh;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::UnityEngine.Material _material;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::UnityEngine.Texture2D _texture;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> _transforms;

		private readonly global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4> _matrices;

		public void BindTransforms(global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> transforms)
		{
			_transforms = transforms;
		}

		public void UpdateMatrix()
		{
			global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> transforms = _transforms;
			if (transforms == null)
			{
				return;
			}
			_matrices.Clear();
			foreach (global::UnityEngine.Transform item in transforms)
			{
				if (item.gameObject.activeInHierarchy)
				{
					_matrices.Add(item.localToWorldMatrix);
				}
			}
		}

		public void Setup(global::UnityEngine.Texture2D texture2D, [global::JetBrains.Annotations.CanBeNullAttribute] global::UnityEngine.Material material, global::UnityEngine.Mesh mesh)
		{
			_mesh = mesh;
			_texture = texture2D;
			_material = material;
			global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			materialPropertyBlock.SetTexture(ShaderPropertyId.MainTex, texture2D);
			global::UnityEngine.RenderParams[] renderParams = _renderParams;
			global::UnityEngine.RenderParams renderParams2 = default;
			renderParams2 = new global::UnityEngine.RenderParams(material);
			float x = CULLING_BOUNDS_SIZE.x;
			float y = CULLING_BOUNDS_SIZE.y;
			float z = CULLING_BOUNDS_SIZE.z;
			global::UnityEngine.Vector3 cULLING_BOUNDS_CENTER = CULLING_BOUNDS_CENTER;
			if (renderParams.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Bounds worldBounds = new global::UnityEngine.Bounds
			{
				center = cULLING_BOUNDS_CENTER,
				extents = new global::UnityEngine.Vector3
				{
					x = x * 0.5f,
					y = y * 0.5f,
					z = z * 0.5f
				}
			};
			global::UnityEngine.RenderParams renderParams3 = renderParams2;
			renderParams3.worldBounds = worldBounds;
			renderParams3.matProps = materialPropertyBlock;
			renderParams3.shadowCastingMode = global::UnityEngine.Rendering.ShadowCastingMode.On;
			renderParams3.receiveShadows = true;
			renderParams[0] = renderParams3;
		}

		public void Render()
		{
			if (!_isActive || _mesh == null || _transforms == null)
			{
				return;
			}
			int count = _matrices.Count;
			if (count < 1)
			{
				return;
			}
			int num = count;
			int num2 = 0;
			while (true)
			{
				if (!(((global::UnityEngine.RenderParams)_renderParams[0]).material == null))
				{
					global::UnityEngine.RenderParams[] renderParams = _renderParams;
					if (renderParams == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.Graphics.RenderMeshInstanced(mesh: _mesh, instanceData: _matrices, instanceCount: global::System.Math.Min(511, num), rparams: in renderParams[0], submeshIndex: 0, startInstance: num2);
				}
				if (count <= num2 + 511)
				{
					break;
				}
				num += -511;
				num2 += 511;
			}
		}

		public void Show()
		{
			_isActive = true;
		}

		public void Hide()
		{
			_isActive = false;
		}

		public MysekaiFenceMeshInstancingDrawer()
		{
			CULLING_BOUNDS_SIZE.y = 10000f;
			CULLING_BOUNDS_SIZE.z = 10000f;
			CULLING_BOUNDS_CENTER.x = 0f;
			CULLING_BOUNDS_CENTER.y = 0f;
			CULLING_BOUNDS_CENTER.z = 0f;
			CULLING_BOUNDS_SIZE.x = 10000f;
			_isActive = true;
			_renderParams = new global::UnityEngine.RenderParams[1];
			_matrices = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>();
		}
	}
}
