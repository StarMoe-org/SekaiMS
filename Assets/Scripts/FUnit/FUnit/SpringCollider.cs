using System;
using UnityEngine;

namespace FUnit
{
	public abstract class SpringCollider : global::UnityEngine.MonoBehaviour, ISpringCollider
	{
		[global::UnityEngine.TooltipAttribute("他のキャラの揺れものと干渉するか")]
		public bool collideWithOtherCharacters;

		[global::System.NonSerializedAttribute]
		public bool cachedIsEnabled;

		protected global::UnityEngine.Transform myTransform;

		public SpringManager Manager { get; set; }

		public abstract SpringBone.CollisionStatus CheckForCollisionAndReact(global::UnityEngine.Vector3 headPosition, float length, ref global::UnityEngine.Vector3 tailPosition, float tailRadius, ref global::UnityEngine.Vector3 hitNormal);

		public virtual void CachePerFrameData()
		{
			cachedIsEnabled = enabled;
		}

		protected virtual void Start()
		{
			myTransform = transform;
			if (SpringBoneSceneColliders.TryGetInstance(out var outInstance))
			{
				outInstance.RegisterCollider(this);
			}
		}

		protected virtual void OnDestroy()
		{
			if (SpringBoneSceneColliders.TryGetInstance(out var outInstance))
			{
				outInstance.UnregisterCollider(this);
			}
		}
	}
}
