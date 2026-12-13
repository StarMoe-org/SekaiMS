using System;
using System.Diagnostics;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteAlways]
	public class AutoLookAtTargetToggle : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.HeaderAttribute("トーグル")]
		public global::UnityEngine.Transform cameraToggle;

		public global::UnityEngine.Transform locatorToggle;

		[global::UnityEngine.HeaderAttribute("ターゲット")]
		public global::UnityEngine.Transform cameraTransform;

		public global::UnityEngine.Transform locator;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.HeaderAttribute("オーバーライド")]
		public float overrideValue;

		public global::UnityEngine.Vector2 overrideValueXY = global::UnityEngine.Vector2.one;

		public global::UnityEngine.Transform overrideTarget;

		public global::UnityEngine.Vector3 overrideTargetOffset;

		[global::UnityEngine.HeaderAttribute("コントローラー")]
		public LookAtController lookAtController;

		private bool canUpdate;

		public global::UnityEngine.Transform ActiveTarget { get; private set; }

		public bool AutoAssignComponents()
		{
			global::UnityEngine.GameObject gameObject = base.gameObject;
			global::UnityEngine.Transform transform = gameObject.FindChildByName("c_3_c_facelooktargetswitch");
			global::UnityEngine.Transform transform2 = gameObject.FindChildByName("c_3_c_facelooklocatorswitch");
			global::UnityEngine.Transform transform3 = gameObject.FindChildByName("c_3_facelooklocator");
			if (!(transform == null))
			{
				if (transform2 == null)
				{
					return false;
				}
				if (transform3 == null)
				{
					return false;
				}
				cameraToggle = transform;
				locatorToggle = transform2;
				if (cameraTransform == null)
				{
					global::UnityEngine.Camera main = global::UnityEngine.Camera.main;
					cameraTransform = ((main != null) ? main.transform : null);
				}
				locator = transform3;
				lookAtController = gameObject.GetComponent<LookAtController>();
				return true;
			}
			return false;
		}

		public (global::UnityEngine.Transform, global::UnityEngine.Vector3) ComputeCurrentTarget(global::UnityEngine.Transform oldTarget, global::UnityEngine.Vector3 oldTargetOffset)
		{
			float x;
			float y;
			float z;
			global::UnityEngine.Transform item;
			if (canUpdate)
			{
				global::UnityEngine.Vector3 localPosition = cameraToggle.localPosition;
				global::UnityEngine.Vector3 localPosition2 = locatorToggle.localPosition;
				ActiveTarget = ((!(global::System.Math.Abs(localPosition2.x) > global::System.Math.Abs(localPosition.x))) ? cameraTransform : locator);
				float num = overrideValue;
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
				if (num > ((!(global::System.Math.Abs(localPosition2.x) > global::System.Math.Abs(localPosition.x))) ? global::System.Math.Abs(localPosition.x) : global::System.Math.Abs(localPosition2.x)))
				{
					if (!(overrideTarget != null))
					{
						item = ActiveTarget;
					}
					else
					{
						ActiveTarget = overrideTarget;
						x = overrideTargetOffset.x;
						y = overrideTargetOffset.y;
						z = overrideTargetOffset.z;
						item = ActiveTarget;
					}
				}
				else
				{
					item = ActiveTarget;
				}
			}
			else
			{
				float x2 = oldTargetOffset.x;
				float y2 = oldTargetOffset.y;
				z = oldTargetOffset.z;
				y = y2;
				x = x2;
				item = oldTarget;
			}
			(global::UnityEngine.Transform, global::UnityEngine.Vector3) result = default;
			result = (item, new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			});
			return result;
		}

		private void InitializeEyeLookBlendFunction()
		{
			EyeLookAnimation eyeLookAnimation = GetEyeLookAnimationProvider();
			if (eyeLookAnimation == null)
			{
				return;
			}
			eyeLookAnimation.AutoLookAtBlendFunction = ((!(cameraToggle == null)) ? ((locatorToggle == null) ? 1 : 2) : 0) switch
			{
				0 => (global::System.Func<float>)(() => overrideValue), 
				1 => GetLookAtCameraBlend, 
				_ => GetDualLookAtBlend, 
			};
			eyeLookAnimation.AutoLookAtBlendFunctionXY = () =>
			{
				float num = overrideValue;
				global::UnityEngine.Vector2 vector = overrideValueXY;
				global::UnityEngine.Vector2 one = global::UnityEngine.Vector2.one;
				global::UnityEngine.Vector2 result = default;
				float x = one.x;
				float num2 = vector.x - one.x;
				float num7;
				if (!(num < 0f))
				{
					float num3 = 1f;
					float num4 = num;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = 0f;
				}
				result.x = x + num2 * num7;
				float y = one.y;
				float num8 = vector.y - one.y;
				float num13;
				if (!(num < 0f))
				{
					float num9 = 1f;
					float num10 = num;
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
				}
				else
				{
					num13 = 0f;
				}
				result.y = y + num8 * num13;
				return result;
			};
			float GetDualLookAtBlend()
			{
				global::UnityEngine.Vector3 localPosition = cameraToggle.localPosition;
				global::UnityEngine.Vector3 localPosition2 = locatorToggle.localPosition;
				float num = overrideValue;
				float num2 = ((!(global::System.Math.Abs(localPosition.x) > global::System.Math.Abs(localPosition2.x))) ? global::System.Math.Abs(localPosition2.x) : global::System.Math.Abs(localPosition.x)) * 100f;
				float num3 = 1f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				float resultLocal2;
				if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4)))))) > num)
				{
					float num7 = ((!(global::System.Math.Abs(localPosition.x) > global::System.Math.Abs(localPosition2.x))) ? global::System.Math.Abs(localPosition2.x) : global::System.Math.Abs(localPosition.x)) * 100f;
					float num8 = 1f;
					float num9 = num7;
					uint num10Local2 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					resultLocal2 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10Local2 | num11)) : (((num10Local2 & 0x7FFFFFFF) > 2139095040 && (num10Local2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10Local2 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10Local2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10Local2 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
				}
				else
				{
					resultLocal2 = num;
				}
				return resultLocal2;
			}
			EyeLookAnimation GetEyeLookAnimationProvider()
			{
				EyeLookNew eyeLookNew = ((!(lookAtController != null)) ? GetComponent<EyeLookNew>() : ((lookAtController.EyeLookController != null) ? lookAtController.EyeLookController : GetComponent<EyeLookNew>()));
				if (!(eyeLookNew != null))
				{
					return null;
				}
				return eyeLookNew.AnimationEyeLookProvider;
			}
			float GetLookAtCameraBlend()
			{
				global::UnityEngine.Vector3 localPosition = cameraToggle.localPosition;
				float num = overrideValue;
				float num2 = global::System.Math.Abs(localPosition.x) * 100f;
				float num3 = 1f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				float resultLocal3;
				if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4)))))) > num)
				{
					float num7 = global::System.Math.Abs(localPosition.x) * 100f;
					float num8 = 1f;
					float num9 = num7;
					uint num10Local3 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					resultLocal3 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10Local3 | num11)) : (((num10Local3 & 0x7FFFFFFF) > 2139095040 && (num10Local3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10Local3 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10Local3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10Local3 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
				}
				else
				{
					resultLocal3 = num;
				}
				return resultLocal3;
			}
		}

		private void Start()
		{
			if (lookAtController == null)
			{
				bool flag = TryGetComponent<LookAtController>(out lookAtController);
			}
			lookAtController.AutoTargetToggle = this;
			if (lookAtController.EyeLookController != null)
			{
				if (lookAtController.EyeLookController.AnimationEyeLookProvider == null)
				{
					Invoke("InitializeEyeLookBlendFunction", 1f / 60f);
				}
				else
				{
					InitializeEyeLookBlendFunction();
				}
			}
			else
			{
				Invoke("InitializeEyeLookBlendFunction", 1f / 60f);
			}
			if (cameraTransform == null)
			{
				global::UnityEngine.Camera main = global::UnityEngine.Camera.main;
				cameraTransform = ((main != null) ? main.transform : null);
			}
			OnValidate();
		}

		private void OnValidate()
		{
			bool flag = cameraToggle != null;
			bool flag3;
			AutoLookAtTargetToggle autoLookAtTargetToggle;
			if (flag)
			{
				bool flag2 = locatorToggle != null;
				if (flag2)
				{
					if (locator != null)
					{
						if (lookAtController != null)
						{
							flag3 = cameraTransform != null;
							autoLookAtTargetToggle = ((!flag2) ? null : this);
						}
						else
						{
							AutoLookAtTargetToggle obj = ((!flag2) ? null : this);
							flag3 = false;
							autoLookAtTargetToggle = obj;
						}
					}
					else
					{
						AutoLookAtTargetToggle obj2 = ((!flag) ? null : this);
						flag3 = false;
						autoLookAtTargetToggle = obj2;
					}
				}
				else
				{
					autoLookAtTargetToggle = this;
					flag3 = false;
				}
			}
			else
			{
				autoLookAtTargetToggle = this;
				flag3 = false;
			}
			autoLookAtTargetToggle.canUpdate = flag3;
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		private void Reset()
		{
			AutoAssignComponents();
		}
	}
}
