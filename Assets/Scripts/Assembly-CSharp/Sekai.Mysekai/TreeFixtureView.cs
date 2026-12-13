using System.Collections.Generic;
using CP;
using NaughtyAttributes;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class TreeFixtureView : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.Mesh _mesh;

		private MysekaiCollisionBox2D _collisionBox2D = new MysekaiCollisionBox2D();

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private float _ditherAlpha = 1f;

		private bool _isDitherActive;

		private bool _isRendererActive = true;

		private global::System.Collections.Generic.IReadOnlyList<global::UnityEngine.Material> _fixtureMaterials;

		private bool _isSetup;

		public MysekaiCollisionBox2D CollisionBox => _collisionBox2D;

		[global::NaughtyAttributes.ShowNativePropertyAttribute]
		public float CameraDepth { get; set; }

		public global::UnityEngine.Bounds MeshBounds { get; private set; }

		public global::UnityEngine.Vector3 Position => transform.position;

		public global::UnityEngine.Quaternion Rotation => transform.rotation;

		[global::NaughtyAttributes.ShowNativePropertyAttribute]
		public bool IsCameraDitherTarget { get; set; }

		[global::NaughtyAttributes.ShowNativePropertyAttribute]
		public bool IsRaycastHit { get; set; }

		public bool IsRendererActive => _isRendererActive;

		public void Setup(global::System.Collections.Generic.IReadOnlyList<global::UnityEngine.Material> fixtureMaterials)
		{
			if (!_isSetup)
			{
				_isSetup = true;
				_fixtureMaterials = fixtureMaterials;
				global::UnityEngine.MeshFilter componentInChildren = gameObject.GetComponentInChildren<global::UnityEngine.MeshFilter>();
				if (componentInChildren != null)
				{
					_mesh = componentInChildren.sharedMesh;
				}
				if (_mesh != null)
				{
					MeshBounds = _mesh.bounds;
				}
				SetDitherActive(active: true);
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.TreeFixtureDitherManager>.ExistsInstance)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.TreeFixtureDitherManager>.Instance.Register(this);
				}
			}
		}

		private void OnDestroy()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.TreeFixtureDitherManager>.ExistsInstance)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.TreeFixtureDitherManager>.Instance.Unregister(this);
			}
		}

		public void SetDitherAlpha(float alpha)
		{
			global::System.Collections.Generic.IReadOnlyList<global::UnityEngine.Material> fixtureMaterials = _fixtureMaterials;
			_ditherAlpha = alpha;
			for (int num = 0; num < fixtureMaterials.Count; num++)
			{
				_fixtureMaterials[num].SetFloat(global::Sekai.ShaderPropertyID.MysekaiCharacter.DitherAlpha, alpha);
				fixtureMaterials = _fixtureMaterials;
			}
		}

		public void SetDitherActive(bool active, bool force = false)
		{
			global::System.Collections.Generic.IReadOnlyList<global::UnityEngine.Material> fixtureMaterials;
			int num;
			if (!force)
			{
				if (_isDitherActive == active)
				{
					return;
				}
				fixtureMaterials = _fixtureMaterials;
				_isDitherActive = active;
				num = 0;
			}
			else
			{
				fixtureMaterials = _fixtureMaterials;
				_isDitherActive = active;
				num = 0;
			}
			while (num < fixtureMaterials.Count)
			{
				global::UnityEngine.Material material = _fixtureMaterials[num];
				if (active)
				{
					material.DisableKeyword("_DISABLE_DITHER");
				}
				else
				{
					material.EnableKeyword("_DISABLE_DITHER");
				}
				fixtureMaterials = _fixtureMaterials;
				num++;
			}
		}
	}
}
