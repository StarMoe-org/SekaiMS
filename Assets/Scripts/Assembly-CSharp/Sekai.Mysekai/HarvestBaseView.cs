using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using NaughtyAttributes;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public abstract class HarvestBaseView : global::UnityEngine.MonoBehaviour, ICollisionObject
	{
		[global::UnityEngine.SerializeField]
		private float radius;

		[global::UnityEngine.SerializeField]
		private global::Sekai.MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType;

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.ReadOnlyAttribute]
		private bool isRareObject;

		private readonly global::System.Collections.Generic.List<global::UnityEngine.Renderer> _renderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();

		[global::UnityEngine.SerializeField]
		private MysekaiCollisionType collisionType;

		private global::UnityEngine.AI.NavMeshObstacle _navMeshObstacle;

		private global::System.Action<global::Sekai.Mysekai.ICollisionObject> _onPlayerCollisionEnterFunction;

		private global::System.Action<global::Sekai.Mysekai.ICollisionObject> _onPlayerCollisionExitFunction;

		public float Radius
		{
			get
			{
				return radius;
			}
			set
			{
				radius = value;
			}
		}

		public MysekaiCollisionType CollisionType
		{
			get
			{
				return collisionType;
			}
			set
			{
				collisionType = value;
			}
		}

		public global::UnityEngine.Vector3 Position => transform.position;

		public global::UnityEngine.Quaternion Rotation => transform.rotation;

		public global::UnityEngine.Vector3 LocalPosition => transform.localPosition;

		public MysekaiUniqueID UniqueId { get; private set; }

		public bool IsRareFixture { get; private set; }

		public global::Sekai.MysekaiSiteHarvestFixtureType MysekaiSiteHarvestFixtureType
		{
			get
			{
				return mysekaiSiteHarvestFixtureType;
			}
			set
			{
				mysekaiSiteHarvestFixtureType = value;
			}
		}

		public virtual void Setup(MysekaiUniqueID uid, bool isRareFixture, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionEnterFunction = null, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionExitFunction = null)
		{
			UniqueId = uid;
			isRareObject = isRareFixture;
			IsRareFixture = isRareFixture;
			_onPlayerCollisionEnterFunction = onPlayerCollisionEnterFunction;
			_onPlayerCollisionExitFunction = onPlayerCollisionExitFunction;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.RegisterTarget(this);
			global::UnityEngine.Transform transform = base.transform;
			float num = UnityEngine.Random.Range(0f, 360f);
			transform.rotation = global::UnityEngine.Quaternion.Euler(0f, num, 0f);
			_renderers.AddRange(GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true));
		}

		private protected void SetupScaleRandom()
		{
			float num = UnityEngine.Random.Range(global::Sekai.ClientConfig.Mysekai.HarvestObjectScaleMin, global::Sekai.ClientConfig.Mysekai.HarvestObjectScaneMax);
			global::UnityEngine.Transform transform = base.transform;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float x = global::UnityEngine.Vector3.one.x;
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = num * x,
				y = num * y,
				z = num * z
			};
			_navMeshObstacle = GetComponentInChildren<global::UnityEngine.AI.NavMeshObstacle>();
			if ((bool)_navMeshObstacle)
			{
				float num2 = _navMeshObstacle.radius;
				_navMeshObstacle.radius = num * num2;
			}
			radius = num * radius;
		}

		public void SetPosition(global::UnityEngine.Vector3 position)
		{
			transform.position = position;
		}

		public void SetRotation(global::UnityEngine.Quaternion rotation)
		{
			transform.rotation = rotation;
		}

		public void OnPlayerCollisionEnter()
		{
			_onPlayerCollisionEnterFunction?.Invoke(this);
		}

		public void OnPlayerCollisionExit()
		{
			_onPlayerCollisionExitFunction?.Invoke(this);
		}

		public void DamageAnimation()
		{
			transform.DOPunchPosition(new global::UnityEngine.Vector3
			{
				x = 0.01f
			}, 0.7f, 6);
		}

		public abstract global::Cysharp.Threading.Tasks.UniTask OnPlayerActionStart(float animationSpeed);

		public void RemoveCollisionObject()
		{
			_onPlayerCollisionEnterFunction = null;
			_onPlayerCollisionExitFunction = null;
			radius = 0f;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.AddRemoveTarget(this);
		}

		public abstract global::Cysharp.Threading.Tasks.UniTask ChangeAfterObject();

		public abstract void ForceChangeAfterObject();

		public virtual void Dispose()
		{
		}

		public virtual void SetRendererActive(bool active)
		{
			if (_renderers.IsNullOrEmpty())
			{
				return;
			}
			foreach (global::UnityEngine.Renderer renderer in _renderers)
			{
				if (!(renderer == null))
				{
					renderer.enabled = active;
				}
			}
		}

		private void OnDestroy()
		{
		}
	}
}
