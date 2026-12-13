using System;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit
{
	public class InstantiateChild : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.GameObject sourceObject;

		public string parentName;

		public global::UnityEngine.Vector3 offset;

		public global::UnityEngine.Vector3 rotation;

		private int lastChildCount;

		public void Instantiate()
		{
			if (sourceObject == null || string.IsNullOrEmpty(parentName))
			{
				return;
			}
			global::UnityEngine.Transform transform = base.gameObject.FindChildByName(parentName);
			if (!(transform == null))
			{
				global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(sourceObject);
				if (!(gameObject == null))
				{
					global::UnityEngine.Transform transform2 = gameObject.transform;
					global::UnityEngine.Vector3 position = (transform2.parent = transform.transform).position;
					float x = offset.x;
					float y = offset.y;
					float z = offset.z;
					float x2 = rotation.x;
					float y2 = rotation.y;
					float z2 = rotation.z;
					transform2.SetPositionAndRotation(rotation: global::UnityEngine.Quaternion.Euler(x2, y2, z2), position: new global::UnityEngine.Vector3
					{
						x = position.x + x,
						y = position.y + y,
						z = position.z + z
					});
				}
			}
		}

		private void Start()
		{
			lastChildCount = 0;
		}

		private void Update()
		{
			if (lastChildCount != transform.childCount)
			{
				if (transform.childCount < 1)
				{
					lastChildCount = transform.childCount;
					return;
				}
				Instantiate();
			}
			lastChildCount = transform.childCount;
		}

		public InstantiateChild()
		{
			offset.z = 0f;
			rotation.x = 0f;
			rotation.y = 0f;
			rotation.z = 0f;
			offset.x = 0f;
			offset.y = 1f;
		}
	}
}
