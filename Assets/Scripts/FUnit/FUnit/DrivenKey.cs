using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class DrivenKey
	{
		public enum DrivenAttribute
		{
			None,
			TranslateX,
			TranslateY,
			TranslateZ,
			RotateX,
			RotateY,
			RotateZ,
			ScaleX,
			ScaleY,
			ScaleZ,
			AttributeCount
		}

		[global::UnityEngine.HeaderAttribute("Driver")]
		public global::UnityEngine.Transform driver;

		public DrivenAttribute driverAttribute;

		[global::UnityEngine.HeaderAttribute("Driven")]
		public global::UnityEngine.Transform driven;

		public DrivenAttribute drivenAttribute;

		[global::UnityEngine.HeaderAttribute("Curve")]
		public global::UnityEngine.AnimationCurve animationCurve;

		private global::System.Func<float> getDriverValue;

		private global::System.Action<float> setDrivenValue;

		private float curveStart;

		private float curveEnd;

		public bool IsInitialized { get; private set; }

		public static global::System.Collections.Generic.IList<global::FUnit.DrivenKey.DrivenAttribute> GetEffectiveAttributes()
		{
			return new DrivenAttribute[9]
			{
				DrivenAttribute.TranslateX,
				DrivenAttribute.TranslateY,
				DrivenAttribute.TranslateZ,
				DrivenAttribute.RotateX,
				DrivenAttribute.RotateY,
				DrivenAttribute.RotateZ,
				DrivenAttribute.ScaleX,
				DrivenAttribute.ScaleY,
				DrivenAttribute.ScaleZ
			};
		}

		public static bool TryParseAttribute(string sourceString, out DrivenAttribute attribute)
		{
			int num = 0;
			bool result = true;
			while (!sourceString.Equals(((DrivenAttribute)num).ToString(), global::System.StringComparison.InvariantCultureIgnoreCase))
			{
				if (num + 1 != 10)
				{
					int num2 = num + 1;
					result = (uint)num < 9u;
					num = num2;
					continue;
				}
				result = (uint)num < 9u;
				num = 0;
				break;
			}
			attribute = (DrivenAttribute)num;
			return result;
		}

		public static float ClampDegrees(float degrees)
		{
			float num;
			if (!(degrees > 180f))
			{
				num = degrees;
			}
			else
			{
				float num2 = degrees;
				while (num2 + -360f > 180f)
				{
					num2 += -360f;
				}
				num = num2 + -360f;
			}
			if (num < -180f)
			{
				while (num + 360f < -180f)
				{
					num += 360f;
				}
				return num + 360f;
			}
			return num;
		}

		public void Initialize()
		{
			if (this.animationCurve.keys.Length >= 1)
			{
				float num = GetMinTime(this.animationCurve.keys);
				global::UnityEngine.AnimationCurve animationCurve = this.animationCurve;
				curveStart = num;
				curveEnd = GetMaxTime(animationCurve.keys);
			}
			global::System.Collections.Generic.Dictionary<global::FUnit.DrivenKey.DrivenAttribute, global::System.Func<float>> dictionary = new global::System.Collections.Generic.Dictionary<global::FUnit.DrivenKey.DrivenAttribute, global::System.Func<float>>();
			dictionary.Add(DrivenAttribute.TranslateX, GetDriverTranslateX);
			dictionary.Add(DrivenAttribute.TranslateY, GetDriverTranslateY);
			dictionary.Add(DrivenAttribute.TranslateZ, GetDriverTranslateZ);
			dictionary.Add(DrivenAttribute.RotateX, GetDriverRotateX);
			dictionary.Add(DrivenAttribute.RotateY, GetDriverRotateY);
			dictionary.Add(DrivenAttribute.RotateZ, GetDriverRotateZ);
			dictionary.Add(DrivenAttribute.ScaleX, GetDriverScaleX);
			dictionary.Add(DrivenAttribute.ScaleY, GetDriverScaleY);
			dictionary.Add(DrivenAttribute.ScaleZ, GetDriverScaleZ);
			dictionary.Add(DrivenAttribute.None, GetEmpty);
			if (!dictionary.TryGetValue(driverAttribute, out getDriverValue))
			{
				global::UnityEngine.Debug.LogError($"driverAttributeが無効です: {driverAttribute}");
				getDriverValue = GetEmpty;
			}
			global::System.Collections.Generic.Dictionary<global::FUnit.DrivenKey.DrivenAttribute, global::System.Action<float>> dictionary2 = new global::System.Collections.Generic.Dictionary<global::FUnit.DrivenKey.DrivenAttribute, global::System.Action<float>>();
			dictionary2.Add(DrivenAttribute.TranslateX, SetDrivenTranslateX);
			dictionary2.Add(DrivenAttribute.TranslateY, SetDrivenTranslateY);
			dictionary2.Add(DrivenAttribute.TranslateZ, SetDrivenTranslateZ);
			dictionary2.Add(DrivenAttribute.RotateX, SetDrivenRotateX);
			dictionary2.Add(DrivenAttribute.RotateY, SetDrivenRotateY);
			dictionary2.Add(DrivenAttribute.RotateZ, SetDrivenRotateZ);
			dictionary2.Add(DrivenAttribute.ScaleX, SetDrivenScaleX);
			dictionary2.Add(DrivenAttribute.ScaleY, SetDrivenScaleY);
			dictionary2.Add(DrivenAttribute.ScaleZ, SetDrivenScaleZ);
			dictionary2.Add(DrivenAttribute.None, SetEmpty);
			if (!dictionary2.TryGetValue(drivenAttribute, out setDrivenValue))
			{
				global::UnityEngine.Debug.LogError($"drivenAttributeが無効です: {drivenAttribute}");
				setDrivenValue = SetEmpty;
			}
			IsInitialized = true;
			static float GetMaxTime(global::UnityEngine.Keyframe[] keyframes)
			{
				int num2 = keyframes.Length;
				float num3;
				if (num2 != 0)
				{
					num3 = keyframes[0].time;
					if (num2 >= 2)
					{
						long num4 = 1L;
						long num5 = 0L;
						float time;
						while (true)
						{
							if ((uint)num4 >= (uint)keyframes.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							time = keyframes[(nint)(num5 + 1L)].time;
							if ((uint)num2 == num4 + 1L)
							{
								break;
							}
							long num6 = num4 + 1L;
							long num7 = num5 + 1L;
							num3 = ((!(time > num3)) ? num3 : time);
							num5 = num7;
							num4 = num6;
						}
						num3 = ((!(time > num3)) ? num3 : time);
					}
				}
				else
				{
					num3 = 0f;
				}
				return num3;
			}
			static float GetMinTime(global::UnityEngine.Keyframe[] keyframes)
			{
				int num2 = keyframes.Length;
				float num3;
				if (num2 != 0)
				{
					num3 = keyframes[0].time;
					if (num2 >= 2)
					{
						long num4 = 1L;
						long num5 = 0L;
						float time;
						while (true)
						{
							if ((uint)num4 >= (uint)keyframes.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							time = keyframes[(nint)(num5 + 1L)].time;
							if ((uint)num2 == num4 + 1L)
							{
								break;
							}
							long num6 = num4 + 1L;
							long num7 = num5 + 1L;
							num3 = ((!(time < num3)) ? num3 : time);
							num5 = num7;
							num4 = num6;
						}
						num3 = ((!(time < num3)) ? num3 : time);
					}
				}
				else
				{
					num3 = 0f;
				}
				return num3;
			}
		}

		public void Apply()
		{
			float num = getDriverValue();
			global::UnityEngine.AnimationCurve animationCurve = this.animationCurve;
			float num2 = curveStart;
			float num3 = curveEnd;
			float obj = animationCurve.Evaluate((num < num2) ? num2 : ((!(num > num3)) ? num : num3));
			setDrivenValue(obj);
		}

		public bool IsMatch(global::UnityEngine.Transform otherDriver, DrivenAttribute otherDriverAttribute, global::UnityEngine.Transform otherDriven, DrivenAttribute otherDrivenAttribute)
		{
			if (driver == otherDriver)
			{
				if (driverAttribute != otherDriverAttribute)
				{
					return false;
				}
				if (!(driven == otherDriven))
				{
					return false;
				}
				return drivenAttribute == otherDrivenAttribute;
			}
			return false;
		}

		public bool IsMatch(DrivenKey otherKey)
		{
			return IsMatch(otherKey.driver, otherKey.driverAttribute, otherKey.driven, otherKey.drivenAttribute);
		}

		public override string ToString()
		{
			object[] array = new object[4] { driver, driverAttribute, driven, null };
			object obj = drivenAttribute;
			if (obj != null)
			{
				array[3] = obj;
				return string.Format("Driver: {0} {1} Driven: {2} {3}", array);
			}
			array[3] = obj;
			return string.Format("Driver: {0} {1} Driven: {2} {3}", array);
		}

		private float GetEmpty()
		{
			return 0f;
		}

		private float GetDriverTranslateX()
		{
			return driver.localPosition.x;
		}

		private float GetDriverTranslateY()
		{
			return driver.localPosition.y;
		}

		private float GetDriverTranslateZ()
		{
			return driver.localPosition.z;
		}

		private float GetDriverRotateX()
		{
			global::UnityEngine.Vector3 localEulerAngles = driver.localEulerAngles;
			float num;
			if (!(localEulerAngles.x > 180f))
			{
				num = localEulerAngles.x;
			}
			else
			{
				float num2 = localEulerAngles.x;
				while (num2 + -360f > 180f)
				{
					num2 += -360f;
				}
				num = num2 + -360f;
			}
			if (num < -180f)
			{
				while (num + 360f < -180f)
				{
					num += 360f;
				}
				return num + 360f;
			}
			return num;
		}

		private float GetDriverRotateY()
		{
			global::UnityEngine.Vector3 localEulerAngles = driver.localEulerAngles;
			float num;
			if (!(localEulerAngles.y > 180f))
			{
				num = localEulerAngles.y;
			}
			else
			{
				float num2 = localEulerAngles.y;
				while (num2 + -360f > 180f)
				{
					num2 += -360f;
				}
				num = num2 + -360f;
			}
			if (num < -180f)
			{
				while (num + 360f < -180f)
				{
					num += 360f;
				}
				return num + 360f;
			}
			return num;
		}

		private float GetDriverRotateZ()
		{
			global::UnityEngine.Vector3 localEulerAngles = driver.localEulerAngles;
			float num;
			if (!(localEulerAngles.z > 180f))
			{
				num = localEulerAngles.z;
			}
			else
			{
				float num2 = localEulerAngles.z;
				while (num2 + -360f > 180f)
				{
					num2 += -360f;
				}
				num = num2 + -360f;
			}
			if (num < -180f)
			{
				while (num + 360f < -180f)
				{
					num += 360f;
				}
				return num + 360f;
			}
			return num;
		}

		private float GetDriverScaleX()
		{
			return driver.localScale.x;
		}

		private float GetDriverScaleY()
		{
			return driver.localScale.y;
		}

		private float GetDriverScaleZ()
		{
			return driver.localScale.z;
		}

		private void SetEmpty(float value)
		{
		}

		private void SetDrivenTranslateX(float value)
		{
			global::UnityEngine.Vector3 localPosition = driven.localPosition;
			driven.localPosition = new global::UnityEngine.Vector3
			{
				x = value,
				y = localPosition.y,
				z = localPosition.z
			};
		}

		private void SetDrivenTranslateY(float value)
		{
			global::UnityEngine.Vector3 localPosition = driven.localPosition;
			driven.localPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = value,
				z = localPosition.z
			};
		}

		private void SetDrivenTranslateZ(float value)
		{
			global::UnityEngine.Vector3 localPosition = driven.localPosition;
			driven.localPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = localPosition.y,
				z = value
			};
		}

		private void SetDrivenRotateX(float value)
		{
			global::UnityEngine.Vector3 localEulerAngles = driven.localEulerAngles;
			driven.localEulerAngles = new global::UnityEngine.Vector3
			{
				x = value,
				y = localEulerAngles.y,
				z = localEulerAngles.z
			};
		}

		private void SetDrivenRotateY(float value)
		{
			global::UnityEngine.Vector3 localEulerAngles = driven.localEulerAngles;
			driven.localEulerAngles = new global::UnityEngine.Vector3
			{
				x = localEulerAngles.x,
				y = value,
				z = localEulerAngles.z
			};
		}

		private void SetDrivenRotateZ(float value)
		{
			global::UnityEngine.Vector3 localEulerAngles = driven.localEulerAngles;
			driven.localEulerAngles = new global::UnityEngine.Vector3
			{
				x = localEulerAngles.x,
				y = localEulerAngles.y,
				z = value
			};
		}

		private void SetDrivenScaleX(float value)
		{
			global::UnityEngine.Vector3 localScale = driven.localScale;
			driven.localScale = new global::UnityEngine.Vector3
			{
				x = value,
				y = localScale.y,
				z = localScale.z
			};
		}

		private void SetDrivenScaleY(float value)
		{
			global::UnityEngine.Vector3 localScale = driven.localScale;
			driven.localScale = new global::UnityEngine.Vector3
			{
				x = localScale.x,
				y = value,
				z = localScale.z
			};
		}

		private void SetDrivenScaleZ(float value)
		{
			global::UnityEngine.Vector3 localScale = driven.localScale;
			driven.localScale = new global::UnityEngine.Vector3
			{
				x = localScale.x,
				y = localScale.y,
				z = value
			};
		}
	}
}
