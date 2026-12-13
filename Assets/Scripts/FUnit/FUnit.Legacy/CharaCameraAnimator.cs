using System;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit.Legacy
{
	public class CharaCameraAnimator : global::UnityEngine.MonoBehaviour
	{
		public bool enableAnimation;

		public float positionScale = 1f;

		public global::UnityEngine.Camera targetCamera;

		[global::UnityEngine.HeaderAttribute("Child Camera Object")]
		public bool useChildCamera;

		public string childCameraName = "camera1";

		public string childCameraTargetName = "camera1_aim";

		private readonly FUnitAnimationTrack animationTrack = new FUnitAnimationTrack();

		private CharaCameraAnimation currentAnimation;

		private global::UnityEngine.Transform childCameraObject;

		private global::UnityEngine.Transform childCameraTarget;

		public bool IsCurrentAnimationValid
		{
			get
			{
				if (currentAnimation != null)
				{
					return currentAnimation.IsValid;
				}
				return false;
			}
		}

		public bool PlayAnimation(CharaCameraAnimation newAnimation)
		{
			bool flag = newAnimation == null;
			if (!flag)
			{
				if (!(newAnimation != currentAnimation))
				{
					return !flag;
				}
				currentAnimation = newAnimation;
				animationTrack.currentTime = 0f;
			}
			return !flag;
		}

		public bool PlaySynchedAnimation(CharaCameraAnimation newAnimation, global::FUnit.IAnimationSyncSource inSyncSource)
		{
			bool flag = PlayAnimation(newAnimation);
			if (flag)
			{
				animationTrack.SyncToAnimation(inSyncSource);
			}
			return flag;
		}

		public void StopAnimation()
		{
			currentAnimation = null;
		}

		public float GetCurrentAnimationFrameRate()
		{
			if (currentAnimation != null)
			{
				return currentAnimation.frameRate;
			}
			return 60f;
		}

		private bool AcquireCamera()
		{
			if (targetCamera == null)
			{
				targetCamera = global::UnityEngine.Camera.main;
			}
			if (useChildCamera)
			{
				if (childCameraObject == null)
				{
					childCameraObject = gameObject.FindChildByName(childCameraName);
				}
				if (childCameraTarget == null)
				{
					childCameraTarget = gameObject.FindChildByName(childCameraTargetName);
				}
				if (!(childCameraObject == null))
				{
					if (!(childCameraTarget == null))
					{
						return targetCamera != null;
					}
					useChildCamera = false;
				}
				else
				{
					useChildCamera = false;
				}
			}
			return targetCamera != null;
		}

		private void Start()
		{
			AcquireCamera();
		}

		private void Update()
		{
			if (enableAnimation && !(currentAnimation == null) && currentAnimation.IsValid && AcquireCamera())
			{
				animationTrack.Update(currentAnimation);
				FUnitAnimationTrack fUnitAnimationTrack = animationTrack;
				bool flag = useChildCamera;
				float currentTime = fUnitAnimationTrack.currentTime;
				if (flag && childCameraObject != null)
				{
					AlignCameraToChildObjects(targetCamera.transform, childCameraObject, childCameraTarget);
				}
				else
				{
					float rollAtTime = currentAnimation.GetRollAtTime(currentTime);
					global::UnityEngine.Quaternion rotationAtTime = currentAnimation.GetRotationAtTime(currentTime);
					global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(new global::UnityEngine.Vector3
					{
						z = rollAtTime * (-(float)3.141592653589793 / 180f)
					} * 57.29578f);
					global::UnityEngine.Transform transform = targetCamera.transform;
					CharaCameraAnimation charaCameraAnimation = currentAnimation;
					float num = positionScale;
					global::UnityEngine.Vector3 positionAtTime = charaCameraAnimation.GetPositionAtTime(currentTime);
					transform.SetPositionAndRotation(new global::UnityEngine.Vector3
					{
						x = num * positionAtTime.x,
						y = num * positionAtTime.y,
						z = num * positionAtTime.z
					}, new global::UnityEngine.Quaternion
					{
						x = rotationAtTime.y * quaternion.z + (rotationAtTime.w * quaternion.x + rotationAtTime.x * quaternion.w) - rotationAtTime.z * quaternion.y,
						y = rotationAtTime.z * quaternion.x + (rotationAtTime.w * quaternion.y + rotationAtTime.y * quaternion.w) - rotationAtTime.x * quaternion.z,
						z = rotationAtTime.x * quaternion.y + (rotationAtTime.w * quaternion.z + rotationAtTime.z * quaternion.w) - rotationAtTime.y * quaternion.x,
						w = rotationAtTime.w * quaternion.w - rotationAtTime.x * quaternion.x - rotationAtTime.y * quaternion.y - rotationAtTime.z * quaternion.z
					});
				}
				CharaCameraAnimation charaCameraAnimation2 = currentAnimation;
				targetCamera.fieldOfView = charaCameraAnimation2.GetFieldOfViewAtTime(currentTime);
			}
			static void AlignCameraToChildObjects(global::UnityEngine.Transform cameraTransform, global::UnityEngine.Transform childCameraObjectToAlign, global::UnityEngine.Transform childCameraTargetToAlign)
			{
				cameraTransform.rotation = childCameraObjectToAlign.rotation;
				global::UnityEngine.Vector3 forward = cameraTransform.forward;
				cameraTransform.forward = new global::UnityEngine.Vector3
				{
					x = -forward.x,
					y = -forward.y,
					z = -forward.z
				};
				cameraTransform.position = childCameraObjectToAlign.position;
				if (childCameraTargetToAlign != null)
				{
					cameraTransform.LookAt(childCameraTargetToAlign, childCameraObjectToAlign.up);
				}
			}
		}
	}
}
