using System;
using CP;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Mysekai
{
	[global::UnityEngine.ExecuteInEditMode]
	public class PlainBackground : global::UnityEngine.MonoBehaviour
	{
		private static class PropertyId
		{
			public static readonly int PositionZ = global::UnityEngine.Shader.PropertyToID("_PositionZ");
		}

		[global::UnityEngine.SerializeField]
		private float _plainBackgroundDistance = 30f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.MeshFilter _mesh;

		[global::UnityEngine.SerializeField]
		public global::UnityEngine.Camera _camera;

		private global::UnityEngine.MeshRenderer _meshRenderer;

		private readonly global::UnityEngine.Vector3[] _meshVertices = new global::UnityEngine.Vector3[4];

		private global::UnityEngine.Mesh _cachedMesh;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::UnityEngine.Material _material;

		private void Start()
		{
			global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
			_meshRenderer = GetComponent<global::UnityEngine.MeshRenderer>();
			if (_meshRenderer != null)
			{
				_material = _meshRenderer.material;
			}
			else
			{
				global::CP.LogUtility.LogError("Plain Background のマテリアルが見つかりませんでした");
			}
		}

		private void OnDestroy()
		{
			global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
			if (_cachedMesh != null)
			{
				UnityEngine.Object.Destroy(_cachedMesh);
				_cachedMesh = null;
			}
			if (_material != null)
			{
				UnityEngine.Object.Destroy(_material);
				_material = null;
			}
		}

		public void Setup(global::UnityEngine.Camera camera)
		{
			_cachedMesh = _mesh.mesh;
			_camera = camera;
			SetupVertices(_cachedMesh);
		}

		private void OnEnable()
		{
			SetupVertices(_cachedMesh);
		}

		private void SetupVertices(global::UnityEngine.Mesh mesh)
		{
			if (!(mesh == null))
			{
				global::UnityEngine.Vector3[] meshVertices = _meshVertices;
				if (meshVertices.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				meshVertices[0] = new global::UnityEngine.Vector3
				{
					x = -1f,
					y = -1f
				};
				_meshVertices[1] = new global::UnityEngine.Vector3
				{
					x = 1f,
					y = -1f
				};
				_meshVertices[2] = new global::UnityEngine.Vector3
				{
					x = -1f,
					y = 1f
				};
				global::UnityEngine.Vector3[] meshVertices2 = _meshVertices;
				if (3u >= (uint)meshVertices2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				meshVertices2[3] = new global::UnityEngine.Vector3
				{
					x = 1f,
					y = 1f
				};
				mesh.vertices = _meshVertices;
			}
		}

		public void ChangeTexture(global::UnityEngine.Texture2D texture)
		{
			global::UnityEngine.MeshRenderer component = _mesh.GetComponent<global::UnityEngine.MeshRenderer>();
			if (!(component == null))
			{
				global::UnityEngine.Material material = component.material;
				material.mainTexture = texture;
				component.material = material;
			}
		}

		private void OnBeginCameraRendering(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera cam)
		{
			if (!(_camera == null) && !(_cachedMesh == null) && cam.Equals(_camera))
			{
				if (_material != null)
				{
					_material.SetFloat(PropertyId.PositionZ, _plainBackgroundDistance);
				}
				global::UnityEngine.Transform transform = base.transform;
				global::UnityEngine.Vector3 position = cam.transform.position;
				global::UnityEngine.Vector3 forward = cam.transform.forward;
				float nearClipPlane = cam.nearClipPlane;
				transform.position = new global::UnityEngine.Vector3
				{
					x = position.x + forward.x * nearClipPlane,
					y = position.y + forward.y * nearClipPlane,
					z = position.z + forward.z * nearClipPlane
				};
			}
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (!pauseStatus)
			{
				SetupVertices(_cachedMesh);
			}
		}
	}
}
