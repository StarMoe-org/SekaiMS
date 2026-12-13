using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit
{
	public class BlobShadow : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.GameObject rootObject;

		public string pivotName = "Character1_Hip";

		private global::UnityEngine.Transform pivotTransform;

		private int lastRootChildCount;

		private global::UnityEngine.Projector projector;

		private global::UnityEngine.Vector3 offset;

		private float originalHeight;

		private void AcquirePivot()
		{
			pivotTransform = null;
			if (rootObject != null)
			{
				global::UnityEngine.Transform transform = rootObject.FindChildByName(pivotName);
				if (transform != null)
				{
					pivotTransform = transform.transform;
					global::UnityEngine.Vector3 position = base.transform.position;
					global::UnityEngine.Vector3 position2 = pivotTransform.position;
					offset = new global::UnityEngine.Vector3
					{
						y = position.y - position2.y
					};
					originalHeight = position.y;
				}
			}
			projector.enabled = pivotTransform != null;
		}

		private void Awake()
		{
			lastRootChildCount = 0;
			projector = GetComponent<global::UnityEngine.Projector>();
			projector.enabled = false;
		}

		private void LateUpdate()
		{
			if (!(pivotTransform == null))
			{
				global::UnityEngine.Vector3 position = pivotTransform.position;
				float x = offset.x;
				float z = offset.z;
				global::UnityEngine.Transform transform = base.transform;
				float y = originalHeight;
				transform.position = new global::UnityEngine.Vector3
				{
					x = position.x + x,
					y = y,
					z = position.z + z
				};
			}
		}

		private void Update()
		{
			if (!(rootObject == null))
			{
				global::UnityEngine.GameObject gameObject = rootObject;
				if (lastRootChildCount != gameObject.transform.childCount)
				{
					lastRootChildCount = rootObject.transform.childCount;
					AcquirePivot();
				}
			}
		}
	}
}
