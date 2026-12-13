using System;
using System.Collections.Generic;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteAlways]
	public class LookAtController : global::UnityEngine.MonoBehaviour
	{
		private enum LookState
		{
			Idle,
			Targeting
		}

		[global::UnityEngine.HeaderAttribute("Look Target")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float targettingWeight = 1f;

		public global::UnityEngine.Vector3 lookTargetPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform lookTarget;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 lookTargetOffset;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("Pivots")]
		private global::UnityEngine.Transform lookPivot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform neckPivot;

		[global::UnityEngine.HeaderAttribute("Properties")]
		public float startTargettingDelay = 0.5f;

		public float stopTargettingDelay = 0.5f;

		public float startThreshold = 0.3f;

		public float stopThreshold = 1f;

		public float maxSpeed = 3f;

		public float acceleration = 6f;

		public float damping = -1f;

		public float targetLostBehindThreshold = -0.5f;

		private LookState lookState;

		private IKHeadLook headLookController;

		private bool hasHeadLookController;

		private EyeLookNew eyeLookController;

		private bool hasEyeLookController;

		private AutoLookAtTargetToggle autoLookAtTargetToggle;

		private bool hasAutoLookAtTargetToggle;

		private global::UnityEngine.Vector3 currentVelocity;

		private global::UnityEngine.Vector3 currentLookPosition;

		private bool isAccelerating;

		private float timeRemaining;

		private bool hasLookTarget;

		private bool hasNeckPivot;

		private bool isTargetLost;

		private global::UnityEngine.Vector3 lastKnownTargetPosition;

		public EyeLookNew EyeLookController => eyeLookController;

		public AutoLookAtTargetToggle AutoTargetToggle
		{
			get
			{
				return autoLookAtTargetToggle;
			}
			set
			{
				autoLookAtTargetToggle = value;
				hasAutoLookAtTargetToggle = autoLookAtTargetToggle != null;
			}
		}

		public global::UnityEngine.Transform LookPivot => lookPivot;

		public global::UnityEngine.Transform NeckPivot
		{
			get
			{
				return neckPivot;
			}
			set
			{
				neckPivot = value;
				hasNeckPivot = neckPivot != null;
			}
		}

		public void Initialize()
		{
			bool flag = neckPivot != null;
			global::UnityEngine.Transform transform = lookTarget;
			hasNeckPivot = flag;
			bool flag2 = transform != null;
			global::UnityEngine.Transform transform2 = lookPivot;
			hasLookTarget = flag2;
			lookState = LookState.Idle;
			if (transform2 == null)
			{
				lookPivot = base.transform;
			}
			headLookController = GetComponent<IKHeadLook>();
			if (hasHeadLookController = headLookController != null)
			{
				headLookController.lookTargetPosition = currentLookPosition;
				headLookController.ikActive = true;
			}
			eyeLookController = GetComponent<EyeLookNew>();
			if (hasEyeLookController = eyeLookController != null)
			{
				eyeLookController.selfEyePivot = lookPivot;
				eyeLookController.lookAtTargetPosition = currentLookPosition;
				eyeLookController.updateAutomatically = false;
			}
			global::UnityEngine.Transform transform3 = lookPivot;
			currentVelocity = global::UnityEngine.Vector3.zero;
			global::UnityEngine.Vector3 position = transform3.position;
			global::UnityEngine.Vector3 forward = lookPivot.forward;
			currentLookPosition = new global::UnityEngine.Vector3
			{
				x = position.x + forward.x * 2.5f,
				y = position.y + forward.y * 2.5f,
				z = position.z + forward.z * 2.5f
			};
			float num = startTargettingDelay;
			global::UnityEngine.Vector3 vector = currentLookPosition;
			isAccelerating = false;
			timeRemaining = num;
			lastKnownTargetPosition = vector;
			isTargetLost = false;
			if (lookTarget == null)
			{
				global::UnityEngine.Camera camera = FindMainCamera();
				if (camera != null)
				{
					LookAt(camera.transform, global::UnityEngine.Vector3.zero, 0f);
				}
			}
			LookAtControllerJobManager.Instance?.RegisterLookAtController(this);
			static global::UnityEngine.Camera FindMainCamera()
			{
				global::UnityEngine.Camera camera2 = global::UnityEngine.Camera.main;
				if (!(camera2 != null))
				{
					camera2 = ((global::UnityEngine.Camera.allCamerasCount < 1) ? null : global::UnityEngine.Camera.allCameras[0]);
				}
				return camera2;
			}
		}

		public void ReportNewPositions(global::UnityEngine.Vector3 headLookPosition, global::UnityEngine.Vector3 eyeLookPosition)
		{
			if (hasHeadLookController)
			{
				headLookController.lookTargetPosition = headLookPosition;
			}
			if (hasEyeLookController)
			{
				eyeLookController.lookAtTargetPosition = eyeLookPosition;
			}
		}

		public void ClearLookTarget()
		{
			lookTarget = null;
			hasLookTarget = false;
			targettingWeight = 0f;
		}

		public void LookAt(global::UnityEngine.Vector3 targetPosition)
		{
			LookAt(targetPosition, targettingWeight);
		}

		public void LookAt(global::UnityEngine.Vector3 targetPosition, float weight)
		{
			lookTarget = null;
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			hasLookTarget = false;
			lookTargetPosition.y = targetPosition.y;
			lookTargetPosition.z = targetPosition.z;
			lookTargetOffset = zero;
			targettingWeight = weight;
			lookTargetPosition.x = targetPosition.x;
		}

		public void LookAt(global::UnityEngine.Transform targetTransform, global::UnityEngine.Vector3 targetOffset)
		{
			LookAt(targetTransform, targetOffset, targettingWeight);
		}

		public void LookAt(global::UnityEngine.Transform targetTransform, global::UnityEngine.Vector3 targetOffset, float weight)
		{
			lookTarget = targetTransform;
			lookTargetOffset = targetOffset;
			hasLookTarget = lookTarget != null;
			targettingWeight = weight;
		}

		[global::UnityEngine.ContextMenu("Create Look Pivot")]
		public bool CreateLookPivot()
		{
			global::UnityEngine.Transform transform = global::FUnit.GameObjectExtensions.GameObjectUtil.FindBoneByAnySubstring(gameObject, new string[1] { "head" });
			bool flag = transform == null;
			if (!flag)
			{
				global::UnityEngine.Transform transform2 = new global::UnityEngine.GameObject("Look Pivot").transform;
				transform2.parent = transform;
				transform2.localRotation = global::UnityEngine.Quaternion.identity;
				transform2.localScale = global::UnityEngine.Vector3.one;
				transform2.localPosition = global::UnityEngine.Vector3.zero;
				global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = GetEyePositions(gameObject);
				int count = list.Count;
				float z;
				float y2;
				float x2;
				if (count == 1)
				{
					global::UnityEngine.Vector3 vector = list[0];
					float x = vector.x;
					float y = vector.y;
					z = vector.z;
					y2 = y;
					x2 = x;
				}
				else
				{
					if (count < 2)
					{
						lookPivot = transform2;
						goto IL_02d5;
					}
					global::System.Collections.Generic.List<global::UnityEngine.Vector3>.Enumerator enumerator = list.GetEnumerator();
					float num = 0f;
					float num2 = 0f;
					float num3 = 0f;
					while (true)
					{
						bool flag2;
						try
						{
							flag2 = enumerator.MoveNext();
						}
						catch (global::System.Exception ex)
						{
							enumerator.Dispose();
							if (ex == null)
							{
								break;
							}
							throw;
						}
						if (flag2)
						{
							float num4 = num + enumerator.Current.x;
							float num5 = num2 + enumerator.Current.y;
							num3 += enumerator.Current.z;
							num2 = num5;
							num = num4;
							continue;
						}
						enumerator.Dispose();
						break;
					}
					x2 = num / (float)count;
					y2 = num2 / (float)count;
					z = num3 / (float)count;
				}
				transform2.position = new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2,
					z = z
				};
				lookPivot = transform2;
			}
			IL_02d5:
			return !flag;
			static global::System.Collections.Generic.List<global::UnityEngine.Vector3> GetEyePositions(global::UnityEngine.GameObject gameObject)
			{
				global::UnityEngine.Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
				if (componentsInChildren == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Collections.Generic.List<global::UnityEngine.Vector3> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(componentsInChildren.Length);
				if (componentsInChildren.Length >= 1)
				{
					long num6 = 0L;
					int num7 = 0;
					while (true)
					{
						global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num6];
						string text = renderer.name;
						if (text.Contains("eye", global::System.StringComparison.OrdinalIgnoreCase) || text.Contains("pup", global::System.StringComparison.OrdinalIgnoreCase))
						{
							list2.Add(renderer.bounds.center);
						}
						if (num7 + 1 >= componentsInChildren.Length)
						{
							break;
						}
						num6++;
						num7++;
					}
					return list2;
				}
				return list2;
			}
		}

		public global::UnityEngine.Vector3 ComputeLookAtTargetPosition()
		{
			if (hasAutoLookAtTargetToggle)
			{
				(global::UnityEngine.Transform, global::UnityEngine.Vector3) tuple = autoLookAtTargetToggle.ComputeCurrentTarget(lookTarget, lookTargetOffset);
				LookAt(tuple.Item1, tuple.Item2, targettingWeight);
			}
			float z2;
			float y2;
			float x2;
			if (hasLookTarget)
			{
				global::UnityEngine.Vector3 position = lookTarget.position;
				float x = lookTargetOffset.x;
				float y = lookTargetOffset.y;
				float z = lookTargetOffset.z;
				lookTargetPosition = new global::UnityEngine.Vector3
				{
					x = position.x + x,
					y = position.y + y,
					z = position.z + z
				};
				float num = position.x + x;
				float num2 = position.y + y;
				z2 = position.z + z;
				y2 = num2;
				x2 = num;
			}
			else
			{
				x2 = lookTargetPosition.x;
				y2 = lookTargetPosition.y;
				z2 = lookTargetPosition.z;
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			};
		}

		private void OnValidate()
		{
			bool flag = neckPivot != null;
			global::UnityEngine.Transform transform = lookTarget;
			hasNeckPivot = flag;
			bool flag2 = transform != null;
			IKHeadLook iKHeadLook = headLookController;
			hasLookTarget = flag2;
			bool flag3 = iKHeadLook != null;
			EyeLookNew eyeLookNew = eyeLookController;
			hasHeadLookController = flag3;
			bool flag4 = eyeLookNew != null;
			AutoLookAtTargetToggle autoLookAtTargetToggle = this.autoLookAtTargetToggle;
			hasEyeLookController = flag4;
			hasAutoLookAtTargetToggle = autoLookAtTargetToggle != null;
			LookAtControllerJobManager.Instance?.RereadControllerData();
		}

		private void OnDestroy()
		{
			LookAtControllerJobManager.Instance?.UnregisterLookAtController(this);
		}

		private void Start()
		{
			Initialize();
		}
	}
}
