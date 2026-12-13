using UnityEngine;

namespace FUnit
{
	public class HeelLifter : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private float offset = 0.05f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform hipBone;

		public bool IsActivated { get; set; }

		public float Offset
		{
			get
			{
				return offset;
			}
			set
			{
				offset = value;
			}
		}

		public global::UnityEngine.Transform HipBone
		{
			get
			{
				return hipBone;
			}
			set
			{
				hipBone = value;
			}
		}

		public static global::UnityEngine.GameObject BuildOffsetParent(global::UnityEngine.GameObject targetObject, float offset)
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject(targetObject.name + " Offset");
			gameObject.transform.parent = targetObject.transform.parent;
			targetObject.transform.parent = gameObject.transform;
			gameObject.transform.localPosition = new global::UnityEngine.Vector3
			{
				y = offset
			};
			return gameObject;
		}

		public global::UnityEngine.GameObject BuildOffsetParent(global::UnityEngine.GameObject targetObject)
		{
			return BuildOffsetParent(targetObject, offset);
		}

		private void LateUpdate()
		{
			if (IsActivated)
			{
				global::UnityEngine.Transform transform = hipBone;
				float y = offset;
				global::UnityEngine.Vector3 vector = transform.InverseTransformVector(new global::UnityEngine.Vector3
				{
					y = y
				});
				global::UnityEngine.Vector3 localPosition = hipBone.localPosition;
				hipBone.localPosition = new global::UnityEngine.Vector3
				{
					x = vector.x + localPosition.x,
					y = vector.y + localPosition.y,
					z = vector.z + localPosition.z
				};
			}
		}
	}
}
