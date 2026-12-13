using UnityEngine;

namespace FUnit
{
	public class DrawTransform : global::UnityEngine.MonoBehaviour
	{
		public float drawScale = 0.03f;

		public bool drawReverse;

		private void OnDrawGizmos()
		{
			global::UnityEngine.Transform transform = base.transform;
			GizmoUtil.DrawTransform(transform, drawScale);
			if (drawReverse)
			{
				global::UnityEngine.Vector3 position = transform.position;
				global::UnityEngine.Vector3 right = transform.right;
				global::UnityEngine.Vector3 up = transform.up;
				global::UnityEngine.Vector3 forward = transform.forward;
				GizmoUtil.DrawTransform(drawScale: drawScale, origin: position, right: new global::UnityEngine.Vector3
				{
					x = -right.x,
					y = -right.y,
					z = -right.z
				}, up: new global::UnityEngine.Vector3
				{
					x = -up.x,
					y = -up.y,
					z = -up.z
				}, forward: new global::UnityEngine.Vector3
				{
					x = -forward.x,
					y = -forward.y,
					z = -forward.z
				}, headRatio: 0.05f, opacity: 0.25f);
			}
		}
	}
}
