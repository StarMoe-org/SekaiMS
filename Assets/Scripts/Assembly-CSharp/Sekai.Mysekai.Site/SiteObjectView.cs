using System;
using System.Linq;
using CP;
using NaughtyAttributes;
using UnityEngine;

namespace Sekai.Mysekai.Site
{
	public class SiteObjectView : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.Renderer[] _renderers = global::System.Array.Empty<global::UnityEngine.Renderer>();

		private global::UnityEngine.Mesh _mesh;

		private global::UnityEngine.Material[] _copiedMaterials = global::System.Array.Empty<global::UnityEngine.Material>();

		private global::Sekai.Mysekai.MysekaiCollisionBox2D _collisionBox2D = new global::Sekai.Mysekai.MysekaiCollisionBox2D();

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private float _ditherAlpha = 1f;

		private bool _isDitherActive;

		private bool _isRendererActive = true;

		private global::UnityEngine.Vector3 _position;

		private global::UnityEngine.Quaternion _rotation;

		public global::Sekai.Mysekai.MysekaiCollisionBox2D CollisionBox => _collisionBox2D;

		[global::NaughtyAttributes.ShowNativePropertyAttribute]
		public float CameraDepth { get; set; }

		public global::UnityEngine.Bounds MeshBounds { get; private set; }

		public global::UnityEngine.Vector3 Position => _position;

		public global::UnityEngine.Quaternion Rotation => _rotation;

		[global::NaughtyAttributes.ShowNativePropertyAttribute]
		public bool IsCameraDitherTarget { get; set; }

		[global::NaughtyAttributes.ShowNativePropertyAttribute]
		public bool IsRaycastHit { get; set; }

		public bool IsRendererActive => _isRendererActive;

		private void Start()
		{
			_renderers = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>();
			global::UnityEngine.MeshFilter componentInChildren = gameObject.GetComponentInChildren<global::UnityEngine.MeshFilter>();
			if (componentInChildren != null)
			{
				_mesh = componentInChildren.sharedMesh;
			}
			if (_mesh != null)
			{
				MeshBounds = _mesh.bounds;
			}
			_copiedMaterials = (from m in _renderers.SelectMany((global::UnityEngine.Renderer r) => r.materials)
				where m != null
				select m).ToArray();
			SetDitherActive(active: true);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.ExistsInstance)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.Register(this);
			}
			SetCollisionBox();
			transform.GetPositionAndRotation(out _position, out _rotation);
		}

		private void OnDestroy()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.ExistsInstance)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.Unregister(this);
			}
			global::UnityEngine.Material[] copiedMaterials = _copiedMaterials;
			for (long num = 0L; num < copiedMaterials.Length; num++)
			{
				UnityEngine.Object.Destroy(copiedMaterials[(nint)num]);
				_copiedMaterials[(nint)num] = null;
				copiedMaterials = _copiedMaterials;
			}
			_copiedMaterials = global::System.Array.Empty<global::UnityEngine.Material>();
		}

		public void SetDitherAlpha(float alpha, bool force = false)
		{
			if (!force)
			{
				float ditherAlpha = _ditherAlpha;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (global::System.Math.Abs(ditherAlpha - alpha) < ((!(((!(global::System.Math.Abs(alpha) > global::System.Math.Abs(ditherAlpha))) ? global::System.Math.Abs(ditherAlpha) : global::System.Math.Abs(alpha)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(alpha) > global::System.Math.Abs(ditherAlpha))) ? global::System.Math.Abs(ditherAlpha) : global::System.Math.Abs(alpha)) * 1E-06f)))
				{
					return;
				}
			}
			global::UnityEngine.Material[] copiedMaterials = _copiedMaterials;
			_ditherAlpha = alpha;
			if (copiedMaterials.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				copiedMaterials[(nint)num].SetFloat(global::Sekai.ShaderPropertyID.MysekaiCharacter.DitherAlpha, alpha);
				if (num2 + 1 >= copiedMaterials.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetRendererActive(bool active, bool force = false)
		{
			if (!force && _isRendererActive == active)
			{
				return;
			}
			global::UnityEngine.Renderer[] renderers = _renderers;
			_isRendererActive = active;
			if (renderers.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				renderers[(nint)num].enabled = active;
				if (num2 + 1 >= renderers.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetDitherKeyword(bool active)
		{
			global::UnityEngine.Material[] copiedMaterials = _copiedMaterials;
			if (copiedMaterials.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::UnityEngine.Material material = copiedMaterials[(nint)num];
				if (!(material == null))
				{
					if (active)
					{
						material.DisableKeyword("_DISABLE_DITHER");
					}
					else
					{
						material.EnableKeyword("_DISABLE_DITHER");
					}
				}
				if (num + 1L >= copiedMaterials.Length)
				{
					break;
				}
				num++;
			}
		}

		public void SetDitherActive(bool active, bool force = false)
		{
			if (!force && _isDitherActive == active)
			{
				return;
			}
			global::UnityEngine.Material[] copiedMaterials = _copiedMaterials;
			_isDitherActive = active;
			if (copiedMaterials.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Material material = copiedMaterials[(nint)num];
				if (active)
				{
					material.DisableKeyword("_DISABLE_DITHER");
				}
				else
				{
					material.EnableKeyword("_DISABLE_DITHER");
				}
				if (num2 + 1 >= copiedMaterials.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetCollisionBox()
		{
			global::UnityEngine.MeshFilter componentInChildren = GetComponentInChildren<global::UnityEngine.MeshFilter>();
			global::UnityEngine.Mesh mesh = ((!global::CP.GameObjectUtility.IsNull(componentInChildren)) ? componentInChildren.mesh : GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>().sharedMesh);
			if (!(mesh == null))
			{
				_collisionBox2D.SetCenter(transform.position);
				global::Sekai.Mysekai.MysekaiCollisionBox2D collisionBox2D = _collisionBox2D;
				global::UnityEngine.Bounds bounds = mesh.bounds;
				global::UnityEngine.Bounds bounds2 = mesh.bounds;
				collisionBox2D.SetupHalfExtend(new global::UnityEngine.Vector2
				{
					x = bounds.extents.x + bounds.extents.x,
					y = bounds2.extents.z + bounds2.extents.z
				});
				_collisionBox2D.SetRotation(transform.eulerAngles.y);
			}
		}
	}
}
