using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.DrivenKeyControllerExtensions
{
	public static class DrivenKeyUtilities
	{
		public static bool IsValid(this global::FUnit.DrivenKey key)
		{
			if (key.driver != null)
			{
				if (key.driverAttribute == global::FUnit.DrivenKey.DrivenAttribute.None)
				{
					return false;
				}
				if (!(key.driven != null))
				{
					return false;
				}
				return key.drivenAttribute != global::FUnit.DrivenKey.DrivenAttribute.None;
			}
			return false;
		}

		public static global::FUnit.DrivenKey SetDrivenKey(this global::FUnit.DrivenKeyController controller, global::UnityEngine.Transform driver, global::FUnit.DrivenKey.DrivenAttribute driverAttribute, global::UnityEngine.Transform driven, global::FUnit.DrivenKey.DrivenAttribute drivenAttribute)
		{
			global::FUnit.DrivenKey drivenKey = controller.FindDrivenKey(driver, driverAttribute, driven, drivenAttribute);
			if (drivenKey == null)
			{
				drivenKey = AddNewKey(controller, driver, driverAttribute, driven, drivenAttribute);
			}
			float attributeValue = driver.GetAttributeValue(driverAttribute);
			float attributeValue2 = driven.GetAttributeValue(drivenAttribute);
			global::UnityEngine.Keyframe[] array = new global::UnityEngine.Keyframe[1];
			global::UnityEngine.Keyframe keyframe = default;
			array[0] = new global::UnityEngine.Keyframe(attributeValue, attributeValue2);
			global::System.Collections.Generic.List<global::UnityEngine.Keyframe> list = new global::System.Collections.Generic.List<global::UnityEngine.Keyframe>(array);
			global::UnityEngine.Keyframe[] array2 = drivenKey.animationCurve?.keys;
			drivenKey.animationCurve = new global::UnityEngine.AnimationCurve();
			if (array2 != null)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Keyframe> list2 = InsertOldKeys(list, array2);
				list.Sort((global::UnityEngine.Keyframe a, global::UnityEngine.Keyframe b) => ((global::UnityEngine.Keyframe)a).time.CompareTo(((global::UnityEngine.Keyframe)b).time));
			}
			drivenKey.animationCurve.keys = list.ToArray();
			drivenKey.Initialize();
			return drivenKey;
			static global::FUnit.DrivenKey AddNewKey(global::FUnit.DrivenKeyController drivenKeyController, global::UnityEngine.Transform driver2, global::FUnit.DrivenKey.DrivenAttribute driverAttribute2, global::UnityEngine.Transform driven2, global::FUnit.DrivenKey.DrivenAttribute drivenAttribute2)
			{
				global::FUnit.DrivenKey drivenKey2 = new global::FUnit.DrivenKey
				{
					driver = driver2,
					driverAttribute = driverAttribute2,
					driven = driven2,
					drivenAttribute = drivenAttribute2,
					animationCurve = new global::UnityEngine.AnimationCurve()
				};
				global::FUnit.DrivenKey[] drivenKeys = drivenKeyController.drivenKeys;
				drivenKeyController.drivenKeys = ((drivenKeys == null) ? new global::System.Collections.Generic.List<global::FUnit.DrivenKey>(1) { drivenKey2 } : new global::System.Collections.Generic.List<global::FUnit.DrivenKey>(drivenKeys) { drivenKey2 }).ToArray();
				return drivenKey2;
			}
			static global::System.Collections.Generic.List<global::UnityEngine.Keyframe> InsertOldKeys(global::System.Collections.Generic.List<global::UnityEngine.Keyframe> allKeys, global::System.Collections.Generic.IList<global::UnityEngine.Keyframe> oldKeys)
			{
				foreach (global::UnityEngine.Keyframe oldKey in oldKeys)
				{
					if (!ListContainsKeyAtTime(allKeys, oldKey.time))
					{
						allKeys.Add(oldKey);
					}
				}
				return allKeys;
			}
			static bool ListContainsKeyAtTime(global::System.Collections.Generic.List<global::UnityEngine.Keyframe> allKeys, float time)
			{
				bool flag;
				int num;
				using (global::System.Collections.Generic.List<global::UnityEngine.Keyframe>.Enumerator enumerator = allKeys.GetEnumerator())
				{
					while (true)
					{
						flag = enumerator.MoveNext();
						if (!flag)
						{
							num = 5;
							break;
						}
						if (global::System.Math.Abs(enumerator.Current.time - time) < 0.0001f)
						{
							num = 4;
							break;
						}
					}
				}
				return flag && num == 4;
			}
		}

		public static global::FUnit.DrivenKey FindDrivenKey(this global::FUnit.DrivenKeyController controller, global::UnityEngine.Transform driver, global::FUnit.DrivenKey.DrivenAttribute driverAttribute, global::UnityEngine.Transform driven, global::FUnit.DrivenKey.DrivenAttribute drivenAttribute)
		{
			global::FUnit.DrivenKey[] drivenKeys = controller.drivenKeys;
			global::FUnit.DrivenKey drivenKey;
			if (drivenKeys != null)
			{
				if (drivenKeys.Length < 1)
				{
					drivenKey = null;
				}
				else
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						drivenKey = drivenKeys[(nint)num];
						if (drivenKey.IsMatch(driver, driverAttribute, driven, drivenAttribute))
						{
							break;
						}
						if (num2 + 1 < drivenKeys.Length)
						{
							num++;
							num2++;
							continue;
						}
						drivenKey = null;
						break;
					}
				}
			}
			else
			{
				drivenKey = null;
			}
			return drivenKey;
		}

		public static bool RemoveDrivenKey(this global::FUnit.DrivenKeyController controller, global::UnityEngine.Transform driver, global::FUnit.DrivenKey.DrivenAttribute driverAttribute, global::UnityEngine.Transform driven, global::FUnit.DrivenKey.DrivenAttribute drivenAttribute)
		{
			global::FUnit.DrivenKey drivenKey = controller.FindDrivenKey(driver, driverAttribute, driven, drivenAttribute);
			if (drivenKey != null)
			{
				global::FUnit.DrivenKey[] drivenKeys = controller.drivenKeys;
				global::System.Collections.Generic.List<global::FUnit.DrivenKey> list = new global::System.Collections.Generic.List<global::FUnit.DrivenKey>(drivenKeys.Length);
				if (drivenKeys.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::FUnit.DrivenKey drivenKey2 = drivenKeys[(nint)num];
						if (!drivenKey2.IsMatch(drivenKey))
						{
							list.Add(drivenKey2);
						}
						if (num2 + 1 >= drivenKeys.Length)
						{
							break;
						}
						num++;
						num2++;
					}
					controller.drivenKeys = list.ToArray();
				}
				else
				{
					controller.drivenKeys = list.ToArray();
				}
			}
			return drivenKey != null;
		}

		public static float GetAttributeValue(this global::UnityEngine.Transform transform, global::FUnit.DrivenKey.DrivenAttribute attribute)
		{
			if (transform == null)
			{
				return 0f;
			}
			if ((uint)(attribute + -1) > 8u)
			{
				return 0f;
			}
			float degrees;
			switch (attribute + -1)
			{
			case global::FUnit.DrivenKey.DrivenAttribute.ScaleY:
				return transform.localScale.z;
			case global::FUnit.DrivenKey.DrivenAttribute.ScaleX:
				return transform.localScale.y;
			case global::FUnit.DrivenKey.DrivenAttribute.RotateZ:
				return transform.localScale.x;
			case global::FUnit.DrivenKey.DrivenAttribute.RotateY:
				degrees = transform.localEulerAngles.z;
				goto IL_0191;
			case global::FUnit.DrivenKey.DrivenAttribute.RotateX:
				degrees = transform.localEulerAngles.y;
				goto IL_0191;
			case global::FUnit.DrivenKey.DrivenAttribute.TranslateZ:
				degrees = transform.localEulerAngles.x;
				goto IL_0191;
			case global::FUnit.DrivenKey.DrivenAttribute.TranslateY:
				return transform.localPosition.z;
			case global::FUnit.DrivenKey.DrivenAttribute.TranslateX:
				return transform.localPosition.y;
			default:
				{
					return transform.localPosition.x;
				}
				IL_0191:
				return global::FUnit.DrivenKey.ClampDegrees(degrees);
			}
		}

		public static void SetAttributeValue(this global::UnityEngine.Transform transform, global::FUnit.DrivenKey.DrivenAttribute attribute, float value)
		{
			if ((uint)(attribute + -1) <= 8u)
			{
				float z3;
				float y8;
				float x7;
				float z2;
				float y5;
				float x4;
				float z;
				float y2;
				float x;
				switch (attribute + -1)
				{
				case global::FUnit.DrivenKey.DrivenAttribute.ScaleY:
				{
					global::UnityEngine.Vector3 localScale3 = transform.localScale;
					float x9 = localScale3.x;
					float y9 = localScale3.y;
					z3 = value;
					y8 = y9;
					x7 = x9;
					goto IL_0138;
				}
				case global::FUnit.DrivenKey.DrivenAttribute.ScaleX:
				{
					global::UnityEngine.Vector3 localScale2 = transform.localScale;
					float x8 = localScale2.x;
					z3 = localScale2.z;
					y8 = value;
					x7 = x8;
					goto IL_0138;
				}
				case global::FUnit.DrivenKey.DrivenAttribute.RotateZ:
				{
					global::UnityEngine.Vector3 localScale = transform.localScale;
					float y7 = localScale.y;
					z3 = localScale.z;
					y8 = y7;
					x7 = value;
					goto IL_0138;
				}
				case global::FUnit.DrivenKey.DrivenAttribute.RotateY:
				{
					global::UnityEngine.Vector3 localEulerAngles3 = transform.localEulerAngles;
					float x6 = localEulerAngles3.x;
					float y6 = localEulerAngles3.y;
					z2 = value;
					y5 = y6;
					x4 = x6;
					goto IL_0217;
				}
				case global::FUnit.DrivenKey.DrivenAttribute.RotateX:
				{
					global::UnityEngine.Vector3 localEulerAngles2 = transform.localEulerAngles;
					float x5 = localEulerAngles2.x;
					z2 = localEulerAngles2.z;
					y5 = value;
					x4 = x5;
					goto IL_0217;
				}
				case global::FUnit.DrivenKey.DrivenAttribute.TranslateZ:
				{
					global::UnityEngine.Vector3 localEulerAngles = transform.localEulerAngles;
					float y4 = localEulerAngles.y;
					z2 = localEulerAngles.z;
					y5 = y4;
					x4 = value;
					goto IL_0217;
				}
				case global::FUnit.DrivenKey.DrivenAttribute.TranslateY:
				{
					global::UnityEngine.Vector3 localPosition3 = transform.localPosition;
					float x3 = localPosition3.x;
					float y3 = localPosition3.y;
					z = value;
					y2 = y3;
					x = x3;
					break;
				}
				case global::FUnit.DrivenKey.DrivenAttribute.TranslateX:
				{
					global::UnityEngine.Vector3 localPosition2 = transform.localPosition;
					float x2 = localPosition2.x;
					z = localPosition2.z;
					y2 = value;
					x = x2;
					break;
				}
				default:
					{
						global::UnityEngine.Vector3 localPosition = transform.localPosition;
						float y = localPosition.y;
						z = localPosition.z;
						y2 = y;
						x = value;
						break;
					}
					IL_0217:
					transform.localEulerAngles = new global::UnityEngine.Vector3
					{
						x = x4,
						y = y5,
						z = z2
					};
					return;
					IL_0138:
					transform.localScale = new global::UnityEngine.Vector3
					{
						x = x7,
						y = y8,
						z = z3
					};
					return;
				}
				transform.localPosition = new global::UnityEngine.Vector3
				{
					x = x,
					y = y2,
					z = z
				};
			}
		}
	}
}
