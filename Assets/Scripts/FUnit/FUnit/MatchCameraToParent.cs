using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Camera))]
	public class MatchCameraToParent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera parentCamera;

		private global::UnityEngine.Camera targetCamera;

		private bool hasCameras;

		public global::UnityEngine.Camera ParentCamera
		{
			get
			{
				return parentCamera;
			}
			set
			{
				parentCamera = value;
				hasCameras = parentCamera != null && targetCamera != null;
			}
		}

		public static void MatchCameras(global::UnityEngine.Camera sourceCamera, global::UnityEngine.Camera targetCamera)
		{
			targetCamera.orthographic = sourceCamera.orthographic;
			targetCamera.orthographicSize = sourceCamera.orthographicSize;
			targetCamera.fieldOfView = sourceCamera.fieldOfView;
			targetCamera.nearClipPlane = sourceCamera.nearClipPlane;
			targetCamera.farClipPlane = sourceCamera.farClipPlane;
			targetCamera.usePhysicalProperties = sourceCamera.usePhysicalProperties;
			targetCamera.sensorSize = sourceCamera.sensorSize;
			targetCamera.gateFit = sourceCamera.gateFit;
			global::UnityEngine.Transform transform = sourceCamera.transform;
			global::UnityEngine.Transform transform2 = targetCamera.transform;
			transform2.parent = transform;
			if ((bool)transform)
			{
				transform2.SetLocalPositionAndRotation(global::UnityEngine.Vector3.zero, global::UnityEngine.Quaternion.identity);
			}
			else
			{
				transform.GetPositionAndRotation(out var position, out var rotation);
				transform2.SetPositionAndRotation(position, rotation);
			}
			targetCamera.projectionMatrix = sourceCamera.projectionMatrix;
		}

		private void Start()
		{
			targetCamera = GetComponent<global::UnityEngine.Camera>();
			if (parentCamera == null && base.transform.parent != null)
			{
				parentCamera = base.transform.parent.GetComponentInParent<global::UnityEngine.Camera>();
			}
			hasCameras = parentCamera != null && targetCamera != null;
			global::UnityEngine.Transform transform = base.transform;
			transform.localScale = global::UnityEngine.Vector3.one;
			transform.SetLocalPositionAndRotation(global::UnityEngine.Vector3.zero, global::UnityEngine.Quaternion.identity);
		}

		private void OnPreCull()
		{
			if (hasCameras)
			{
				MatchCameras(parentCamera, targetCamera);
			}
		}
	}
}
